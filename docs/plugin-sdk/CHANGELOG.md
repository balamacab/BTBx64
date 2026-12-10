# SDK development changelog

## 2026-12-10 — Scene API R21 consolidated native reading

- Native material/texture definitions, original asset vertex attributes, cross-sections, SObject definitions, face UV/normal settings, project export fields and stored road rows.
- 658 prior declarations retained, 190 additive, 848 exact ABI. 38 new native assertions and 730 previous regression assertions; 252 installer checks.
- Stable shared-core facade: no new optimization API or alternate geometry engine. Full native read coverage is not complete; see READ-COVERAGE.md. R19/R20 transaction research remains separate.

## 2026-12-10 — R20 restore research checkpoint (no new runtime)

- Instrumented headless native persistence tests passed for road and SObject snapshots on both supported cores: 68 assertions across four suites, including eight native reader calls.
- Candidate loading restores the original venue reference and leaves the history cursor unchanged on tested success and injected failure paths.
- Test-only calculation/rendering suppression means full editor restore is still unverified. R18 remains the public contract (658 declarations); no new write capability.

## 2026-12-10 — R19 transaction research checkpoint (no new runtime)

- Internal staged undo-history prototype tested with native lists on both supported cores: 30 isolated history assertions and 16 native serialization assertions passed.
- Failed snapshot publication preserved earlier history; injected midpublication failure restored the list and cursor.
- Four full native restore attempts failed in the headless fixtures (road modifier calculation and Direct3D timing-gate buffer allocation).
- All 730 R18 native regression assertions passed again. Public contract remains R18 (658 declarations). No new installable runtime or write interface.

## Scene API R18 — read-only edit preflight

- Optional IEditPreflightSceneV1: road rename observation, name validation and stale target conflict detection.
- Preserve 629 prior declarations; 29 additive, 658 exact reference/runtime declarations.
- Native fixtures: 42 new assertions, 688 prior regressions, 238 installer checks.
- Native undo failure recovery remains a write gate; no commit or mutation is exposed.

## Scene API R17 — bounded spatial queries

- Optional ISpatialSceneV1: nearest road node, sampled spline chord and downward free logical terrain ray.
- Preserve 594 prior declarations; 35 additive, 629 exact reference/runtime declarations.
- Native fixtures: 42 new assertions, 646 prior regressions, 224 installer checks.
- No live rendered mesh, spatial index or Windows acceptance guarantee.

## 2026-12-09 — Scene API R16 stored race transforms and pacenotes

- Add opt-in race matrices and pacenote occurrences with call metadata.
- Preserve 568 prior declarations; 26 additive, 594 exact reference/runtime declarations.
- Native fixtures: 38 new assertions, 608 prior regressions, 210 installer checks.
- Cached geometry, simulator export validity and Windows acceptance remain unverified.

## 2026-12-09 — Scene API R15 stored object caches

- Add opt-in hierarchy matrices and cached SObject mesh summaries, without regeneration.
- Preserve 538 prior declarations; 30 additive, 568 exact reference/runtime declarations.
- Native fixtures: 38 new assertions, 570 prior regressions, 196 installer checks.
- Cache freshness, live GPU buffers and Windows acceptance remain unverified.

## 2026-12-09 — Scene API R14 stored sectional texture charts

- Add opt-in stored chart keys and six UV-gradient coefficients; no geometry rebuild.
- Preserve all 528 prior declarations; 10 additive, 538 exact reference/runtime declarations.
- Native fixture checks: 24 new, 546 prior regression assertions, 182 installer checks.
- Runtime candidate only; Windows acceptance pending.

## 2026-12-09 — Scene API R13 object assembly definitions

- ObjectGroups (1048576), ObjectTemplates (2097152), SObjectDefinitions (4194304): native memberships, stored child templates, configured SObject patterns/pieces and sectional scale profile keys.
- 34 new native assertions, 512 previous binary regressions, 283 fresh public example checks and 168 private overlay fixture checks passed.
- 463 prior declarations retained; 65 additive; exact 528 reference/runtime declarations. Three plugins and eleven helpers rebuilt from source.
- No live hierarchy expansion, generated piece geometry, evaluated scale, UV chart overrides or public runtime release. Windows acceptance pending.

## 2026-12-09 — Scene API R12 race definitions and waypoint details

- RaceDefinitions (262144), WaypointDetails (524288): timing gate slots/list occurrences, signed corridor and collision offsets, attachment settings and native placement anchors, raw waypoint link IDs and sectors.
- 40 new native assertions, 472 previous binary regressions, 266 fresh public example checks and 154 private overlay fixture checks passed.
- 389 prior declarations retained; 74 additive; exact 463 reference/runtime declarations. Three plugins and ten helpers rebuilt from source.
- No graph validation, transforms, pacenote decoding, AIW regeneration or public runtime release. Windows acceptance pending.

## 2026-12-09 — Scene API R11 stored race data

- Cameras (32768), Drivelines (65536), StoredWaypoints (131072): camera configuration/path nodes, centerline/fastline/pitlane paths, selected settings, stored placements and waypoint subset.
- 42 new native assertions, 430 previous binary regressions, 246 fresh public example checks and 140 private overlay fixture checks passed.
- 316 prior declarations retained; 73 additive; exact 389 reference/runtime declarations. Three plugins and nine helpers rebuilt from source.
- No AIW generation, complete connectivity, timing gates, corridor widths or public runtime release. Windows acceptance pending.

## 2026-12-09 — Scene API R10 point cloud metadata and pages

- PointClouds (8192): loaded cloud metadata, category availability and cached native counts, no traversal.
- PointCloudPoints (16384): bounded CPU pages, stored XYZ, color, signal, raw status; independent point/record/node limits.
- 50 new native assertions, 380 previous binary regressions, 225 fresh public example checks and 126 private overlay fixture checks passed.
- 267 prior declarations retained; 49 additive; exact 316 reference/runtime declarations. Three plugins and eight helpers rebuilt from source.
- Million-entry repeated-reference fixture is not a real LiDAR import benchmark. No stable cursor across mutation, spatial query or editing. No public runtime release. Windows acceptance pending.

## 2026-12-09 — Scene API R9 individual XPack assets

- XPackAssets (4096): typed loaded object, SObject, material, texture and cross-section entries, stored identifiers and selected metadata.
- 42 new native assertions, 338 previous binary regressions, 200 fresh public example checks and 112 private overlay fixture checks passed.
- 248 prior declarations retained; 19 additive; exact 267 reference/runtime declarations. Three plugins and seven helpers rebuilt from source.
- No archive I/O, asset geometry/dependencies or public runtime release. Windows acceptance pending.

## 2026-12-09 — Scene API R8 walls and XPack catalog

- Walls (1024): stored wall paths, flags, cached length/LOD, configured profiles and material spans.
- XPackCatalog (2048): loaded package metadata and asset collection counts.
- 38 new native assertions, 300 previous binary regressions, 179 fresh public example checks and 98 private overlay fixture checks passed.
- 211 prior declarations retained; 37 additive; exact 248 reference/runtime declarations. Three plugins and six helpers rebuilt from source.
- No resolved wall meshes, individual asset entries, archive I/O or public runtime release. Windows acceptance pending.

## 2026-12-09 — Scene API R7 object and SObject snapshots

- Opt-in Objects (256) and SObjects (512), stored ordinary object instance
  transforms/flags, asset path, selection and SObject path nodes.
- 38 new R19/R23 assertions, 262 previous scene binary regressions, 160 fresh
  public example checks and 84 private overlay fixture checks passed.
- All 178 prior declarations retained, 33 additive; exact 211 reference/runtime
  declarations. Three plugins and five helpers built from framework references.
- No resolved object hierarchies, expanded pieces or road cross-section sampling.
  Windows acceptance and live rendered mesh acquisition remain pending.

## 2026-12-09 — Scene API R6 width and camber definitions

- RoadWidthCamber flag 128: configured native width multipliers, camber
  angles in degrees and radians, placement and selection. Detached read only.
- 40 new R19/R23 assertions and 222 previous binary regressions passed.
  All 158 prior declarations retained, 20 additive, 178 exact ABI parity.
- Three public plugins and four helpers rebuilt, 141 fresh example checks,
  70 private installer fixture checks. No public runtime release.
- No interpolated width/camber or resolved world-space sections; Windows
  acceptance and live rendered mesh acquisition pending.

## 2026-12-09 — Scene API R5 configured road profiles

- Additive RoadProfiles capability 64: ordered native surface modifiers,
  raw shape points, grounding and randomness, and configured material spans.
- 38 new R19/R23 assertions and 184 prior R1/R2/R4 binary regressions passed.
  All 130 prior public declarations retained; 28 additive; exact parity
  between 158 public reference and runtime declarations.
- Raw definition access only: no resolved cross-section interpolation,
  width/camber sampling, rendered geometry or triangle material mapping.
- Three public plugins and three helpers rebuilt; fresh examples passed 121
  checks. Private cumulative overlay passed 56 fixture checks.
- No public runtime release; Windows acceptance pending.

## 2026-12-09 — Scene API R4 native road control points

- Additive RoadControlPoints flag 32, typed configured line mode, detached
  Bezier entry/exit offsets. No change to default capture or host identity.
- 94 new native fixture assertions across R19/R23, 90 original R1/R2 binary
  regression assertions, all 117 prior public declarations preserved; 13
  additive declarations and exact reference/runtime API parity.
- Explicit Straight, Cardinal and Bezier open/closed fixtures; corrected the
  earlier coverage label (R2 used configured Straight on the non-Bezier native
  interpolation path). Independent cubic midpoint and source-only helper.
- Rendered mesh decoder remains internal WIP: no live Direct3D acquisition,
  no verified material mapping. Windows acceptance and full scene API pending.
- All three public plugins and both helpers rebuilt; fresh public examples
  passed host/native fixture checks. 42 private installer fixture checks passed.
- No public runtime release.

## 2026-12-09 — R3 mesh decoder development checkpoint

- Internal detached CPU mesh decoding prototype: 84-byte vertex layout,
  position, normal, blend, four UV pairs, tangent and binormal; 16/32-bit
  triangle indices and raw subset attributes.
- 44 checks passed across R19/R23 native type layout and synthetic buffer
  fixtures, including budget and malformed input rejection. Compiled against
  .NET 2.0 references; tests executed on Mono v4.
- Live Direct3D acquisition, material mapping and Windows acceptance are not
  validated. No new scene capability, API declaration or runtime release.
  R2 remains the current verified source-only candidate contract.

## 2026-12-09 — Scene API R2 candidate

- Public compile-only scene contract and additive service discovery.
- Native read-only project, road nodes, logical terrain, material references,
  blending and background plane snapshots (R1).
- R2 opt-in native spline segments and sampled XYZ coordinates.
- All 105 prior public scene declarations retained; 12 additive declarations.
  Host DLL unchanged from R1. Existing default capture unchanged.
- 48 spline fixture checks (24 each R19/R23), 42 prior R1 fixture regressions
  using original binaries, 28 installer checks, ABI checks passed. Source-only
  helper compiled and invoked against actual native fixtures.
- Native render mesh layout investigated; actual GPU buffer capture is not
  implemented or validated. Windows full-editor acceptance pending.
- No runtime release or proprietary binaries published in this documentation
  increment.

## 2026-12-09 — Initial plugin SDK

- API v1 source-only contract, JSON manifest schema, examples and build tools.
- Native menu/toolbar API validated in R6 host fixture.
- Future scene API design published separately.
