# BTBx64 Plugin SDK — API v1

**Source-only SDK: create and compile plugins without proprietary BTB binaries.**

This specification documents the implemented managed API v1 and R6 manifest
format, and the implemented read-only Scene API R21 development candidate. The public v0.1.3 migration installer is not advertised as containing
this host; a compatible runtime must be supplied separately. R6 was tested in
the laboratory; Windows interactive acceptance is pending.

| Document | Purpose |
| --- | --- |
| [Quickstart](QUICKSTART.md) | Build and install a first plugin |
| [API contract](API.md) | Exact CLR identity, signatures and lifecycle |
| [JSON manifests](MANIFEST.md) | Default menus, metadata and user overrides |
| [Schema](manifest.schema.json) | Machine-readable authoring schema |
| [Implemented scene API](SCENE-API.md) | R1/R2/R4/R5/R6/R7/R8/R9/R10/R11/R12/R13/R14/R15/R16/R17/R18/R21 native snapshot contract and usage |
| [Changelog](CHANGELOG.md) | Verified development increments |
| [Scene integration](SCENE-INTEGRATION.md) | Technical geometry, imagery, roads, nodes, materials, objects and transactions |
| [Proposed scene API](SCENE-API-PROPOSAL.md) | Future typed read/write service specification; not implemented |
| [Development and delivery](DEVELOPMENT.md) | Build, safety, packaging, testing and troubleshooting |
| [AI development instructions](AI-DEVELOPMENT.md) | Instructions for independent coding agents |
| [Reference source](reference/PluginApi.cs) | Compile-only assembly; never deploy |
| [Hello example](examples/Hello/) | Menu, toolbar, dialog |
| [KML inspector](examples/KmlInspector/) | Independent geographic-file processing |
| [Scene Inspector](examples/SceneInspector/) | Native read-only scene inspection |
| [Spline reader](examples/SplineReader/) | Native spline sampling helper |
| [Control point reader](examples/ControlPointReader/) | Native line modes and Bezier control offsets |
| [Profile reader](examples/ProfileReader/) | Configured road shapes and material spans |
| [Width/camber reader](examples/WidthCamberReader/) | Configured width multipliers and camber angles |
| [Object reader](examples/ObjectReader/) | Stored object instances and SObject paths |
| [Wall/catalog reader](examples/WallCatalogReader/) | Stored wall profiles and loaded package metadata |
| [Asset reader](examples/AssetReader/) | Typed loaded asset entries |
| [Cloud reader](examples/CloudReader/) | Cached metadata and bounded CPU point pages |
| [Race data reader](examples/RaceDataReader/) | Stored cameras, race paths and waypoints |
| [Race details reader](examples/RaceDetailsReader/) | Timing gates, corridors, raw waypoint links |
| [Assembly reader](examples/AssemblyReader/) | Group memberships, templates and sectional keys |
| [Texture chart reader](examples/TextureChartReader/) | Stored sectional UV-gradient overrides |
| [Cache reader](examples/CacheReader/) | Stored hierarchy matrices and mesh summaries |
| [Race cache reader](examples/RaceCacheReader/) | Stored race matrices and pacenote metadata |
| [Spatial reader](examples/SpatialReader/) | Bounded logical geometry spatial queries |
| [Edit preflight reader](examples/EditPreflightReader/) | Read-only road rename validation |
| [Native read reader](examples/NativeReadReader/) | Material, asset, terrain and export definition access |
| [Validation](validation/README.md) | Actual test evidence |

Compile the API reference as its own assembly, then reference it from your
plugin. Distribute only plugin-owned files. The real runtime supplies the API
assembly. No host, original commercial code, proprietary asset, or binary is
provided by this SDK. The scene API proposal is a design target, not an
implemented API. Never generate calls to proposed methods as though they exist. The implemented subset is specified in SCENE-API.md.

See [Native read coverage and architecture audit](READ-COVERAGE.md) for the current read-access gaps.
