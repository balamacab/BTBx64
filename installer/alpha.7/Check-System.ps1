param([Parameter(Mandatory=$true)][string]$BtbRoot,[switch]$InstallRuntime)
$ErrorActionPreference='Stop'
if(-not [Environment]::Is64BitOperatingSystem -or -not [Environment]::Is64BitProcess){throw 'Windows and PowerShell must be 64-bit.'}
if($PSVersionTable.PSVersion -lt [Version]'5.1'){throw 'Windows PowerShell 5.1 or newer is required.'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$framework=Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full' -ErrorAction SilentlyContinue
if(!$framework -or $framework.Release -lt 394802){throw '.NET Framework 4.6.2 or newer is required by the setup. Install the Windows-supported framework and retry.'}
# The existing BTB managed x64 port targets CLR v2. A verified v4 startup configuration is also supported.
$net35=Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v3.5' -ErrorAction SilentlyContinue
$config=Join-Path $BtbRoot 'BobsTrackBuilder.exe.config'
$v4=$false
if(Test-Path -LiteralPath $config){try{$xml=[xml](Get-Content -LiteralPath $config -Raw);$v4=@($xml.configuration.startup.supportedRuntime | Where-Object {$_.version -eq 'v4.0'}).Count -gt 0}catch{}}
if((!$net35 -or $net35.Install -ne 1) -and !$v4){
 if(!$InstallRuntime){throw '.NET Framework 3.5 (CLR v2) is missing; enable the Windows feature or select dependency setup.'}
 Write-Host 'Enabling the Windows .NET Framework 3.5 feature (administrator approval may be required)...'
 $p=Start-Process -FilePath (Join-Path $env:SystemRoot 'System32/dism.exe') -ArgumentList '/Online','/Enable-Feature','/FeatureName:NetFx3','/All','/NoRestart' -Verb RunAs -Wait -PassThru
 if($p.ExitCode -eq 3010){throw '.NET Framework feature installed; restart Windows before installing BTB.'}
 if($p.ExitCode -ne 0){throw "Windows .NET Framework feature setup failed: $($p.ExitCode)"}
 $net35=Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v3.5' -ErrorAction SilentlyContinue
 if(!$net35 -or $net35.Install -ne 1){throw 'Windows .NET Framework 3.5 installation could not be verified.'}
}
Write-Host 'Verified Windows x64, PowerShell, .NET and CLR startup prerequisites.'
