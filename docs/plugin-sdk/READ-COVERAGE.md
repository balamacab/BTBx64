# Native read coverage and architecture audit

| Native domain / source | SDK coverage | Remaining read gate |
|---|---|---|
| Venue, Tracks, Nodes, modifiers | Native configured data, native spline sampler, stored material rows and flags | Native resolved surface, exact station, straight-mode discrepancy, complete road settings |
| Terrain, TerrainFace, TerrainAnchor | Logical faces, shared anchors, materials, stored UV/normal settings | Actual rendered triangle/vertex channels; linked corners and mesh ownership |
| Surface.Mesh, TerrainArea.Mesh | Native acquisition audited, R3 decoder WIP | Real device locks, index format, subset mapping and parity |
| BobsMaterial, BobsTextureMap, BobsTextureCoordinates | Stored properties, animation, visibility, five maps and mapping coefficients for XPack materials | Project-only material ownership, effective shader/blend and mapping parity |
| BobsTexture, Venue.Textures, BackgroundImage | Cached dimensions/mips, paths and native plane | Raster content, affine/CRS and native import metadata |
| BObject.PolyLists, BObjectVertice | Stored original positions, normal/tangent/binormal, UV0/1, alpha, raw polygon IDs and bounds | Validated topology, contact/light definitions, full dependencies and resolved world geometry |
| SObject, SObjectInstance | Native pattern definitions, flags, path, sectional keys/charts, stored mesh counts | Actual generated piece and mesh access, evaluated scaling |
| Walls, CrossSection | Configured paths/profile/material spans, loaded cross-section definitions | Resolved wall surface and mesh |
| PointCloudData | Metadata and bounded native storage pages | Native query/index semantics, full classification/settings |
| Driveline, Camera | Configured/cached race, camera and pacenote data | Resolved geometry and connectivity |
| Venue export fields | Native rFactor/Racer/RBR configuration subset | Remaining native and GamingFer extension configuration |
| Editor/frmMain | Host ownership and selection flags in some domains | Viewport state, active tool, selection completeness, document lifecycle |
| Native spatial queries | R17 detached logical scan, no native collision parity | Audit native Venue.FindHighestIntersect / FindClosestIntersect and Track.FindNearestSection; no substitute algorithms |
| Transactions | R18 preflight, R19/R20 private WIP | Deferred until native read coverage complete |

Architecture: stable facade, one authoritative native engine. Internal improvements do not require new public APIs. R21 adds data that was previously inaccessible, not an optimization interface. R17 remains ABI-compatible but duplicates logical spatial processing in the SDK; preserve published semantics pending native parity, do not build a second spatial index. Core-only optimizations should benefit existing calls. Inventory includes all public members of top-level BobsBits types and detailed audited getter IL for selected read domains. Not all getters are read-only. Read coverage remains incomplete; no claim of full native access.
