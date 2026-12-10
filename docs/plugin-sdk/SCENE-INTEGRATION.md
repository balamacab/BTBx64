# Technical scene integration: geometry, roads, nodes and imagery

## Availability and boundaries

The original R6 API v1 exposes registration and UI ownership only. The
additive Scene API R21 candidate now exposes the read-only subset documented
in [SCENE-API.md](SCENE-API.md). All descriptions of future writes below remain
design guidance, not callable methods. The [proposal](SCENE-API-PROPOSAL.md)
is not an implemented contract.

| Domain | R21 public candidate access |
| --- | --- |
| Project / venue | Name, observed session, local frame and export configuration subset |
| Roads / nodes | Control-node snapshots, native centerline samples, configured line modes, Bezier control offsets, raw profile definitions, material spans, configured width/camber modifiers, native stored surface rows |
| Terrain | Logical faces and shared anchors; no rendered buffers |
| Materials | Stored material definitions, five texture maps, blend references and weights, terrain primary UV and normal settings |
| Background imagery | Asset and plane corners; no raster import or CRS transform |
| Objects / SObjects | Stored instance transforms/flags, SObject paths, hierarchy cache, mesh summaries, sectional texture charts; no resolved world geometry or generated pieces |
| Walls | Stored paths, flags, raw configured profiles and material spans |
| XPack catalog | Loaded metadata, object vertex attributes, material/texture definitions, SObject patterns and cross-section assets; no file I/O |
| Edit preflight | Read-only road rename observation and conflict check; no commit or undo |
| Spatial queries | Bounded nearest road node/chord and free logical terrain downward ray; no rendered mesh or index |
| Point clouds | Cached metadata and bounded CPU pages; no spatial queries or writes |
| Cameras / drivelines | Stored camera configuration, paths, placements, timing gates, corridors, waypoint details, cached transforms and pacenotes; no generation |
| Object assemblies | Group memberships, stored child templates, SObject patterns and sectional keys; no expansion |
| Other scene domains | Not exposed |
| Edits, undo, export, rendering | Not exposed |

## 1. Coordinates and units

Use metres for positions, distances and elevations; radians for math, explicit
degrees at UI boundary; camber slope is rise/run, not degrees or percent unless
tagged. Coordinates need an explicit frame identifier and axis conventions.
The modernized geographic workflow uses a common local frame for road and terrain;
it is unsafe to guess axis order, handedness, origin or vertical datum for
arbitrary venues. A future service must expose them. Keep geodetic longitude,
latitude (degrees), height (metres), horizontal CRS (EPSG when known) and vertical
datum separate from local editor XYZ. Never assume EPSG:4326 angular distances are
metres. Preserve double precision during geodetic transforms; convert to native
precision only at validated commit. Reuse one frame for all imported content.
Orthometric DEM heights and ellipsoidal heights are different; missing datum
is unknown, not zero. No implicit conversion.

## 2. Meshes and topology

Represent indexed geometry with vertex positions, triangle indices, normals,
UVs and per-face material slots. Specify whether UVs/normals are per vertex,
per corner, or indexed independently (UV seams/hard normals may require split
vertices). IDs of logical vertices/anchors must be independent of array offsets.
A mesh snapshot needs ID, revision, coordinate frame, bounds, vertex attributes,
face indices, material references, optional semantic region (road, shoulder,
terrain) and ownership/boundary flags. Never assume every mesh is manifold or
closed; terrain is commonly an open surface. Validate finite coordinates,
indices in range, degenerate triangles, orientation/winding, duplicate faces,
self-intersection risks, expected boundary loops and normals. Specify units
and winding. Preserve vertices at existing shared anchors and joins. Do not
indiscriminately weld nearby vertices across UV seams or distinct road sections.
Use constrained triangulation for holes/outer boundaries; maintain inner loops,
road/shoulder boundaries, and target mesh density. User-selected polygons only
must change for local material edits. Do not silently alter unrelated terrain.

Read: obtain immutable revisioned snapshot and selected IDs, chunk large arrays.
Compute: work on copies in worker threads; derive topology, normals and UVs.
Write (future): submit a validated replacement/patch with expected revision;
native service handles anchor remap, ownership, undo, collision/render/export
invalidation and atomic commit. Never write raw native arrays or recreate
project binary files externally. Test seams, shared indices, negative/zero
area, large corridors, geometry parity, save/reopen and export.

## 3. Roads, control nodes and cross-sections

A road has stable ID, ordered control nodes, open/closed topology, stations
along arc length, sampled spline geometry, width and cross-section profile.
Node positions alone are insufficient to recreate the native road: interpolation,
tangents, elevation/camber, shape and segment settings matter. A control-node
record should include stable ID, road ID, order, position, native-supported
tangent/profile properties with explicit units. Stationing is metres from
road start; closed roads wrap, open roads clamp or reject out-of-range queries
according to specified service. Road cross-section offsets are signed lateral
metres; explicit left/right convention required. Sample actual road surface,
not only centerline. For automatic camber or crown preserve existing user
profile unless explicitly editing it; distinguish slope ratio, degrees and
percent. Native spline sampler must be authoritative, not an assumed Catmull-Rom
or Bezier approximation. Do not infer native interpolation from a screenshot.

Future road operations: list roads/nodes, read spline/profile snapshot, sample
at stations and lateral offsets, move selected control nodes, insert/delete
nodes with topology validation, apply camber/profile changes, rebuild once per
batch. Transaction must propagate road/terrain anchors, shoulders, dependent
objects, UVs, collision and editor undo. Test open route, loop closure,
intersections, seam overlap, sharp bends, elevation and camber consistency.
A node ID is not a mesh index. Avoid applying edits after road revision changed.

## 4. Point clouds and topography

Point record: local XYZ metres, optional RGB, intensity, category/classification,
source/provenance, invalidity flags. Snapshot includes frame, CRS/vertical
datum, point count, bounds, chunk identity, sampling resolution and coverage.
LAS, GeoTIFF and KML are external interchange, not direct scene-access APIs.
Read-only preprocessing can parse documented formats outside BTB and produce
a file for existing native import workflow. Use streaming/chunks, explicit
maximum points/memory and cancellation. Preserve raw data. Distinguish terrain
ground points from road/profile and other samples; do not merge them merely
because their locations are close. Respect nodata, NaN, masks, gaps and water
provenance. Never set unknown inland elevation to zero. For water reconstruction
use documented terrain/shoreline data and vertical reference; do not substitute
a coarse DEM for valid primary samples silently. Import plan must validate
frame, units, ownership and budget. Future commit uses native cloud creation,
index invalidation and undo; no public import method today.

## 5. Images, aerial rasters and texture mapping

Raster data needs width/height, pixel format, affine geotransform, CRS, pixel
center vs edge convention, nodata/alpha, provider/time/attribution, resolution
and bounds. XYZ map tiles use a specific projection/grid (commonly Web Mercator);
do not identify pixel offsets with local metres without transformation.
GeoTIFF affine may have rotation/skew; handle pixel-is-point vs pixel-is-area
and Y direction explicitly. Derive local/world-to-image transform and UVs from
known frame; do not assume V increases north. Verify known control points,
seams, image coverage and orientation. Keep source RGB separate from analytical
masks; categories use nearest-neighbor, imagery resampling as appropriate.
Do not mix providers or change selection without user approval.

Large imagery: tile/cache/chunk, preserve source resolution when required,
budget textures and memory, bound decoding, use mipmaps and supported formats
(e.g. DDS with power-of-two dimensions when producing compatible XPack assets;
verify target pipeline requirements). Store texture assets and transforms
independently; do not bake wrong UVs or hide source errors. Future raster service
should stage images, preview bounds, create texture/material references,
assign primary texture/UV transform to selected faces, then commit atomically.
Native rendering APIs and actual texture upload are not part of v1.

## 6. Materials and polygon editing

Read material ID, texture IDs, texture format, UV channel, tiling/offset/rotation,
primary/secondary slots, blend weights/masks and target surface attributes.
Material edits apply to explicitly selected faces or a named target scope,
not whole project by default. Distinguish editing material parameters from
changing face assignment. If material shared by unselected faces, clone or
use native scoped override instead of changing shared asset globally.
Preserve blending/secondary layer when adjusting primary material; preserve
UV seams and winding. A future service must expose slot and scope semantics
and native undo. Texture files are not equivalent to material instances.
Validate material references, supported formats, collision/surface export
metadata and render/export parity. R21 exposes loaded native material definitions, texture mapping settings and stored terrain overrides. Effective rendered values and editing remain unavailable.

## 7. Objects, SObjects, instances

R7 provides the read-only stored instance subset in SCENE-API.md. The remaining design guidance below is not yet implemented.

Separate asset/model ID from instance ID. Instance includes transform,
orientation convention, scale, visibility flags, ground anchoring, collision,
export role and ownership. Repeated SObjects have path/segment identity,
start/middle/end piece selection, spacing and scaling/origin rules; preserve
existing template dimensions and per-piece origin rather than rebuilding
instances from bounding boxes. Batch create/update/delete by stable IDs.
Maintain shared assets, group memberships, derived instance buffers, spatial
indices, ground queries and undo. Culling changes draw visibility, not
persistent export or collision state. Test dense scenes, repeated structures,
origin/scale, hidden objects, save/reopen and exporter consumption.

## 8. Transactions, concurrency and validation

Snapshot read on host-authorized UI boundary, copy immutable records to
workers. Long calculations and downloads happen outside the UI thread.
Result staged as edit plan with expected project revision and entity revisions;
verify IDs still exist. Native write transaction validates all changes first,
commits as one undo operation, rolls back entirely on failure/cancel and
invalidates each affected derived cache exactly once. Do not update geometry
or scene behind editor's undo or save system. Do not claim atomicity if native
API cannot provide it. Provide explicit dry run and preview for large changes.
Save/reopen and simulator exports must consume the same committed state.

Each new integration needs regression mapping: editor views, terrain and road
alignment, selection, object/SObject dependencies, AI/export, collision,
serialization, undo/redo, resource usage, CPU/GPU parity and no-driver behavior.
Validate actual data and failures, not just UI registration. The future scene
service must implement these guarantees before exposing mutable operations.
