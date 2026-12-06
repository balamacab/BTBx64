param([Parameter(Mandatory=$true)][string]$RbrRoot)
$ErrorActionPreference='Stop'
$ProgressPreference='SilentlyContinue'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$root=[IO.Path]::GetFullPath($RbrRoot)
New-Item -ItemType Directory -Path $root -Force | Out-Null
$cache=Join-Path $root 'Downloads'
New-Item -ItemType Directory -Path $cache -Force | Out-Null
$blenderSha='3ac567a63d59d9934f7b9213bfb27ba05760e1fb366f8f55c381573ec3eabfa8'
$addonSha='766490a94e26bec9a15854b397bd8350a08666ea7b61944ea9f03b1ca9b6cbcf'
function Get-VerifiedArchive([string]$url,[string]$name,[string]$sha) {
 $dest=Join-Path $cache $name
 if((Test-Path -LiteralPath $dest) -and (Get-FileHash -LiteralPath $dest -Algorithm SHA256).Hash -eq $sha){return $dest}
 $partial=$dest+'.partial'
 Write-Host "Downloading $name from its official publisher..."
 Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $partial -TimeoutSec 1200
 if((Get-FileHash -LiteralPath $partial -Algorithm SHA256).Hash -ne $sha){throw "Official archive checksum mismatch: $name"}
 Move-Item -LiteralPath $partial -Destination $dest -Force
 return $dest
}
$blenderDir=Join-Path $root 'Blender'
$addonsDir=Join-Path $root 'Addons'
$addonDir=Join-Path $addonsDir 'rbr_track_exporter'
$profile=Join-Path $root 'Profile'
$blender=Join-Path $blenderDir 'blender.exe'
$bootstrap=Join-Path $root 'EnableExporter.py'
$marker=Join-Path $root 'portable-version.txt'
$version="Blender=5.3.0;$blenderSha;Exporter=1.0.0-rc.6;$addonSha"
$reuse=(Test-Path -LiteralPath $marker) -and ((Get-Content -LiteralPath $marker -Raw).Trim() -eq $version) -and (Test-Path -LiteralPath $blender) -and (Test-Path -LiteralPath (Join-Path $addonDir 'blender_manifest.toml'))
$inventory=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Runtime-Hashes.json') -Raw | ConvertFrom-Json
function Confirm-RuntimeHashes {
 foreach($e in $inventory.PSObject.Properties){
  $f=Join-Path $root $e.Name
  if(!(Test-Path -LiteralPath $f -PathType Leaf) -or (Get-FileHash -LiteralPath $f -Algorithm SHA256).Hash -ne $e.Value){return $false}
 }
 return $true
}
if($reuse -and !(Confirm-RuntimeHashes)){throw 'Existing managed RBR runtime integrity mismatch. Preserve/rename the affected portable directories before retrying; no files overwritten.'}
# New installs are extracted in a dedicated staging directory, never over unknown files.
if(-not $reuse){
 if((Test-Path -LiteralPath $blenderDir) -or (Test-Path -LiteralPath $addonDir)){throw "Existing unmanaged or incomplete RBR runtime. Rename the existing RBR folder and retry; no files overwritten."}
 $bz=Get-VerifiedArchive 'https://download.blender.org/release/Blender5.3/blender-5.3.0-windows-x64.zip' 'blender-5.3.0-windows-x64.zip' $blenderSha
 $az=Get-VerifiedArchive 'https://github.com/RichardBurnsRally/blender-track-exporter/releases/download/v1.0.0-rc.6/rbr_track_exporter-1.0.0-rc.6-windows_x64.zip' 'rbr_track_exporter-1.0.0-rc.6-windows_x64.zip' $addonSha
 $stage=Join-Path $root ('.setup-'+[Guid]::NewGuid().ToString('N'))
 New-Item -ItemType Directory -Path $stage | Out-Null
 Write-Host 'Extracting portable Blender and RBR exporter...'
 $bs=Join-Path $stage 'blender'
 $as=Join-Path $stage 'addon'
 Expand-Archive -LiteralPath $bz -DestinationPath $bs
 Expand-Archive -LiteralPath $az -DestinationPath $as
 $exes=@(Get-ChildItem -LiteralPath $bs -Recurse -File -Filter 'blender.exe')
 if($exes.Count -ne 1){throw 'Unexpected Blender ZIP layout'}
 if(-not (Test-Path -LiteralPath (Join-Path $as 'blender_manifest.toml'))){throw 'Unexpected exporter ZIP layout'}
 New-Item -ItemType Directory -Path $addonsDir -Force | Out-Null
 Move-Item -LiteralPath $exes[0].Directory.FullName -Destination $blenderDir
 try {Move-Item -LiteralPath $as -Destination $addonDir} catch {Move-Item -LiteralPath $blenderDir -Destination (Join-Path $stage 'blender-rollback');throw}
}
if(!(Confirm-RuntimeHashes)){throw 'Portable runtime integrity check failed.'}
New-Item -ItemType Directory -Path $profile -Force | Out-Null
foreach($n in @('EnableExporter.py','GamingFer.RBR.Native.py','Setup-RBR.ps1')){
 $src=Join-Path $PSScriptRoot $n;$dst=Join-Path $root $n
 if([IO.Path]::GetFullPath($src) -ne [IO.Path]::GetFullPath($dst)){Copy-Item -LiteralPath $src -Destination $dst -Force}
}
Write-Host 'Checking portable Blender and native exporter...'
$previous=$env:BLENDER_USER_RESOURCES
try {
 $env:BLENDER_USER_RESOURCES=$profile
 $info=New-Object System.Diagnostics.ProcessStartInfo
 $info.FileName=$blender
 $info.Arguments='--background --factory-startup --python-exit-code 1 --python "'+$bootstrap+'"'
 $info.UseShellExecute=$false
 $info.CreateNoWindow=$true
 $info.RedirectStandardOutput=$true
 $info.RedirectStandardError=$true
 $proc=[System.Diagnostics.Process]::Start($info)
 try {
  $outTask=$proc.StandardOutput.ReadToEndAsync()
  $errTask=$proc.StandardError.ReadToEndAsync()
  $proc.WaitForExit()
  $out=$outTask.GetAwaiter().GetResult()
  $err=$errTask.GetAwaiter().GetResult()
  if($proc.ExitCode -ne 0 -or -not $out.Contains('GF_RBR_READY Blender 5.3.0 / exporter 1.0.0-rc.6')){throw "Portable exporter self-test failed: $out $err"}
 } finally {$proc.Dispose()}
} finally {$env:BLENDER_USER_RESOURCES=$previous}
Set-Content -LiteralPath $marker -Value $version -Encoding ASCII
Write-Host "Portable RBR runtime ready: $root"
