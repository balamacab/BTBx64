# Proposed scene service — design specification, NOT IMPLEMENTED

Status: future design draft. The implemented R21 subset is documented in
[SCENE-API.md](SCENE-API.md). Service discovery and the ISceneV1 name exist,
but the proposed methods below are not implemented. Do not compile a plugin against these proposed signatures
or distribute a substitute scene assembly. A future compatible host must first
implement, validate and publish an additional versioned reference contract.

## Service discovery and ownership

Proposed additive context method: bool TryGetService(string serviceId, int
majorVersion, out object service). Proposed service ID "btb.scene", major 1.
Return false for unavailable services. The returned object would implement a
published ISceneV1 contract in a separate API assembly. No hardcoded host
binary hashes, reflection or native memory addresses. Existing IPluginV1
would remain unchanged. Capability query must distinguish read, preview,
edit, import and export support for each domain. Do not assume write access
merely because a snapshot can be read.

All IDs are opaque strings scoped to a project identity and revision; IDs
must not expose pointers or depend on a list index. Handles may expire after
project close/reload or deletion. Stable cross-save identity must be explicitly
guaranteed by implementation before use. DTOs are detached copies, not live
editor objects. Public methods called on UI thread unless documented otherwise;
immutable snapshots and pure calculations usable on workers. All mutations
performed via native transaction gateway.

## Proposed contracts (illustrative C# signatures)

```csharp
// DESIGN ONLY. Names and ABI require implementation review.
public interface ISceneV1 {
    SceneCapabilities GetCapabilities();
    ProjectSnapshot GetProject();
    SelectionSnapshot GetSelection();
    EntityPage ReadEntities(EntityQuery query, string continuation, int limit);
    MeshSnapshot ReadMesh(string meshId, long expectedRevision, MeshQuery query);
    RoadSnapshot ReadRoad(string roadId, long expectedRevision);
    RoadSample[] SampleRoad(string roadId, long expectedRevision,
                           RoadSampleRequest[] requests);
    CloudChunk ReadCloud(string cloudId, long expectedRevision,
                        long offset, int maxPoints);
    RasterDescriptor ReadRaster(string rasterId, long expectedRevision);
    MaterialSnapshot ReadMaterial(string materialId, long expectedRevision);
    InstancePage ReadInstances(InstanceQuery query, string continuation, int limit);
    PlanReport ValidatePlan(EditPlan plan);
    CommitResult CommitPlan(EditPlan plan);
}
```

### Record definitions and constraints

| Proposed DTO | Required content |
| --- | --- |
| ProjectSnapshot | projectId, revision int64, frame descriptor, units, capabilities; no project => explicit status |
| FrameDescriptor | frameId, local axes/handedness, origin, transform description, horizontal CRS, vertical datum; unknown explicitly |
| EntityQuery / EntityPage | entity kind, optional bounds/selection, stable IDs/revisions, continuation token and snapshot revision |
| SelectionSnapshot | project revision, selected road/node/mesh/face/instance IDs by kind; explicit empty |
| MeshSnapshot | meshId, entity revision, frameId, vertex IDs, positions in metres, indexed triangles, logical anchor IDs, attribute channels, per-face IDs and material slots, bounds, boundary ownership |
| MeshQuery | region/bounds, requested channels, bounded vertex/face budget; remapping of local indices to stable IDs |
| RoadSnapshot | roadId, revision, frameId, open/closed, length metres, ordered control-node IDs, position, supported tangent/profile attributes, native surface semantics |
| RoadSampleRequest / RoadSample | station metres, signed lateral offset metres, valid flag, actual XYZ, tangent/normal, width/profile and frameId |
| CloudChunk | cloudId, revision, frameId, offset, total, XYZ, optional RGB/intensity/classification/source, validity, CRS/datum |
| RasterDescriptor | rasterId, revision, width/height, channels, pixel format, affine six coefficients, CRS, pixel convention, alpha/nodata, provider/attribution, tile/asset references |
| MaterialSnapshot | materialId, revision, slot/texture references, UV channel, scale/offset/rotation with units, blend/surface flags, supported fields |
| InstancePage | asset/instance/group IDs, frame, transforms, visibility/collision/export role, anchoring, SObject path/piece identity and origin rules |
| EditPlan | project ID, expected project revision, frameId, label for undo, typed operations with entity ID/revision, bounds and resource budget |
| PlanReport | valid flag, operation count, affected entities/dependencies, errors/warnings, resource estimate; no mutations |
| CommitResult | success/status, resulting revision, new IDs, affected entities, undo token if supported, errors; no partial commit reported as success |

Use detached arrays with explicit channel lengths and index semantics.
Triangle indices zero-based into returned vertex array; per-corner channels
length 3*faceCount, per-face channels faceCount. Vertex/face IDs remain
independent of local index. Declare winding, normals, tangent conventions
and UV origin, including any transforms at boundary. Bounds and finite
numeric validation mandatory. Position doubles on contract boundary; native
conversion must check tolerance and range. Large meshes/clouds must page or
chunk; return resource-limit status rather than silently truncate.

### Proposed edit operation vocabulary

Typed discriminated operation records, not unvalidated arbitrary JSON or method
names. Initial scope to be negotiated and capability-gated:

- MoveRoadNodes: road ID/revision, node IDs, replacement positions; maintain
  spline/profile data unless explicitly changed.
- SetRoadProfile: station/segment ranges, supported cross-section fields,
  explicit camber slope or angle convention and transitions; preserve others.
- MoveTerrainVertices: mesh ID/revision, stable vertex/anchor IDs, positions.
  Shared anchors resolved by host; reject conflicting values.
- ReplaceMeshRegion: affected face IDs, boundary IDs/positions, new indexed
  geometry and attribute/material mapping; validate constrained boundary.
- ImportPointCloud: staged file/chunks, schema, frame, CRS, vertical datum,
  provenance, memory budget, ownership; native creation and undo.
- ImportRaster: staged image/tile set, geotransform and rights metadata;
  native texture allocation, no hidden downloads.
- AssignMaterial / SetMaterialSlot: selected face IDs, explicit primary or
  secondary scope, new asset reference or UV transform; preserve blend and
  unselected faces, clone shared materials when needed.
- Create/Update/DeleteInstances: stable asset and instance IDs, transforms,
  anchoring and flags; native group and spatial-index maintenance.
- UpdateSObject: path identity, template and supported per-piece settings;
  maintain native repetition and origin semantics.
- SetVisibility: explicit draw-only vs persistent visibility/collision/export
  intent, never silently substitute one for another.

### Commit protocol

1. GetProject/GetCapabilities, reject unsupported capability or no project.
2. Read relevant revisioned data and selection; compute plan on detached copies.
3. ValidatePlan returns affected IDs, budget and errors without scene changes.
4. Show preview/confirmation, allow cancellation; do not hold editor lock
   during computation.
5. CommitPlan rechecks project/frame/revisions and all invariants. If stale,
   invalid, missing asset or insufficient resources, reject without mutation.
6. Apply all native changes atomically with native undo; on exception restore
   previous state. If implementation cannot guarantee this for an operation,
   do not advertise that write capability.
7. Rebuild/invalidate affected road geometry, anchors, terrain normals/UVs,
   spatial indices, object instances, collision, renderer and exporter once
   per committed batch. Report success only after dependent state consistent.
8. Test undo/redo, save/reopen and export. CommitResult describes actual result;
   no silent degraded geometry or partial writes.

### Example workflows (pseudocode, not runnable v1)

Road camber: capture selected road -> sample native surface and curvature ->
compute profile changes respecting limits -> preview -> SetRoadProfile plan ->
native transaction -> compare old/new cross sections and seams.

Terrain resampling: read bounded mesh and anchor IDs -> calculate constrained
replacement off-thread -> preserve shared boundary -> ValidatePlan ->
ReplaceMeshRegion -> native transaction -> verify topology/undo/export.

Aerial raster: acquire authorized imagery -> georeference and tile -> verify
control points and resolution -> ImportRaster + scoped AssignMaterial ->
native transaction. Existing secondary textures/blend unchanged.

Vegetation: read selected region, land/water classification and actual ground
samples -> generate deterministic instance transforms -> batch CreateInstances
-> validate clearance and asset references -> native transaction. Do not
guess editor elevation or native asset identifier.

## Required implementation gates

Before publishing a callable scene reference: decide exact ABI and DTO layout,
implement service discovery and native adapters, verify units/frames on real
projects, implement revision/conflict detection and native undo, test all
shared consumers and exact Windows execution. Start with read-only snapshots,
then one reversible write operation, then additional domains. Publish a
versioned capability matrix and independently buildable tests. Use the implemented subset in SCENE-API.md, not this proposal, as the compiler contract.
