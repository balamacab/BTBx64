#!/bin/sh
set -eu
sdk=$(CDPATH='' cd -- "$(dirname -- "$0")/.." && pwd)
: "${FRAMEWORK_REFS:?Set FRAMEWORK_REFS to a directory of legitimate .NET 2.0 references}"
CSC=${CSC:-mcs}
out=${OUT_DIRECTORY:-"$sdk/build"}
mkdir -p "$out/reference-only" "$out/packages/Hello" "$out/packages/KmlInspector"
for n in mscorlib System System.Drawing System.Windows.Forms System.Xml; do
 test -f "$FRAMEWORK_REFS/$n.dll" || { echo "Missing $n.dll" >&2; exit 1; }
done
compile() {
 "$CSC" -noconfig -nostdlib -platform:x64 -target:library -optimize+ \
  -r:"$FRAMEWORK_REFS/mscorlib.dll" -r:"$FRAMEWORK_REFS/System.dll" \
  -r:"$FRAMEWORK_REFS/System.Drawing.dll" -r:"$FRAMEWORK_REFS/System.Windows.Forms.dll" \
  -r:"$FRAMEWORK_REFS/System.Xml.dll" "$@"
}
ref="$out/reference-only/GamingFer.BTB.Plugins.dll"
compile -out:"$ref" "$sdk/reference/PluginApi.cs"
for name in Hello KmlInspector; do
 src="$sdk/examples/$name"
 dest="$out/packages/$name"
 base="ExampleVendor.BTB.${name}Plugin"
 compile -r:"$ref" -out:"$dest/$base.dll" "$src/${name}Plugin.cs"
 cp "$src/$base.json" "$dest/"
 (cd "$dest"; sha256sum "$base.dll" "$base.json" > SHA256SUMS.txt)
done
scene="$out/reference-only/GamingFer.BTB.Scene.dll"
compile -out:"$scene" "$sdk/reference/SceneApi.cs"
dest="$out/packages/SceneInspector"
mkdir -p "$dest" "$out/helpers"
base=GamingFer.SDK.SceneInspector
compile -r:"$ref" -r:"$scene" -out:"$dest/$base.dll" "$sdk/examples/SceneInspector/SceneInspector.cs"
cp "$sdk/examples/SceneInspector/$base.json" "$dest/"
(cd "$dest"; sha256sum "$base.dll" "$base.json" > SHA256SUMS.txt)
compile -r:"$scene" -out:"$out/helpers/SplineReader.dll" "$sdk/examples/SplineReader/SplineReader.cs"
compile -r:"$scene" -out:"$out/helpers/ControlPointReader.dll" "$sdk/examples/ControlPointReader/ControlPointReader.cs"
compile -r:"$scene" -out:"$out/helpers/ProfileReader.dll" "$sdk/examples/ProfileReader/ProfileReader.cs"
compile -r:"$scene" -out:"$out/helpers/WidthCamberReader.dll" "$sdk/examples/WidthCamberReader/WidthCamberReader.cs"
compile -r:"$scene" -out:"$out/helpers/ObjectReader.dll" "$sdk/examples/ObjectReader/ObjectReader.cs"
compile -r:"$scene" -out:"$out/helpers/WallCatalogReader.dll" "$sdk/examples/WallCatalogReader/WallCatalogReader.cs"
compile -r:"$scene" -out:"$out/helpers/AssetReader.dll" "$sdk/examples/AssetReader/AssetReader.cs"
compile -r:"$scene" -out:"$out/helpers/CloudReader.dll" "$sdk/examples/CloudReader/CloudReader.cs"
compile -r:"$scene" -out:"$out/helpers/RaceDataReader.dll" "$sdk/examples/RaceDataReader/RaceDataReader.cs"
compile -r:"$scene" -out:"$out/helpers/RaceDetailsReader.dll" "$sdk/examples/RaceDetailsReader/RaceDetailsReader.cs"
compile -r:"$scene" -out:"$out/helpers/AssemblyReader.dll" "$sdk/examples/AssemblyReader/AssemblyReader.cs"
compile -r:"$scene" -out:"$out/helpers/TextureChartReader.dll" "$sdk/examples/TextureChartReader/TextureChartReader.cs"
compile -r:"$scene" -out:"$out/helpers/CacheReader.dll" "$sdk/examples/CacheReader/CacheReader.cs"
compile -r:"$scene" -out:"$out/helpers/RaceCacheReader.dll" "$sdk/examples/RaceCacheReader/RaceCacheReader.cs"
compile -r:"$scene" -out:"$out/helpers/SpatialReader.dll" "$sdk/examples/SpatialReader/SpatialReader.cs"
compile -r:"$scene" -out:"$out/helpers/EditPreflightReader.dll" "$sdk/examples/EditPreflightReader/EditPreflightReader.cs"
compile -r:"$scene" -out:"$out/helpers/NativeReadReader.dll" "$sdk/examples/NativeReadReader/NativeReadReader.cs"
echo "Built $out/packages. Never deploy the reference-only assemblies."
