# GamingFer | Bob’s Track Builder modernization

**Making real-world racing environments easier to build.**

From geographically accurate kart circuits to long rally stages, GamingFer is extending Bob’s Track Builder (BTB) to handle the scale and complexity of modern track-building projects while retaining the editor’s familiar workflow.

GamingFer is an independent sim-racing development initiative based in Colombia, focused on real-world geography, believable driving environments and practical tools for track creators.

[Project website](https://www.gamingfer.com) · [Development issues](https://github.com/balamacab/BTBx64/issues) · [64-bit development](https://github.com/balamacab/BTBx64/issues/24)

## Latest public preview

**[v0.1.6 — Guateque / RBR Pipeline Preview](https://github.com/balamacab/BTBx64/releases/tag/v0.1.6)**

[BTBx64 Base ZIP](https://github.com/balamacab/BTBx64/releases/download/v0.1.6/GamingFer-BTBx64-v0.1.6-Base.zip) · [Full Bundle ZIP (Blender and Gmsh)](https://github.com/balamacab/BTBx64/releases/download/v0.1.6/GamingFer-BTBx64-v0.1.6-Bundle.zip) · [Release notes](docs/RELEASE-v0.1.6.md) · [Cumulative changelog](CHANGELOG.md) · [SHA-256 checksums](manifests/SHA256SUMS-v0.1.6.txt)

The latest preview introduces the Guateque-tested RBR Spatial Shadows and normal-source correction, Colour Harmonization and independent terrain/vegetation RGB compensation, native contact shadows, floating viewport controls, loading progress and authored rFactor vertex alpha. Extract either ZIP into a separate copy of your legitimately obtained BTB installation; obtain the official RBR exporter rc.7 separately. The combined public build is a preview, with offline validation and fresh Windows/in-game acceptance pending.

The [v0.1.3 Full Migration Installer](https://github.com/balamacab/BTBx64/releases/tag/v0.1.3) remains the previous regular release.

## Plugin SDK and API specification

**[BTBx64 Plugin SDK — source-only developer documentation](docs/plugin-sdk/README.md)**

Developers and AI coding agents can build independent managed plugins without access to the original BTB binaries. The SDK includes the exact API v1 compile-only contract, C# examples, Windows and Mono build instructions, JSON manifest schema, menu organization and user customization rules, validation and packaging guidance.

See the [technical scene integration specification](docs/plugin-sdk/SCENE-INTEGRATION.md) for meshes, roads, nodes, imagery, point clouds, materials, objects and SObjects, and the [proposed scene service](docs/plugin-sdk/SCENE-API-PROPOSAL.md) for future typed editing contracts. The current [Scene API R2 development candidate](docs/plugin-sdk/SCENE-API.md) exposes native read-only snapshots and spline sampling; native scene editing and the proposed full scene API are not implemented. The compatible runtime host remains a development feature, not a claim of availability in the v0.1.3 installer.

## Why modernize BTB?

Large point clouds, detailed terrain, long roads and hundreds of thousands of placed objects expose performance and memory limitations in the original editor. Operations such as moving terrain anchors, selecting vegetation, deleting objects and saving a project can become impractical even on modern hardware.

The project addresses those bottlenecks at the algorithm and workflow level rather than simply reducing scene detail. Development combines hands-on track building, AI-assisted software engineering, binary-level compatibility work, reproducible tests and feedback from real modelling projects.

## Performance highlights

### Real Windows editor results

Recorded during development and testing on 1 December 2026:

| Operation | Workload | Recorded result |
| --- | --- | ---: |
| Roadside object placement and finalization (01J) | 669,169 objects across 14 road segments | **19.919 s** |
| Placement phase alone | Same operation | 18.442 s |
| Object-buffer construction | Same operation | 0.662 s |
| Initial draw call | Same operation | 0.093 s |
| Undo snapshot | Same operation | 0.722 s |
| Batch deletion: group/model removal (01L) | 543,526 objects removed | **0.693 s** |

The deletion measurement covers the group/model removal phase, not the entire delete-and-redraw operation. The draw figure is CPU elapsed time for the call, not a GPU timestamp or an FPS measurement. These are recorded workloads, not matched before/after speedup claims. The user confirmed that the mass-deletion improvement worked well.

Earlier Windows testing also confirmed the usefulness of deferred object updates, localized terrain updates, improvements to ground queries and SObject generation, robust terrain filling and the two-stage road-corridor generator.

### Controlled laboratory results

The following measurements isolate individual algorithms in the development environment; they are **not** complete Windows editor benchmarks.

| Optimization | Test workload | Result |
| --- | --- | --- |
| Spatial minimum-separation index | 12,000 placement candidates; identical 9,383 accepted positions | 47,649,342 → 17,346 exact distance comparisons |
| Indexed Undo selection lookup | 240,000 object identities | 57 ms to build and query the index |
| Bulk object deletion | 669,169 object instances and native group/model cleanup | 5.874 s, excluding rendering and Undo |
| Packed object serialization | 669,169 native object records, median of three runs | 1.215 s → 0.320 s (**3.8×** faster for this stage) |
| Indexed lasso selection (01Q) | 669,169 identity checks and insertions | 144 ms, membership stage only |

The spatial index preserves the original acceptance decisions in the test. The packed serializer produced byte-identical 52,134,953-byte outputs with identical SHA-256 hashes. The lasso tests also verified cumulative selection order and 60,000 projections against the original projection arithmetic. Full-project save/reopen, actual lasso response and rendering performance still require Windows validation.

## What has been improved?

### 1. Editing and terrain performance

- Explicit controls to pause object updates, edit the terrain and recalculate affected or all objects when needed.
- Localized terrain invalidation, batched anchor processing and cached spatial queries, with conservative native fallbacks.
- Faster vertical ground queries through spatial indexing and reuse of road/terrain geometry.
- More efficient SObject generation through spline-distance lookup, cached calculations and bulk vertex/index writes.
- Responsive preview of surface cuts while dragging, followed by the native geometry commit when the operation finishes.
- A targeted CUDA worker for comparing changed geometry and computing affected bounds. GPU acceleration is limited to that operation; it is not a GPU rewrite of BTB.

### 2. Dense scenes and object management

- **Place objects along all road segments:** one batch operation, total estimate, indexed minimum separation, reused model registration and consolidated buffer/Undo updates.
- **Mass deletion:** compact group and model lists instead of repeatedly searching and shifting large collections; preserve hidden objects and native cleanup.
- **Faster Undo and saving:** replace repeated linear selection searches with scoped lookup indices and pack binary object records without changing the tested file layout.
- **Fast SObject editing:** temporarily omit individual-object drawing while working with SObjects; restore normal drawing without changing stored visibility, collision or export settings. Candidate awaiting Windows validation.
- **Lasso selection:** indexed membership, cached view projection and conservative bounds rejection while retaining the original polygon test and selection order. Latest compiled candidate; Windows validation pending.
- **Drive camera:** elapsed-time-based movement instead of a fixed distance per frame. This addresses the coupling of camera speed to rendering throughput, not low FPS itself. Candidate awaiting Windows validation.

### 3. Terrain construction and editing

- Robust polygon filling and constrained triangulation that preserve existing boundary nodes and edges.
- Adaptive **Mesh Fill (2–5 m)** for irregular gaps, with denser sampling near boundaries and subdivision of new long closing edges.
- Improved contour recovery and conservative handling of degenerate or intersecting geometry.
- **Generate Surface Mesh:** automatically create native roadside terrain along both sides of all road segments, then generate an adaptive outer mesh from the native terrain boundary. The two-stage approach was accepted in Windows testing.
- **Align Terrain to Point Cloud:** a local terrain brush with separate editing and sampling radii, avoiding a global elevation recalculation. Functionally accepted.
- **Flatten Roadside Terrain:** candidate workflow for aligning existing roadside terrain to the actual calculated road edges, with a configurable distance and without changing horizontal coordinates.

### 4. Real-world data and long rally routes

- GeoTIFF elevation raster import (DTM/DSM) with optional georeferenced aerial imagery, configurable sampling, bilinear elevation interpolation and RGB point-cloud colouring. The original GeoTIFF workflow was accepted in Windows.
- Larger raster extents through controlled sampling, retaining a valid-point budget rather than a fixed geographic extent.
- A dedicated **Rally** workspace for geographic-data import, topography and terrain generation.
- KML route import with elevation fallback, a common vertical reference and automatic open-route segmentation (default 5 km, with 10 cm total overlap).
- Configurable Gaussian road-cloud smoothing by neighbourhood radius and iteration count, preserving raw surrounding terrain.
- Point-cloud management, including a candidate command to delete an individual cloud or scan without deleting source files.

The extended geographic workflow has passed component tests, but complete long-route import, seam integrity, save/reopen and simulator export have not all been validated in Windows. The existing manual control of elevation application is retained.

### 5. Workspace and reliability

- Candidate detachable Top, Front, Side and 3D views for multi-monitor editing.
- Candidate detachable, resizable toolbar with native-style object-update icons.
- Candidate configurable autosave (10 minutes by default) with five rotating Venue backups; original manual save remains available. Atomic replacement applies to the Venue file, not all external point-cloud files.
- Targeted diagnostic logging, reversible quiet builds and staged, hash-checked installations with rollback.

## A working experimental 64-bit editor

A major milestone is the experimental x64 branch. The original 32-bit managed application has been retargeted to AMD64 and its incompatible legacy Managed DirectX dependencies replaced with a compatibility layer over SharpDX and native Direct3D 9/D3DX.

The work has progressed beyond a memory-addressing proof of concept. Windows testing confirmed editor startup, road creation, terrain creation, the tested terrain context commands, edge pulling/splitting, individual object placement and large-scale placement/deletion.

Compatibility fixes address legacy shaders, mesh buffer ownership and locking, threaded Direct3D access and original matrix-transform semantics. The topography candidate also replaces its obsolete fixed x86 address-space check with a conservative available-memory budget.

The initial port preserved 5,900 existing managed method bodies and 58 embedded resources. A separate address-space probe successfully reserved 5 GiB of virtual address space and accessed locations 4 GiB apart; this does **not** demonstrate that the editor has processed a real project using more than 4 GiB of committed memory.

The original x86 installation remains separate. The x64 editor is experimental, not a production release: full save/reopen, all export paths, device reset, sustained large-scene rendering and real beyond-4-GiB workloads still need validation. See [issue #24](https://github.com/balamacab/BTBx64/issues/24).

## Current status and roadmap

**Development snapshot — 1 December 2026:** Adapter01Q is the latest compiled x64 candidate, with the earlier object, terrain and serialization improvements carried forward. Mass placement and deletion have real Windows evidence; the latest lasso, packed-save and SObject fast-edit changes remain candidates for full interactive validation.

The next priorities are:

- Validate and profile selection, editing, saving and driving in very dense scenes.
- Complete the proposed invisible collision walls for rally route boundaries; this work is paused, not implemented.
- Extend the geographic workflow to LAS/LAZ, aerial raster generation and AI-assisted landscape classification.
- Convert classified areas into editable terrain/material regions and place environment objects with controlled density and road exclusion.
- Improve route diagnostics, segment connections and simulator-export validation.

The original OptiX ray-query experiment was rejected after real editor performance regressed. The retained CPU spatial-query work and limited CUDA geometry-difference worker are distinct from that experiment. The goal is practical, measured improvement, not GPU acceleration for its own sake.

## Engineering and project tracking

Changes are introduced incrementally, with binary compatibility checks, native and synthetic regression tests, measured workloads, conservative fallbacks and feedback from real projects. A compiled candidate, a successful laboratory test and a Windows-validated improvement are treated as different milestones.

This private repository tracks progress, planned improvements and validation through [GitHub Issues](https://github.com/balamacab/BTBx64/issues). Detailed source, test evidence and development binaries are maintained privately outside this repository.

This is an independent extension and research effort; it is not an official release of Bob’s Track Builder and does not imply affiliation with its original developer. Original proprietary software is not distributed through this repository.
