param([Parameter(Mandatory=$true)][string]$BtbRoot)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $BtbRoot).Path
$failed=@()
try { & (Join-Path $root 'RBR/Setup-RBR.ps1') -RbrRoot (Join-Path $root 'RBR') } catch { $failed+=('Blender/RBR exporter: '+$_.Exception.Message); Write-Host $failed[-1] }
try { & (Join-Path $root 'Setup-Gmsh.ps1') -BtbRoot $root } catch { $failed+=('Gmsh: '+$_.Exception.Message); Write-Host $failed[-1] }
if($failed.Count){throw ('Dependency setup incomplete: '+($failed -join '; '))}
Write-Host 'All selected portable dependencies verified.'
