param([string]$BtbRoot=$PSScriptRoot,[ValidateSet('Enable','Disable','Verify')][string]$Mode='Verify')
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $BtbRoot).Path
$sha='d96bbb820d63b6a6eda58631136f16165776b2d2d6271da3f519825b27130b9d'
$source=Join-Path $root 'DXVK/d3d9.dll'
$target=Join-Path $root 'd3d9.dll'
$probe=Join-Path $root 'DXVK/GraphicsProbe.exe'
function Hash-File([string]$p){if(Test-Path -LiteralPath $p -PathType Leaf){return (Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash.ToLowerInvariant()};return 'MISSING'}
function Assert-Closed{if(Get-Process -Name BobsTrackBuilder,BobsTrackBuilder.StartupTrace,BTBXPacker -ErrorAction SilentlyContinue){throw 'Close BTB and XPacker before changing the graphics backend.'}}
$before=Hash-File $target
if($Mode -eq 'Verify'){if($before -eq $sha){Write-Host 'DXVK 3.2 x64 enabled.'}elseif($before -eq 'MISSING'){Write-Host 'Native system D3D9 selected.'}else{Write-Host 'An existing third-party local D3D9 library is present; preserved.'};return}
Assert-Closed
if($Mode -eq 'Enable'){
 if((Hash-File $source) -ne $sha){throw 'Bundled DXVK DLL checksum mismatch.'}
 # Run a separate process to test the actual bundled DLL with the installed Vulkan driver.
 $start=New-Object System.Diagnostics.ProcessStartInfo
 $start.FileName=$probe;$start.Arguments='--dxvk "'+$source+'"';$start.UseShellExecute=$false;$start.CreateNoWindow=$true
 $p=[Diagnostics.Process]::Start($start)
 try{if(!$p.WaitForExit(30000)){$p.Kill();$p.WaitForExit();throw 'DXVK device probe timed out; graphics configuration preserved.'};if($p.ExitCode -ne 0){throw 'DXVK cannot create a D3D9 device on the current GPU driver; graphics configuration preserved.'}}finally{$p.Dispose()}
 if($before -eq $sha){Write-Host 'DXVK 3.2 already enabled and device probe passed.';return}
}else{
 if($before -eq 'MISSING'){Write-Host 'Native D3D9 already selected.';return}
 if($before -ne $sha){throw 'Unknown local d3d9.dll preserved. This tool only disables the bundled DXVK version.'}
}
$backup=Join-Path $root ('backup/Graphics-before-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'-'+[Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $backup -Force | Out-Null
if($before -ne 'MISSING'){Copy-Item -LiteralPath $target -Destination (Join-Path $backup 'd3d9.dll');if((Hash-File (Join-Path $backup 'd3d9.dll')) -ne $before){throw 'Graphics backup hash mismatch.'}}
Assert-Closed
if((Hash-File $target) -ne $before){throw 'Concurrent change of local d3d9.dll.'}
if($Mode -eq 'Disable'){Remove-Item -LiteralPath $target -Force;Write-Host "Native D3D9 enabled. Backup: $backup";return}
$stage=Join-Path $root ('d3d9.dll.'+[Guid]::NewGuid().ToString('N')+'.tmp')
try{
 Copy-Item -LiteralPath $source -Destination $stage
 if((Hash-File $stage) -ne $sha){throw 'Staged DXVK checksum mismatch.'}
 if($before -eq 'MISSING'){[IO.File]::Move($stage,$target)}else{[IO.File]::Replace($stage,$target,(Join-Path $backup 'd3d9.dll.replaced'))}
 if((Hash-File $target) -ne $sha){throw 'DXVK installation verification failed.'}
 Write-Host "DXVK 3.2 x64 enabled. Backup: $backup"
}catch{
 if((Hash-File $target) -eq $sha){if($before -eq 'MISSING'){Remove-Item -LiteralPath $target -Force}else{Copy-Item -LiteralPath (Join-Path $backup 'd3d9.dll') -Destination $target -Force}}
 throw
}finally{if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Force}}
