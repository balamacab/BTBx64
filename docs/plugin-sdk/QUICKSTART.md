# Quickstart

Install a C# compiler with .NET Framework 2.0-compatible reference assemblies.
The Windows .NET Framework 3.5 compiler can target 2.0; alternatively use Mono
and legitimate 2.0 references. Modern .NET Core/5+ assemblies are not suitable.
No BTB installation, host binary or private source is needed for compilation.

```sh
git clone https://github.com/balamacab/BTBx64.git
cd BTBx64/docs/plugin-sdk
```

Windows (compiler/reference paths can be supplied as parameters):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\Build-Examples.ps1
```

Linux, with Mono C# compiler and 2.0 references:

```sh
FRAMEWORK_REFS=/path/to/net20-reference-assemblies sh tools/build-examples.sh
```

Outputs: build/reference-only/GamingFer.BTB.Plugins.dll (compiler input ONLY);
build/packages/Hello and build/packages/KmlInspector (DLL, matching JSON and
SHA256SUMS.txt). Use a clean output directory. Never distribute reference-only.

Minimal plugin (public concrete class, public parameterless constructor):

```csharp
using System;
using System.Windows.Forms;
using GamingFer.BTB.Plugins;

public sealed class MyPlugin : IPluginV1
{
    public string Id { get { return "myvendor.hello"; } }
    public int ApiVersion { get { return 1; } }
    public void Register(PluginContext context)
    {
        context.AddMenuItem("Tools", "My Hello", delegate
        {
            MessageBox.Show(context.Owner, "Hello from my plugin.");
        });
    }
}
```

Compile into MyVendor.BTB.HelloPlugin.dll targeting x64 and referencing the
separately compiled GamingFer.BTB.Plugins.dll. Do NOT include PluginApi.cs as
source in the plugin assembly. In an IDE set Copy Local=False on that reference.
Create MyVendor.BTB.HelloPlugin.json using the example metadata and your ID.

Runtime acceptance requires a real compatible BTBx64 installation with
Plugins > Manage Plugins. Extract your package, verify hashes, choose Install DLL
with the matching JSON next to it, Save and restart. R6 installs the pair.
Alternatively stage only your own DLL+JSON in Plugins/ with BTB and XPacker
closed, verifying old and new hashes. The sample menus are Tools > SDK examples;
Hello also contributes a toolbar button. Older hosts may require Tools to exist
and ignore JSON. Test actual callbacks, location customization, enable/disable,
restart and default restoration. See DEVELOPMENT.md for release checks.

## Scene plugins (R21 candidate)

The build also produces the compile-only scene reference and SceneInspector
package. Use a compatible R21 runtime; see SCENE-API.md. SplineReader, ControlPointReader, ProfileReader, WidthCamberReader, ObjectReader, WallCatalogReader, AssetReader, CloudReader, RaceDataReader, RaceDetailsReader, AssemblyReader, TextureChartReader, CacheReader, RaceCacheReader, SpatialReader, EditPreflightReader and NativeReadReader are built
in build/helpers and are example helper code, not standalone plugins.
Never install either reference-only assembly.
