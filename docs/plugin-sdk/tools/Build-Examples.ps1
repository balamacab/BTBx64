# Windows: .NET Framework 3.5 development/compiler components required.
# No BTB installation, binaries, NuGet, or modern .NET SDK required.
param(
 [string]$Compiler = "$env:WINDIR\Microsoft.NET\Framework64\v3.5\csc.exe",
 [string]$Framework = "$env:WINDIR\Microsoft.NET\Framework64\v2.0.50727",
 [string]$OutDirectory = (Join-Path $PSScriptRoot '..\build')
)
$ErrorActionPreference='Stop'
$sdk=Split-Path -Parent $PSScriptRoot
if(!(Test-Path -LiteralPath $Compiler -PathType Leaf)){throw 'Install .NET Framework 3.5 compiler tools or pass -Compiler.'}
$refs=@('mscorlib.dll','System.dll','System.Drawing.dll','System.Windows.Forms.dll','System.Xml.dll')
$flags=@('/nologo','/noconfig','/nostdlib+','/target:library','/platform:x64','/optimize+')
foreach($n in $refs){$p=Join-Path $Framework $n;if(!(Test-Path -LiteralPath $p -PathType Leaf)){throw "Missing .NET 2.0 framework assembly: $p"};$flags+=("/reference:"+$p)}
$out=[IO.Path]::GetFullPath($OutDirectory)
$reference=Join-Path $out 'reference-only'
New-Item -ItemType Directory -Path $reference -Force|Out-Null
$contract=Join-Path $reference 'GamingFer.BTB.Plugins.dll'
& $Compiler @flags "/out:$contract" "$sdk\reference\PluginApi.cs"
if($LASTEXITCODE -ne 0){throw 'Reference compilation failed'}
foreach($name in @('Hello','KmlInspector')){
 $src=Join-Path $sdk "examples\$name"
 $manifest=Get-ChildItem -LiteralPath $src -Filter '*.json'
 if(@($manifest).Count -ne 1){throw 'Expected exactly one manifest'}
 $dir=Join-Path $out "packages\$name"
 New-Item -ItemType Directory -Path $dir -Force|Out-Null
 $dll=Join-Path $dir ($manifest.BaseName+'.dll')
 & $Compiler @flags "/reference:$contract" "/out:$dll" "$src\${name}Plugin.cs"
 if($LASTEXITCODE -ne 0){throw "Plugin compilation failed: $name"}
 Copy-Item -LiteralPath $manifest.FullName -Destination $dir -Force
 $lines=@(Get-ChildItem -LiteralPath $dir -File|Where-Object {$_.Name -in @([IO.Path]::GetFileName($dll),$manifest.Name)}|Sort-Object Name|ForEach-Object {((Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()+'  '+$_.Name)})
 [IO.File]::WriteAllLines((Join-Path $dir 'SHA256SUMS.txt'),[string[]]$lines)
 Write-Host "Built $dir"
}
$scene=Join-Path $reference 'GamingFer.BTB.Scene.dll'
& $Compiler @flags "/out:$scene" "$sdk\reference\SceneApi.cs"
if($LASTEXITCODE -ne 0){throw 'Scene reference compilation failed'}
$dir=Join-Path $out 'packages/SceneInspector'
$helpers=Join-Path $out 'helpers'
New-Item -ItemType Directory -Path $dir,$helpers -Force|Out-Null
$base='GamingFer.SDK.SceneInspector'
& $Compiler @flags "/reference:$contract" "/reference:$scene" "/out:$dir/$base.dll" "$sdk\examples\SceneInspector\SceneInspector.cs"
if($LASTEXITCODE -ne 0){throw 'SceneInspector compilation failed'}
Copy-Item -LiteralPath "$sdk/examples/SceneInspector/$base.json" -Destination $dir -Force
$lines=@("$base.dll","$base.json"|ForEach-Object {((Get-FileHash -LiteralPath (Join-Path $dir $_) -Algorithm SHA256).Hash.ToLowerInvariant()+'  '+$_)})
[IO.File]::WriteAllLines((Join-Path $dir 'SHA256SUMS.txt'),[string[]]$lines)
& $Compiler @flags "/reference:$scene" "/out:$helpers/SplineReader.dll" "$sdk\examples\SplineReader\SplineReader.cs"
if($LASTEXITCODE -ne 0){throw 'SplineReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/ControlPointReader.dll" "$sdk\examples\ControlPointReader\ControlPointReader.cs"
if($LASTEXITCODE -ne 0){throw 'ControlPointReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/ProfileReader.dll" "$sdk\examples\ProfileReader\ProfileReader.cs"
if($LASTEXITCODE -ne 0){throw 'ProfileReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/WidthCamberReader.dll" "$sdk\examples\WidthCamberReader\WidthCamberReader.cs"
if($LASTEXITCODE -ne 0){throw 'WidthCamberReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/ObjectReader.dll" "$sdk\examples\ObjectReader\ObjectReader.cs"
if($LASTEXITCODE -ne 0){throw 'ObjectReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/WallCatalogReader.dll" "$sdk\examples\WallCatalogReader\WallCatalogReader.cs"
if($LASTEXITCODE -ne 0){throw 'WallCatalogReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/AssetReader.dll" "$sdk\examples\AssetReader\AssetReader.cs"
if($LASTEXITCODE -ne 0){throw 'AssetReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/CloudReader.dll" "$sdk\examples\CloudReader\CloudReader.cs"
if($LASTEXITCODE -ne 0){throw 'CloudReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/RaceDataReader.dll" "$sdk\examples\RaceDataReader\RaceDataReader.cs"
if($LASTEXITCODE -ne 0){throw 'RaceDataReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/RaceDetailsReader.dll" "$sdk\examples\RaceDetailsReader\RaceDetailsReader.cs"
if($LASTEXITCODE -ne 0){throw 'RaceDetailsReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/AssemblyReader.dll" "$sdk\examples\AssemblyReader\AssemblyReader.cs"
if($LASTEXITCODE -ne 0){throw 'AssemblyReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/TextureChartReader.dll" "$sdk\examples\TextureChartReader\TextureChartReader.cs"
if($LASTEXITCODE -ne 0){throw 'TextureChartReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/CacheReader.dll" "$sdk\examples\CacheReader\CacheReader.cs"
if($LASTEXITCODE -ne 0){throw 'CacheReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/RaceCacheReader.dll" "$sdk\examples\RaceCacheReader\RaceCacheReader.cs"
if($LASTEXITCODE -ne 0){throw 'RaceCacheReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/SpatialReader.dll" "$sdk\examples\SpatialReader\SpatialReader.cs"
if($LASTEXITCODE -ne 0){throw 'SpatialReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/EditPreflightReader.dll" "$sdk\examples\EditPreflightReader\EditPreflightReader.cs"
if($LASTEXITCODE -ne 0){throw 'EditPreflightReader compilation failed'}
& $Compiler @flags "/reference:$scene" "/out:$helpers/NativeReadReader.dll" "$sdk\examples\NativeReadReader\NativeReadReader.cs"
if($LASTEXITCODE -ne 0){throw 'NativeReadReader compilation failed'}
Write-Host 'Distribute packages only. NEVER deploy either reference-only assembly.'
