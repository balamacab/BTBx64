# JSON manifest — schema version 1 (R6)

Every new plugin supplies UTF-8 JSON adjacent to the DLL, same basename.
Use the [example](examples/Hello/ExampleVendor.BTB.HelloPlugin.json),
[schema](manifest.schema.json) and [linter](tools/validate-manifest.py).
The runtime parser is authoritative. The authoring schema requires explicit
metadata/defaults even where the runtime allows omission.

| Field | Type | Meaning |
| --- | --- | --- |
| schemaVersion | integer | Exactly 1 |
| id | string | Stable exact IPluginV1.Id |
| name | string | Display name, max160 nonblank |
| version | string | Real release version, max64 |
| author | string | Publisher, max160 |
| description | string | Purpose, max1024 |
| apiVersion | integer | Exactly 1 |
| defaultEnabled | boolean | Initial activation, default true |
| menu | object | Required |
| menu.path | string | Required menu/submenu path |
| menu.pathOrder | signed int32 | Group rank, default100 |
| menu.section | string | Shared heading, empty for none |
| menu.sectionOrder | signed int32 | Section rank, default100 |
| menu.order | signed int32 | Command rank, default100 |
| menu.separatorBeforeSection | boolean | Divider before non-first section, default false |
| menu.separatorBeforeMenu | boolean | Divider before submenu, default false |

ID ASCII [A-Za-z0-9._-]{1,128}; no reserved IDs. Paths slash-separated, max240
characters, 1–6 nonempty trimmed segments max80 each. No controls, ampersand,
backslash, pipe or labels "-", ".", ".."; first segment cannot be Plugins.
Section follows label rules, no slash, empty allowed. Metadata excludes control
characters. JSON <=64 KiB, one object, depth <=16, no duplicate keys, no floats,
signed 32-bit integers only. Unknown fields are not implemented features.
The linter uses stricter authoring checks (all fields explicit; unknown keys
rejected). Missing sidecars remain compatible with older API fallback.
Invalid installed JSON is logged and falls back to native/API defaults;
invalid new JSON is rejected by manager installation. Valid manifest whose ID
doesn't match DLL causes registration failure.

## Default organization

Rank paths by pathOrder then ordinal case-insensitive path, sections by
sectionOrder then name, commands by order then filename. If hints disagree,
minimum path/section rank used and separator hints combined. Space ranks by
100; share group names/ranks so headings are not duplicated. Menu creation
follows registration order, does not reposition native top-level menus.

| Path | pathOrder | Section | sectionOrder | Commands and rank |
| --- | ---: | --- | ---: | --- |
| Rally | 100 | Stage development | 100 | Import Stage 100; Stage Generator 200 |
| Rally/Terrain | 200 | Elevation | 100 | Generate Topography 100; Import Terrain GeoTIFF 200; Import Point Cloud LAS 300 |
| Rally/Terrain | 200 | Mesh | 200 | Generate Surface Mesh 100; Normalize Roadside Transition 200 |
| Rally/Terrain | 200 | Imagery and layers | 300 | Generate Aerial Raster 100; External Terrain Manager 200 |
| Rally/Road geometry | 300 | (none) | 100 | Generate Road Crown 100; Generate Road Camber 200; Attach Terrain Nodes to Road 300 |
| Rally/Visibility | 400 | (none) | 100 | Analyze Road Obstructions 100; Restore Object Visibility 200; Optimize Terrain by Visibility 300 |

Terrain has separatorBeforeMenu=true; Mesh and Imagery and layers have
separatorBeforeSection=true. Do not claim built-in IDs or names.

## User customization

User configuration > JSON defaults > API fallback. Plugins/plugins.order is
user-owned, never distribute or overwrite it. R6 manager provides Set menu,
Move up/down, headings, separators, cascading menus, enable state, Use default,
Reset layout to defaults, and effective/default paths and custom indicators.
Reset layout preserves activation and installed files. Save persists; Cancel
does not write. Restart applies changes.

R6 reads V1/V2 and writes V3 snapshots, including automatic default mode that
regenerates defaults while retaining activation. Personalized mode preserves
saved order/decorations and explicit locations; noncustomized rows may follow
changed default paths, new plugins get defaults. Rank changes do not force
reordering of personalized layouts. Older hosts cannot parse V3; retain old
configuration for rollback. The old standalone preset is superseded.
No plugin may write the internal order format directly.
