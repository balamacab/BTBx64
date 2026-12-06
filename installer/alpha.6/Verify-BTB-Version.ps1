param([string]$BtbRoot=$PSScriptRoot)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $BtbRoot).Path
$manifestPath=Join-Path $root 'GamingFer.BTB.Version.json'
if(!(Test-Path -LiteralPath $manifestPath -PathType Leaf)){throw 'No unified version manifest installed.'}
$m=Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
$actual=[ordered]@{}
$bad=@()
foreach($e in $m.target.PSObject.Properties){
 $p=Join-Path $root $e.Name
 $h=if(Test-Path -LiteralPath $p -PathType Leaf){(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash.ToLowerInvariant()}else{'MISSING'}
 $actual[$e.Name]=$h
 if($h -ne $e.Value){$bad+= [pscustomobject]@{File=$e.Name;Actual=$h;Expected=$e.Value}}
}
$extra=@(Get-ChildItem -LiteralPath $root -File -Filter 'GamingFer*.dll' | Where-Object {$null -eq $m.target.PSObject.Properties[$_.Name]} | ForEach-Object {$_.Name})
$ok=($bad.Count -eq 0)
$result=[ordered]@{Version=$m.version;Verified=$ok;Checked=$actual.Count;CheckedUtc=[DateTime]::UtcNow.ToString('o');Root=$root;ManifestSHA256=(Get-FileHash -LiteralPath $manifestPath -Algorithm SHA256).Hash;Diagnostics=(Test-Path -LiteralPath (Join-Path $root 'BTBCpu.enabled') -PathType Leaf);Files=$actual;Mismatches=$bad;UntrackedGamingFerDLLs=$extra}
$result | ConvertTo-Json -Depth 7
if(!$ok){throw 'Installed program differs from unified manifest.'}
if($extra.Count -gt 0){Write-Warning 'Additional GamingFer DLLs outside the verified inventory were preserved.'}
