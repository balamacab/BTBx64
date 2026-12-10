# Public managed API v1 — implemented contract

| Property | Value |
| --- | --- |
| Assembly | GamingFer.BTB.Plugins |
| Assembly version | 0.0.0.0 |
| Culture / public key | neutral / null (unsigned) |
| Runtime metadata | v2.0.50727 |
| Architecture | AMD64/x64 |
| Namespace | GamingFer.BTB.Plugins |
| API version | 1 |
| JSON schema version | 1 (R6; independent of API version) |

Identity inspected in actual R1 and R6 host assemblies. Target .NET Framework
2.0-compatible APIs, x64 native dependencies, and framework references with
matching identity. Compile [PluginApi.cs](reference/PluginApi.cs) as a separate
assembly. Do not embed it, strong-name it, deploy it or change its identity.

```csharp
public interface IPluginV1
{
    string Id { get; }
    int ApiVersion { get; }
    void Register(PluginContext context);
}
```

Id is a stable nonempty unique identifier; duplicates rejected case-insensitively.
Manifest ID must match exactly, including case. Use vendor.feature (ASCII letters,
digits, dot, hyphen, underscore, max128 with manifest). ApiVersion returns 1;
not the plugin release version. Export a public concrete class with public
parameterless constructor. Register promptly during startup, before a project
necessarily exists. Do not run actual processing in Register.

## PluginContext (sealed, host-created, no public constructor)

| Exact signature | Meaning |
| --- | --- |
| public Form Owner { get; } | Main WinForms form, ownership/marshaling only; never dispose it |
| public string BaseDirectory { get; } | AppDomain base directory; not current project or plugin path |
| public void AddMenuItem(string group, string text, EventHandler click) | Leaf command. Nonempty path/label and nonnull handler |
| public void AddToolbarButton(string name, string text, Image icon, EventHandler click) | Toolbar button; stable local name, null icon for text |

AddMenuItem: group is API fallback. R1 expects existing top-level group; R6 can
create paths. Effective user/JSON target overrides all menu contributions of a
DLL. Same-target duplicate labels fail. Plugins is reserved, as are native
command labels. Use host-created cascading submenus and manifest headings,
rather than direct MainMenu manipulation. No returned MenuItem, dynamic
Enabled/Checked API, shortcut registration or removal contract.

AddToolbarButton: key gfPlugin.<id>.<name>; duplicate key rejected. Text is
also accessible name and tooltip. Null Image gives text; otherwise keep Image
alive while control exists. Menu path override does not redirect toolbar.
Toolbar registration order follows plugin registration. No position, removal or
checked-state API.

EventHandler is System.EventHandler, void handler(object sender, EventArgs e).
Callbacks are UI events, wrapped to catch ordinary exceptions and show errors.
No isolation guarantee. Use Owner for owned dialogs and Invoke/BeginInvoke
when marshaling back from a background worker. Do not call Register again.

## Reserved public members (not third-party APIs)

PluginContext.AdoptOriginalRally(), AdoptOriginalImportStage(),
AdoptOriginalGenerateTopography(), AdoptNativeCommand(string commandId):
all return void. Built-in migration adapters only; absent from some old hosts.
They adopt native command instances, not geometry service access.
Host is static with public const int ApiVersion=1 and public static void
Install(object owner), host bootstrap only. Never call from a plugin.

Reserved IDs: rally-original, import-stage, generate-topography, import-geotiff,
import-las, generate-aerial, generate-surface-mesh, normalize-roadside,
external-terrain, road-obstructions, restore-visibility, road-crown, road-camber,
attach-terrain-nodes, optimize-visibility. Corresponding built-in filenames and
labels reserved.

## Lifecycle and discovery (R6)

Host initializes once after native registration. Catalog enumerates direct
Plugins/*.dll, reads matching JSON without executing DLL, applies saved choices
and computes registration order. Enabled DLLs load using Assembly.LoadFrom.
Public exported concrete IPluginV1 types instantiate in type-name order.
Duplicate IDs, incompatible ApiVersion and manifest ID mismatch fail.
Host retains successful instances. One plugin per assembly recommended; one
manifest describes one ID and one menu destination. With no manifest multiple
classes can register, but their activation and destination remain DLL-wide.

Registration exceptions roll back controls created via context, not arbitrary
side effects. Enabled native adapter failures restore original native commands.
Ordinary event errors are shown and logged when diagnostics enabled. Restart
required to apply configuration; no hot unload, shutdown, Dispose/Unregister
notification, dependency resolver or sandbox. DLLs run with BTB's privileges.

## Capability boundary

The original R6 host exposes UI registration only. The Scene API R1/R2/R4/R5/R6/R7/R8/R9/R10/R11/R12/R13/R14/R15/R16/R17/R18
development host adds public bool TryGetService(string serviceId, int majorVersion,
out object service). See [implemented Scene API](SCENE-API.md) for discovery,
required runtime, and the exact read-only snapshot capabilities. This member
is not present in older hosts. The base IPluginV1 interface remains unchanged.
No editing, undo/redo or complete scene coverage is available. The proposed
future methods are not implemented.
