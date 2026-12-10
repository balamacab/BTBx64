# Native scene API — R21 development candidate

Implemented and verified on native R19/R23 test fixtures. Requires the compatible
Scene API R21 runtime candidate and the R6-derived plugin host. **Not yet an
advertised feature of the public v0.1.3 installer.** Windows full-editor
acceptance is pending. The future transaction and full-scene proposal is not
implemented.

Compile [PluginApi.cs](reference/PluginApi.cs) and
[SceneApi.cs](reference/SceneApi.cs) separately into their same-name reference
assemblies. Both are unsigned version 0.0.0.0, x64 CLR2-compatible.
Never distribute those reference assemblies with plugins. The real host supplies
GamingFer.BTB.Plugins.dll and GamingFer.BTB.Scene.dll. No native editor type
appears in the public scene contract.

## Discovery and capture

Optional additive member on PluginContext:
```csharp
public bool TryGetService(string serviceId, int majorVersion, out object service);
```

Use service ID "btb.scene", major version 1, then cast to ISceneV1.
On earlier plugin hosts without this member, detect the documented member by reflection
as in [SceneInspector](examples/SceneInspector/SceneInspector.cs), or require
the newer host explicitly. A false result means the service is unavailable.
Check GetCapabilities before requesting a capability added in a later revision.
Call Capture on the BTB UI thread; do not pump messages during capture.
Snapshot records are detached and may be processed on workers afterward.

```csharp
// Requires compatible host and scene service.
object service;
if (context.TryGetService("btb.scene", 1, out service))
{
    ISceneV1 scene = service as ISceneV1;
    if (scene != null &&
        (scene.GetCapabilities() & SceneCapabilities.RoadSplines) != 0)
    {
        SceneResult result = scene.Capture(new CaptureOptions {
            Include = SceneCapabilities.RoadSplines,
            SplineIntervalsPerSegment = 16,
            MaxRecords = 100000
        });
        if (result.Status == SceneStatus.Ok)
        {
            foreach (RoadSnapshot road in result.Snapshot.Roads)
                foreach (SplineSegmentSnapshot segment in road.SplineSegments)
                    foreach (SplineSample sample in segment.Samples)
                    {
                        Vec3 point = sample.Position;
                        // Analyze detached local XYZ metres here.
                    }
        }
    }
}
```

## Implemented coverage

| Capability flag | Value | Snapshot data |
| --- | ---: | --- |
| Project | 1 | Name, observed venue session identity, coordinate convention |
| RoadNodes | 2 | Road properties and ordered nodes, position and selection |
| LogicalTerrain | 4 | Terrain areas, logical faces, shared anchors, material paths and blend |
| BackgroundImages | 8 | Asset path, visibility, native plane corners |
| RoadSplines | 16 | Native centerline samples per segment (R2 addition) |
| RoadControlPoints | 32 | Native configured line mode and Bezier entry/exit offsets (R4 addition) |
| RoadProfiles | 64 | Configured surface modifiers, raw shape points and material spans (R5 addition) |
| RoadWidthCamber | 128 | Configured width multipliers and camber angles (R6 addition) |
| Objects | 256 | Stored ordinary object instances from asset instance lists (R7 addition) |
| SObjects | 512 | SObject instance metadata and path nodes (R7 addition) |
| Walls | 1024 | Stored wall paths, flags and configured profiles (R8 addition) |
| XPackCatalog | 2048 | Loaded project package metadata and asset counts (R8 addition) |
| XPackAssets | 4096 | Individual loaded package asset entries (R9 addition) |
| PointClouds | 8192 | Loaded cloud metadata and cached counters (R10 addition) |
| PointCloudPoints | 16384 | Bounded CPU point page (R10 addition) |
| Cameras | 32768 | Stored camera configuration and movement paths (R11 addition) |
| Drivelines | 65536 | Stored race paths, placement arrays and selected configuration (R11 addition) |
| StoredWaypoints | 131072 | Existing native waypoint buffer subset (R11 addition) |
| RaceDefinitions | 262144 | Timing gates, corridor and placement definitions (R12 addition) |
| WaypointDetails | 524288 | Raw cached waypoint links, sector and corridor (R12 addition) |
| ObjectGroups | 1048576 | Native group membership occurrences (R13 addition) |
| ObjectTemplates | 2097152 | Stored complex-object child templates (R13 addition) |
| SObjectDefinitions | 4194304 | Stored piece patterns and sectional scale keys (R13 addition) |
| SectionalTextureCharts | 8388608 | Stored sectional UV gradient overrides (R14 addition) |
| ObjectHierarchyCache | 16777216 | Stored hierarchy occurrence matrices (R15 addition) |
| SObjectMeshCache | 33554432 | Stored mesh summary counts and material references (R15 addition) |
| RaceTransforms | 67108864 | Stored race placement, gate, corridor and waypoint matrices (R16 addition) |
| Pacenotes | 134217728 | Stored pacenote occurrences and call metadata (R16 addition) |

Default Include remains 1+2+4+8. Project is always included. RoadSplines, RoadControlPoints, RoadProfiles and RoadWidthCamber
automatically include RoadNodes. Other flags not requested return empty
collections. Check Included to interpret results. GetCapabilities reports
supported domains, not whether a project is currently available.

MaxRecords defaults to 100000, valid range 1..1000000. Project, roads, nodes,
unique anchors, areas, faces, backgrounds, spline segments, samples, each Bezier control pair, profile modifier, active shape point and active material span, width modifier and camber modifier count
against the budget. This is not a byte budget or a streaming API. Capture can
be slow on large scenes. Invalid flags/options, unavailable project, not-ready
project, invalid coordinates/topology, budget failures and wrong thread return
explicit status with no partial snapshot. See exact enum in SceneApi.cs.
Only consume Snapshot when Status is Ok.

## Identity, geometry and materials

CaptureId is unique to a capture. Entity IDs are capture-local, not persistent
handles, not revision tokens, and not valid for editing. ProjectId tracks an
observed venue object/session, not a cross-save identity. Coordinates are native
local XYZ metres, Y elevation, horizontal X/Z; handedness and geographic
transform are not exposed. HorizontalCrs and VerticalDatum can be null.

RoadSnapshot.Nodes contains ordered control points; their selection/visibility
are native flags. TerrainAreaSnapshot.Faces contains logical triangular faces,
each with three AnchorIds referring to the shared AnchorSnapshot list.
Free terrain anchor positions are valid only when PositionValid is true.
Road-linked anchors are not rendered corner positions; never use their
placeholder coordinates. HasRoadLink identifies linked faces. NativeTrackIndex
is a native collection index, not stable identity; RoadId is null unless a
matching road was included. Material paths are identifiers, not guaranteed file
locations. BlendWeights are copied from the native face; may be null. BackgroundId
is a capture-local reference if the image domain is requested. Background plane
corners are local geometry, not a georeferencing transform.

## Native road spline sampling

Request RoadSplines explicitly. SplineIntervalsPerSegment defaults to 16, valid
1..1024. For n >= 2 nodes, open roads have n-1 segments and closed roads n,
including last-to-first closure. Fewer than two nodes yields no segments.
Native node IDs must match collection order. Each segment has a zero-based
SegmentIndex, StartNodeId, EndNodeId and intervals+1 samples. Parameter is a
float in [0,1] with both endpoints; positions are actual native interpolation.
Spacing is uniform in parameter, NOT uniform in metres. Shared endpoints
are repeated. Old node-only captures have empty SplineSegments.
Open and closed roads were verified for configured Straight, Cardinal and
Bezier modes in R4. The native sampler follows its own interpolation semantics
(in the tested cores, the Straight setting also follows the non-Bezier path).
Additional degenerate/mixed cases remain pending. Do not infer that sampling provides final road surface,
cross-section, camber, width, or arc length.

## Native road control points (R4)

Request RoadControlPoints explicitly after checking capability bit 32.
RoadSnapshot.LineMode is a typed RoadLineMode (Unspecified, Straight, Bezier,
Cardinal). Unspecified indicates the domain was not requested. For Bezier roads,
NodeSnapshot.BezierControls contains EntryOffset and ExitOffset as local XYZ
metre offsets relative to the node position. For other modes or unrequested
controls the field is null. The capture is detached, read-only, and budgeted
(one extra record per control pair); missing/nonfinite Bezier data or unknown
line modes fail the capture without a partial snapshot. Can be combined with
RoadSplines to compare the native samples. See the source-only
[ControlPointReader helper](examples/ControlPointReader/).

## Configured road profiles (R5)

Request RoadProfiles explicitly after checking capability bit 64. Each road
returns Profiles in native surface collection order. Each RoadProfileSnapshot
has a capture-local ID, native surface collection index, native node index and
native percentage field. These are raw native placement values, not computed
arc length or a validated world-space position. SetsShape and SetsMaterial
identify whether the corresponding definition is active. Inactive definitions
return empty arrays; no inheritance or interpolation is resolved.

Active shape points preserve the native four-component position (X/Y/Z/W),
selection, grounding, grounded percentage and randomness. These are raw
profile parameters: do not interpret them as world XYZ metres or infer units,
normalization, width, or the meaning of W. Active material spans preserve
native start/end indices, primary and secondary material path identifiers and
blend mode. These are configured span endpoints, not validated indices into
an inherited or rendered shape or a triangle/material map. The snapshot is
detached. Missing active collections and nonfinite numeric data fail atomically.
See [ProfileReader](examples/ProfileReader/) for an independent source helper.

## Configured width and camber (R6)

Request RoadWidthCamber explicitly after checking capability bit 128.
RoadSnapshot.Widths and Cambers are detached arrays in native collection
order, empty when not requested. Each definition includes a capture-local
ID, native collection/node index, raw native percentage and selection state.
WidthMultiplier is the native dimensionless multiplier (default 1), not
the road width in metres. AngleDegrees and AngleRadians are the stored
native camber angles; native conversion between these units was verified
on both cores. No slope-percent or sign-to-road-side inference is made.
No interpolation, inherited profile resolution, or physical width is
computed. Each modifier counts against MaxRecords. Missing collections
or nonfinite values fail atomically. See
[WidthCamberReader](examples/WidthCamberReader/) for a source-only helper.

## Object and SObject instances (R7)

Request Objects (256) and/or SObjects (512) independently after checking
capabilities. Unrequested arrays are empty; neither domain implies roads.
Objects are enumerated from native object asset instance lists, deduplicated
by native reference identity. NativeAssetIndex and NativeInstanceIndex
identify the first occurrence in that enumeration, not persistent IDs.
AssetPath is the native definition identifier; NativeGroupId is a raw
group field, not a resolved group reference. Selection reflects membership
in the native selection-to-edit list. Positions are stored local XYZ;
PositionPlanted may be stale, especially when RequiresCalculation is true.
NativeRotation preserves native components without inferring angle units or
rotation order. Scale preserves native components. Render and Visible are
separate native flags, not a promise of final rendered visibility.
No hierarchy traversal, group membership resolution, asset geometry,
expanded SObject pieces or recalculation is performed.

SObjects contain the instance name, asset path, closure, selection and
recalculation flags and ordered native path nodes. Their NodeSnapshot
BezierControls field is null; no path interpolation or sectional-scale
resolution is performed. Each object instance, SObject and path node counts
against MaxRecords. The native object selection list is independently
bounded by MaxRecords. Missing definitions/collections or nonfinite
coordinates cause an atomic capture failure. See
[ObjectReader](examples/ObjectReader/) for a source-only example.

## Walls and XPack catalog (R8)

Request Walls (1024) and XPackCatalog (2048) independently. Unrequested
arrays are empty; neither domain implies roads. Walls contain ordered
stored path nodes, flags, native collection index, cached length and LOD
fields. CachedLength is not independently measured and may be stale when
RequiresCalculation is true. Profile records use the same raw definition
semantics as road profiles; no interpolation, world-space surface, final
visibility, or collision mesh is calculated. BezierControls on wall path
nodes is null. Each wall, path node, active profile point and material span,
and profile modifier counts against the record budget.

XPackCatalog enumerates the native project XPack list, not all packages
on disk. It provides name, author, date and description strings, flags,
and counts of native object, SObject, material, texture and cross-section
collections. Counts describe loaded collections, not validated files or
unique assets. Each package counts as one record. No package path, file content, archive reading or loading is performed. Asset item enumeration is separately opt-in (R9).
Missing collections and invalid numeric values fail capture atomically.
See [WallCatalogReader](examples/WallCatalogReader/) for a source-only helper.

## Individual XPack asset entries (R9)

Request XPackAssets (4096); XPackCatalog is automatically included.
Each XPackSnapshot.Assets array contains loaded native collection entries
in category order (objects, SObjects, materials, textures, cross-sections)
and native order within each category. Kind is a typed enum, NativeIndex
is the index within that category, and Id is capture-local and unique per
package/category/occurrence. Duplicate paths and references are preserved.
AssetPath is the stored native identifier (possibly null), not a verified
filesystem path. Description is available for objects and SObjects, Tags
and nullable IsComplexObject for objects, and nullable ForRoad for
cross-sections. Inapplicable fields are null. No lazy native name access,
file reads, archive loading, asset geometry or dependency resolution.
Counts-only captures still return empty Assets arrays. Each asset entry
counts toward MaxRecords; null entries and oversized strings fail
atomically. See [AssetReader](examples/AssetReader/).

## Point cloud metadata and bounded pages (R10)

Request PointClouds (8192) for loaded cloud metadata, native set IDs,
source filenames, flags, category root availability and cached global
counts. Counts are stored values, not independently recomputed. No point
traversal is performed. Absent native data returns empty Clouds and null
CloudState. Unrequested fields are empty/null.

PointCloudPoints (16384) implies PointClouds and requests one category
of one native cloud. Choose CloudIndex, CloudCategory (Road=1, Ground=2,
Tree=4, Wall=8, Building=16, Other=32), nonnegative CloudOffset,
CloudMaxPoints (1..100000, default 10000) and CloudMaxNodes (1..100000,
default 100000). Output is detached native XYZ components (no extra
CRS conversion), signal, ARGB color and raw native visual status.
Traversal is CPU-only in stored octree order, parent list then children.
Offsets index that order, not stable IDs or a spatial query. NextOffset
and HasMore describe the current capture only; do not continue across
cloud mutation. A valid end offset returns an empty page; beyond-end
offset, missing root, invalid topology or nonfinite data fail atomically.
Record budget counts each cloud and returned point plus project. Node
budget independently bounds traversal; offsets skip native list lengths
without copying skipped points. Reaching the traversal limit fails
atomically rather than returning an ambiguous partial page. Deep offsets
may therefore require a different query in future SDK revisions.
Point data capability depends on audited native storage layout; check
GetCapabilities at runtime. No import, export, editing, GPU, full-cloud
copy, spatial index construction or visibility filtering. See
[CloudReader](examples/CloudReader/).

## Cameras and race data (R11)

Cameras (32768) returns detached stored camera configuration, native
type/group integers, direction, activation and tracking settings, FOV,
clip planes, LOD, movement path and selection. The native Position getter
returns the first path node for a moving camera, not a time-evaluated
position. An empty moving path is invalid. FOV, roll, rates and all
other native scalar values are preserved as stored; no unit conversion
or camera projection is inferred.

Drivelines (65536) returns stored centerline, fastline and pitlane paths,
configured grid/team settings, cached total cars, and existing grid,
garage, pitstop, teleport and auxiliary placement arrays. Missing paths
are null; missing placement arrays are empty. No road or path interpolation,
yaw conversion, length calculation or placement generation is performed.

StoredWaypoints (131072) implies Drivelines. It copies existing native
waypoint position, normal, perpendicular/direction vectors, branch ID,
bitfields, path, galpha and distance fields. WaypointStoragePresent
indicates a non-null native list, not freshness or export validity.
No AIW generation or export is triggered. Timing gates, corridor widths and waypoint links are separately opt-in
(R12). Transforms, pacenotes and complete AIW semantics remain unavailable. Each camera, path, path node, driveline, placement and returned
waypoint counts against MaxRecords. Missing optional collections return
empty/null; invalid entries or nonfinite values fail atomically. See
[RaceDataReader](examples/RaceDataReader/).

## Race definitions and waypoint details (R12)

RaceDefinitions (262144) implies Drivelines and returns Definitions with
configured timing gate slots (start, two checkpoints, finish, end, pit in
and pit out) followed by the native timing gate list in order. Missing named
slots are omitted; named and list occurrences are kept separately, even
when they reference the same native gate. NativeListIndex is -1 for named
slots. Additional identifies list occurrences, not a distinct physical gate.
Placement style, percentage, distance, cached distance and four extents are
raw stored fields, not calculated gate geometry.

Centerline and pitlane corridor arrays preserve native collection order and
loop flags, signed road/boundary offsets and native collision overrides.
No correspondence to path nodes is inferred. Placement settings include
attachment flags, second-row offsets, garage/pitstop offsets and raw native
node/percentage anchors, including pitlane fastline attachment. Missing
anchors are null; absent corridor lists are empty. No physical interpolation.

WaypointDetails (524288) implies StoredWaypoints and Drivelines. The details
array corresponds to the same native waypoint list indices as Waypoints.
PreviousId, NextId, BranchWaypointId, PathOfBranchWaypoint and Sector are
raw native values, not validated array indices or graph edges. The optional
Corridor is copied from the waypoint's existing width record. A null corridor
is preserved. No transforms, graph repair, freshness or AIW export validity
guarantee. Definitions are null and details empty unless requested. Each
additional definition aggregate, gate, corridor, placement anchor and
waypoint detail counts toward MaxRecords (including waypoint corridor).
Invalid entries and nonfinite fields fail atomically. See
[RaceDetailsReader](examples/RaceDetailsReader/).

## Object assemblies and sectional scaling (R13)

ObjectGroups (1048576) enumerates native groups, including the native default
group, name, flags and ordered membership occurrences. Members are detached
ordinary object records, including group-only objects and duplicate occurrences.
Their NativeAssetIndex is -1; NativeInstanceIndex is the group member index.
OrdinaryObjectIds aligns with Members and links by native reference identity
to Objects in the same capture when separately requested; otherwise null.
No inference from raw group IDs, no recursive traversal.

ObjectTemplates (2097152) reads nonempty child-template lists in native asset
catalog order, raw stored child paths, descriptions, translation, rotation,
scale and chance-born values. It does not resolve child assets or generate hierarchy instances. For stored child-instance matrices, request ObjectHierarchyCache separately.

SObjectDefinitions (4194304) implies SObjects. Each instance's Definition
contains optional start/middle/end patterns, ordered configured pieces and
native flags, position, rotation, scale, spacing, stored length fields and
PreserveObjectOrigin. These are definition pieces, not generated instances.
SectionalScale is null if not configured; otherwise native anchor Y/Z,
automatic density, identity flag and stored station/length/width/height/density
keys in native profile order. Values are preserved in native units with no
interpolation or geometry rebuild. Evaluated scale,
generated pieces and live hierarchy matrices are not exposed.
Each group, membership occurrence, template list and child, SObject definition,
pattern, piece, sectional profile and key counts against MaxRecords.
Missing optional definitions are null/empty; invalid entries and nonfinite
values fail atomically. See [AssemblyReader](examples/AssemblyReader/).

## Stored sectional texture charts (R14)

Request SectionalTextureCharts (8388608) after capability discovery. This
implies SObjectDefinitions and SObjects. For configured sectional settings,
SectionalScale.TextureCharts contains detached records in ordinal native-key
order. NativeKey is opaque; UX, UY, UZ, VX, VY, VZ are the six stored native
UV-gradient coefficients. Each entry counts against MaxRecords. Nonfinite
values fail atomically. Without opt-in the array is null; with opt-in an
empty dictionary returns an empty array. Absent sectional settings remain
null. No chart inference, UV evaluation, geometry rebuild or live mesh
capture is performed. See [TextureChartReader](examples/TextureChartReader/).

## Cached object transforms and SObject summaries (R15)

Request ObjectHierarchyCache (16777216) to include Objects and their
HierarchyCache. Root transformation, rotation and translation-rotation
arrays contain 16 native M11 through M44 coefficients in row order. Children
are stored hierarchy occurrences with capture-local IDs, raw asset IDs,
optional asset paths and optional cached matrices. Nested lists are detached;
duplicate references retain distinct occurrence IDs. Cycles and depths over
64 are rejected. Missing child matrices are null; missing child lists are empty.
No matrix composition or recalculation is performed.

SObjectMeshCache (33554432) implies SObjects. MeshCache exposes the stored
32-bit flag, summary-list availability and ordered cached vertex/face counts,
optional primary/secondary material paths and native blend type. A missing
list differs from an empty present list. These are cached summaries, not
live rendered buffers. The API does not call native preview-generating getters.
Both capabilities are opt-in, absent fields are null, and records count
against MaxRecords. Nonfinite matrices and invalid counts fail atomically.
RequiresCalculation is a native flag, not a freshness guarantee; caches may
be stale. Actual composed world transforms, rendered vertices and indices
remain unavailable. See [CacheReader](examples/CacheReader/).

## Stored race transforms and pacenotes (R16)

RaceTransforms (67108864) implies Drivelines, RaceDefinitions,
StoredWaypoints and WaypointDetails. CachedTransform on placements,
corridors, gates and stored waypoints contains 16 native M11 through M44
coefficients in row order. Without opt-in these arrays are null. No
matrix composition, attachment resolution or recalculation is performed.

Pacenotes (134217728) independently implies Drivelines. The ordered
Pacenotes array contains capture-local occurrence IDs, native note index,
raw node index, percentage and variation, obsolete-segment presence,
cached position and transform, and optional Call metadata (Name,
NativeType, Filename, RbrType). Duplicate note references retain separate
occurrences. If RaceDefinitions is also requested, gates include optional
Call metadata. Without opt-in the notes array is null; absent native storage
returns an empty array with PacenoteStoragePresent false. Each occurrence
and optional call counts against MaxRecords. Nonfinite data fails atomically.
No textures or audio are loaded. Cached values are not a guarantee of valid
or current race geometry or simulator export. See [RaceCacheReader](examples/RaceCacheReader/).

## Bounded spatial queries (R17)

The same btb.scene major-1 service implements the optional ISpatialSceneV1
interface. ISceneV1 is unchanged; this is not a Capture capability flag.
Discover by interface cast, and isolate references to new types in a
non-inlined method with older-runtime fallback (see SpatialReader).
Query(SpatialQueryOptions) runs on the BTB UI thread, captures only the
required logical domain and performs a bounded CPU linear scan.

- NearestRoadNode: exact nearest stored road control node in XYZ distance.
- NearestSampledCenterline: nearest point on straight chords joining the
  native spline samples. ApproximateSplineParameter is linearly interpolated
  within the selected sample interval, not station distance or exact spline
  minimization. It follows native samples as stored by the existing sampler;
  a straight-mode fixture produced curved samples, so do not assume a
  configured straight line is returned.
- FreeTerrainDownwardRay: vertical ray from Origin toward decreasing Y.
  Returns nearest intersection at or below Origin.Y using XZ barycentric
  interpolation on free logical triangles. Road-linked faces are excluded.
  Projected near-degenerate triangles with abs(det) <= 1e-12 times the
  larger squared projected edge length (from the first vertex) are excluded.
  Containment uses double precision without extrapolation.

Origin and geometry coordinates must be finite local XYZ metres within
+/-1e12; MaxDistance is inclusive, 0..1e12 metres. MaxRecords 1..1000000
bounds the capture, SplineIntervalsPerSegment 1..1024 bounds sampling.
All visibility, selection, driveability and collision flags are ignored.
Exact distance ties retain the first native capture occurrence.
Ok/Found=false/Hit=null means no matching geometry within range, not
failure. Non-Ok returns no partial result. CandidatesTested counts nodes,
sample chords or nonexcluded triangles; exclusion counts distinguish road
links and projected degeneracy. NativeParentIndex and NativePrimitiveIndex
are ordered road/node, road/segment or terrain-area/face indices.
IDs are capture-local only; EntityId is null for a sampled chord hit.
SampleIntervalIndex is -1 for other queries; ApproximateSplineParameter
is meaningful only for sampled centerlines.

This is not a rendered road/terrain intersection or collision query.
No spatial index, cancellation, latency or current rendered geometry
guarantee. See [SpatialReader](examples/SpatialReader/).

## Read-only road rename preflight (R18)

The optional IEditPreflightSceneV1 interface on btb.scene major 1
provides ObserveRoadRenameTarget(nativeRoadIndex) and
CheckRoadRename(RoadRenamePlan). Discover by interface cast; see
[EditPreflightReader](examples/EditPreflightReader/) for older-runtime
fallback. Both calls require the BTB UI thread. ISceneV1 is unchanged.

An observation returns an opaque token and the raw current name. Each
UI-thread observation attempt supersedes the previous observation across
all clients of this shared service. The runtime holds weak references
to the observed project and road. CheckRoadRename compares token,
project identity, road identity, collection index and exact original
name against current native state. Conflicts invalidate the matching
observation. An unknown or superseded token cannot authorize anything.
A valid check reports CurrentName, ProposedName and WouldChange.
Names must be nonblank, 1..256 UTF-16 code units, without control
characters, malformed surrogate pairs or U+FFFE/U+FFFF. No uniqueness
or simulator export naming policy is inferred.

This is a point-in-time preflight, not a project revision, persistent
identity, reservation, transaction or permission to write. Changes that
occur and revert between checks (ABA), and unrelated scene changes,
are not detected. There is no commit method. Native undo integration
requires further failure-recovery validation: the audited native undo
path truncates redo history before saving and ignores the save result.
No project mutation, dirty flag change or undo operation is performed.

## Transaction development status (R19–R20 research)

Internal experiments have verified staged history publication and rejection
of failed serialization in isolated native-list fixtures. Unmodified full venue restoration remains unverified. R20 instrumented
headless fixtures passed native persistence parity for road and SObject
snapshots, with calculation/rendering routines suppressed. The test
candidate loader preserves the original venue reference and history cursor
in tested cases; full global-state and editor lifecycle recovery are not
established. This is not an implemented
public write capability, and does not change the R18 preflight contract.
Plugins must not assume that a valid preflight permits mutation or that
history recovery guarantees rollback of the live scene.

## Consolidated native read definitions (R21)

The existing Capture API now supports four additional opt-in domains.
No separate geometry engine, sampler, index or optimization API is added.

| Flag | Value | Native data |
| --- | --- | --- |
| AssetDefinitions | 268435456 | Loaded XPack material, texture, original object geometry, SObject definition and cross-section data; project texture catalog |
| TerrainFaceSettings | 536870912 | Stored face UV, normal, attachment and cached count settings |
| ProjectSettings | 1073741824 | Native export settings subset |
| StoredRoadDetails | signed -2147483648 (0x80000000) | Native road flags, geographic fields and stored material-surface rows |

AssetDefinitions implies XPackAssets and XPackCatalog. Asset fields are
populated only for their corresponding kind. Material records include
native shader/transparency/animation values, stored color and lighting
properties, visibility, animation details, and diffuse, bump, specular,
multi and add texture-map records with scale, offset, raw angle, flips,
mapping delta, mip bias and background references. No texture loading.
Texture dimensions and mip counts are native cached metadata and can
be zero when not initialized. The project texture catalog is null if
the native collection is absent. Object polygon lists expose the stored
vertex positions, normals, tangents, binormals, UV0/1 and alpha; NativePolyIds
are raw native values, NOT validated triangle indices. Bounds are stored.
SObject asset definitions reuse the native start/middle/end patterns and
include ContinuousUVMapping and PreserveLongitudinalDimensions; no
generation or evaluation. Cross-section records reuse native shape points
and material spans.

TerrainFaceSettings implies LogicalTerrain. StoredPrimaryUv is a detached
14-float native override, or null if absent. Layout: mode, metres, fit,
scale X/Y, offset X/Y, quarter turns, flip X/Y, fit origin X/Z and fit
extents X/Z. Values are copied, not evaluated; native normal mode/angle,
attachment fields and cached counts are also exposed. ProjectSettings
copies native rFactor/Racer/RBR export fields; no export operation.
StoredRoadDetails implies RoadNodes. MaterialSurfaces and Rows are null
if absent, otherwise ordered detached native data, including stored left
and right edge positions, native combined node/percentage and pitch/roll/yaw.
These rows can be stale and are not a full cross-section or rendered mesh.
Native geographic fields do not establish the venue CRS or transform.

Nested variable-length records are bounded by MaxRecords; fixed-size
record data are copied. Existing default capture and all R18 interfaces
are unchanged. Do not treat the sign bit as an invalid capability mask;
use enum bitwise tests. See [NativeReadReader](examples/NativeReadReader/)
and [read coverage](READ-COVERAGE.md).

## Unavailable capabilities

Actual rendered mesh buffers and their evaluated normals/UVs, effective material/shader mapping,
point-cloud editing/spatial queries, resolved object hierarchies and generated SObject pieces, resolved wall meshes, validated asset topology and complete dependencies, resolved race geometry, validated waypoint connectivity, export
services, events, transactions, editing and undo/redo are not exposed by R21.
See the separate [proposal](SCENE-API-PROPOSAL.md). Never compile against
proposed signatures. No use of private native reflection by third-party
plugins as a supported integration. The published SceneInspector demonstrates
the implemented snapshot API; SplineReader is a reusable source-only helper,
not a separately installable plugin. ControlPointReader, ProfileReader, WidthCamberReader, ObjectReader, WallCatalogReader, AssetReader, CloudReader, RaceDataReader, RaceDetailsReader, AssemblyReader, TextureChartReader, CacheReader, RaceCacheReader, SpatialReader, EditPreflightReader and NativeReadReader are likewise helpers.
