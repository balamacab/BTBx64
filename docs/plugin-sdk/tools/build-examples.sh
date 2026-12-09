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
echo "Built $out/packages. Never deploy the reference-only assembly."
