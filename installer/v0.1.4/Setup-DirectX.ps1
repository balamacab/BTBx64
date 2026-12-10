param([Parameter(Mandatory=$true)][string]$BtbRoot)
$ErrorActionPreference='Stop'
function Test-DX {
 return (Test-Path -LiteralPath (Join-Path $env:SystemRoot 'System32/d3dx9_43.dll') -PathType Leaf) -and (Test-Path -LiteralPath (Join-Path $env:SystemRoot 'System32/d3dcompiler_43.dll') -PathType Leaf)
}
if(Test-DX){Write-Host 'Verified legacy DirectX 9 runtime.';return}
$stage=Join-Path ([IO.Path]::GetTempPath()) ('GamingFer-DX-'+[Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $stage | Out-Null
try {
 $exe=Join-Path $stage 'directx_Jun2010_redist.exe'
 [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
 Write-Host 'Installing required Microsoft DirectX End-User Runtimes (June 2010)...'
 Invoke-WebRequest -UseBasicParsing -Uri 'https://download.microsoft.com/download/8/4/A/84A35BF1-DAFE-4AE8-82AF-AD2AE20B6B14/directx_Jun2010_redist.exe' -OutFile $exe -TimeoutSec 600
 if((Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash -ne '053f76dcbb28802e23341b6a787e3b0791c0fa5c8d4d011b1044172dbf89c73b'){throw 'Microsoft DirectX archive checksum mismatch.'}
 $dx=Join-Path $stage 'redist';New-Item -ItemType Directory -Path $dx | Out-Null
 $p=Start-Process -FilePath $exe -ArgumentList ('/Q /T:"'+$dx+'"') -Wait -PassThru
 if($p.ExitCode -ne 0){throw "Microsoft DirectX extraction failed: $($p.ExitCode)"}
 $setup=Join-Path $dx 'DXSETUP.exe'
 if(!(Test-Path -LiteralPath $setup -PathType Leaf)){throw 'DirectX setup not found in verified archive.'}
 $p=Start-Process -FilePath $setup -ArgumentList '/silent' -Verb RunAs -Wait -PassThru
 if($p.ExitCode -notin @(0,3010)){throw "DirectX setup failed: $($p.ExitCode)"}
 if(!(Test-DX)){throw 'Required DirectX x64 DLLs missing after installation.'}
 Write-Host 'Verified DirectX 9 runtime.'
} finally {
 if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Recurse -Force}
}
