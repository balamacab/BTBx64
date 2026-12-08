param([Parameter(Mandatory=$true)][string]$BtbRoot)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $BtbRoot).Path
$tools=Join-Path $root 'Gmsh'
$name='gmsh-4.15.2-Windows64'
$zip=Join-Path $tools ($name+'.zip')
$sha='a8208b56aedee3434907a893e303422acacd9003140766e09f2abbc664ba7157'
$url='https://gmsh.info/bin/Windows/gmsh-4.15.2-Windows64.zip'
New-Item -ItemType Directory -Path $tools -Force | Out-Null
if(!(Test-Path -LiteralPath $zip) -or (Get-FileHash -LiteralPath $zip).Hash -ne $sha){
 $part=$zip+'.partial'
 try{
  Write-Host 'Downloading Gmsh 4.15.2 for Windows x64...'
  [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
  Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $part -TimeoutSec 600
  if((Get-FileHash -LiteralPath $part).Hash -ne $sha){throw 'Gmsh archive SHA256 mismatch'}
  Move-Item -LiteralPath $part -Destination $zip -Force
 }finally{if(Test-Path -LiteralPath $part){Remove-Item -LiteralPath $part -Force}}
}
function Confirm-Version([string]$path){
 $info=New-Object System.Diagnostics.ProcessStartInfo
 $info.FileName=$path
 $info.Arguments='-version'
 $info.UseShellExecute=$false
 $info.CreateNoWindow=$true
 $info.RedirectStandardOutput=$true
 $info.RedirectStandardError=$true
 $proc=[System.Diagnostics.Process]::Start($info)
 try {
  $out=$proc.StandardOutput.ReadToEndAsync()
  $err=$proc.StandardError.ReadToEndAsync()
  $proc.WaitForExit()
  if($proc.ExitCode -ne 0 -or (($out.GetAwaiter().GetResult()+$err.GetAwaiter().GetResult()) -notmatch '4\.15\.2')){throw 'Gmsh version check failed'}
 }finally{$proc.Dispose()}
}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$exe=Join-Path (Join-Path $tools $name) 'gmsh.exe'
$archive=[IO.Compression.ZipFile]::OpenRead($zip)
try{
 $entry=$archive.GetEntry("$name/gmsh.exe")
 if(!$entry){throw 'Unexpected Gmsh archive layout'}
 $stream=$entry.Open()
 $digest=[Security.Cryptography.SHA256]::Create()
 try{$exeHash=[BitConverter]::ToString($digest.ComputeHash($stream)).Replace('-','')}finally{$stream.Dispose();$digest.Dispose()}
}finally{$archive.Dispose()}
if((Test-Path -LiteralPath $exe) -and (Get-FileHash -LiteralPath $exe).Hash -eq $exeHash){Confirm-Version $exe;Write-Host 'Verified existing Gmsh 4.15.2';return}
$stage=Join-Path $tools ('stage-'+[Guid]::NewGuid().ToString('N'))
try{
 Expand-Archive -LiteralPath $zip -DestinationPath $stage
 $candidate=Join-Path (Join-Path $stage $name) 'gmsh.exe'
 if(!(Test-Path -LiteralPath $candidate) -or (Get-FileHash -LiteralPath $candidate).Hash -ne $exeHash){throw 'Gmsh executable verification failed'}
 $dest=Join-Path $tools $name
 if(Test-Path -LiteralPath $dest){Move-Item -LiteralPath $dest -Destination ($dest+'.before-'+[Guid]::NewGuid().ToString('N'))}
 Move-Item -LiteralPath (Join-Path $stage $name) -Destination $dest
 if((Get-FileHash -LiteralPath $exe).Hash -ne $exeHash){throw 'Installed Gmsh verification failed'}
 Confirm-Version $exe
 Write-Host "Gmsh verified: $exe"
}finally{if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Recurse -Force}}
