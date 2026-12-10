# SDK verification — 2026-12-09

Two examples and compile-only assembly built from this source using a Mono C#
compiler and .NET Framework 2.0 reference assemblies, in a network-disabled
build container. No BTB assemblies or real plugin-host DLL were available as
compiler references. The real host was supplied only to the subsequent
runtime fixture.

## Results

- Both example manifests passed strict standalone validation.
- Eleven malformed-manifest cases rejected (schema, API version, reserved
  ID, activation type, empty name, malformed ID, four invalid paths and
  duplicate key).
- Both examples built as x64 CLR v2.0.50727-targeted libraries.
- Twelve ABI checks passed: compile-only assembly identity, metadata target,
  architecture and complete public R6 type/method/constant surface matched
  the actual host; plugin references point to that host identity and ordinary
  framework assemblies only.
- Ten actual host fixture checks passed under Mono/WinForms/Xvfb: identity,
  shared section heading, registration/order, toolbar, actual Hello dialog
  callbacks from menu and toolbar, valid KML coordinate count and rejection
  of out-of-range, nonfinite, external-entity and malformed XML inputs.
- Windows PowerShell build script parsed without syntax errors.

See [ABI results](abi-results.txt) and [runtime results](runtime-results.txt).
The runtime fixture used Mono's available CLR 4-compatible execution engine;
it was not a Windows CLR 2.0 test. Native editor startup, Windows compiler
execution, actual project integration, production installation and scene
mutations were not tested by this SDK check. The scene proposal is not an
implemented feature. The reference is not a substitute host.

AuditReference.cs is an optional metadata-only comparison tool for developers
who later have access to a real compatible host. It uses Mono.Cecil (obtain
separately) and accepts reference DLL, real host DLL, then one or more plugin
DLLs. It is not required for building the examples and does not execute the
host. Neither the proprietary editor nor the runtime host is included here.

## Scene API R2 candidate

48 native spline fixture checks, 42 original R1 binary regression checks,
28 installer fixture checks and additive ABI checks passed on the R19/R23
native cores. All 105 previous scene declarations retained. The original
R1 host was unchanged. A client compiled solely against the reference sources
read native spline data successfully. The R2 fixture used configured Straight on the non-Bezier path (corrected in R4).
At R2, explicit Cardinal and Bezier, live Direct3D and Windows acceptance were pending.
See [SCENE-API.md](../SCENE-API.md) and [CHANGELOG.md](../CHANGELOG.md).

## Scene API R4 candidate

94 new assertions (47 per R19/R23), 90 original binary regressions
(24 spline and 21 R1 checks per core). All 117 prior public declarations
retained; 13 additive declarations; 130 reference/runtime declarations match.
Explicit configured Straight, Cardinal and Bezier open/closed modes, actual
native offsets, independent cubic midpoint, old default capture, budget and
invalid data, source-only ControlPointReader. The earlier R2 fixture used
configured Straight on the native non-Bezier interpolation branch.
No live Direct3D or Windows full-editor acceptance.

All three public plugins and both helpers rebuilt from source using framework
references only. The freshly built Hello/KML plugins passed 10 host checks,
SceneInspector passed 21 native checks and ControlPointReader passed 47.
All three manifests and eleven malformed cases validated. Shell and PowerShell
build syntax passed. The private cumulative overlay passed 42 Linux PowerShell
fixture checks (R6/R1/R2 to R4 on R19/R23), not Windows installation acceptance.

## Scene API R5 candidate

38 new assertions (19 per core), 184 prior binary regression assertions
(92 per core). Native raw position/grounding/material parity, inactive and
empty definitions, detached output, unchanged legacy capture, exact budget,
nonfinite and missing data rejection, independent helper. 130 old declarations
retained, 28 additive, exact 158 declaration reference/runtime parity.
Not final rendered road sampling or Windows acceptance.

All three public plugins and three helpers rebuilt with framework references
only. Fresh examples passed 121 host/native fixture assertions on R19.
Three manifests and eleven malformed cases, shell and PowerShell syntax passed.
56 private overlay fixture assertions for R6/R1/R2/R4 to R5 on both cores.

## Scene API R6 candidate

20 new assertions per R19/R23 fixture; 111 original R1/R2/R4/R5 binary
regressions per core. Native multiplier default and signed angle conversion,
placement, selection, detachment, budget, missing and nonfinite data, empty
collections, independent helper. All 158 prior declarations retained, 20
additive; exact 178 reference/runtime declarations. Three public plugins and
four helpers rebuilt from framework references only, 141 fresh host/native
checks on R19. Three manifests, eleven malformed cases and shell/PowerShell
syntax passed. 70 private overlay fixture assertions. Windows acceptance
pending; no resolved surface or live mesh claims.

## Scene API R7 candidate

19 new assertions per native R19/R23 fixture; 131 original scene regressions per
core. Identity deduplication, detached stored transform and path node parity,
selection and flags, no lazy object name mutation, independent domains, record
budget, nonfinite/missing data rejection and source-only helper. All 178
prior declarations retained; 33 additive, 211 exact ABI parity. Three plugins
and five helpers built from framework references only. 160 fresh host/native
checks on R19; three manifests and eleven malformed cases, shell and PowerShell
syntax passed. 84 private overlay fixture checks. Windows acceptance pending.

## Scene API R8 candidate

19 new native assertions per R19/R23, 150 prior binary regressions per core. Stored wall path/profile/material parity, metadata/counts, detachment, independent domains, budget and invalid data checks. Exact 248 public declarations, 211 retained, 37 additive. Three plugins and six helpers rebuilt from framework references only; 179 fresh host/native checks, manifest validation and shell/PowerShell syntax passed. 98 private overlay fixture checks. Windows acceptance pending.

## Scene API R9 candidate

21 new native assertions per R19/R23, 169 prior binary regressions per core. Typed category and native path parity, duplicate occurrences, optional metadata, no lazy name mutation, detached data, counts-only compatibility, exact budget, null and oversized data checks. Exact 267 public declarations, 248 retained, 19 additive. Three plugins and seven helpers rebuilt from framework references only; 200 fresh host/native checks, manifest validation and shell/PowerShell syntax passed. 112 private overlay fixture checks. Windows acceptance pending.

## Scene API R10 candidate

25 new native assertions per R19/R23, 190 prior binary regressions per core. Metadata, class-specific bounded pages, native point parity, detachment, end/invalid offsets, point/node/record budgets, nonfinite and cyclic topology checks, million-entry repeated-reference late-offset page and unchanged storage. Not a real million-point import benchmark. Exact 316 public declarations, 267 retained, 49 additive. Three plugins and eight helpers rebuilt from framework references only; 225 fresh host/native checks, manifest validation and shell/PowerShell syntax passed. 126 private overlay fixture checks. Windows acceptance pending.

## Scene API R11 candidate

21 new native assertions per R19/R23, 215 prior binary regressions per core. Static/moving camera parity, three native paths, stored placements and waypoints, detachment, independent domains, opt-in semantics, missing/invalid data and exact record budget. Exact 389 declarations, 316 retained, 73 additive. Three plugins and nine helpers rebuilt from framework references only; 246 fresh host/native checks, manifest validation and shell/PowerShell syntax passed. 140 private overlay fixture checks. No Windows acceptance or generated AIW validity guarantee.

## Scene API R12 candidate

20 new native assertions per R19/R23, 236 prior binary regressions per core. Named/list gate occurrences, native extents, corridor/collision values, attachment anchors, raw unresolved waypoint links and sectors, detachment, opt-in behavior, exact budget, nonfinite/null and missing optional data. Exact 463 declarations, 389 retained, 74 additive. Three plugins and ten helpers rebuilt from framework references only; 266 fresh host/native checks, manifest validation and shell/PowerShell syntax passed. 154 private overlay fixture checks. No Windows acceptance or generated AIW validity claim.

## Scene API R13 candidate

17 new native assertions per R19/R23, 256 prior binary regressions per core. Native default group and duplicate/group-only membership, reference identity links, hierarchy template parity, configured piece origin and scale, sectional key parity, detached data, independent domains, old capture behavior, budget, nonfinite/null and absent profile checks. Exact 528 declarations, 463 retained, 65 additive. Three plugins and eleven helpers rebuilt from framework references only; 283 fresh host/native checks, manifest validation and shell/PowerShell syntax passed. 168 private overlay fixture checks. No Windows acceptance or generated hierarchy/mesh claim.

## Scene API R14 candidate

12 new native assertions per R19/R23 and 273 prior binary regressions per core. Stored coefficients, ordinal keys, detachment, implied domains, opt-in compatibility, budget, empty/absent data and independent helper validated. 528 prior declarations retained, 10 additive; exact 538 ABI. 182 private overlay fixture checks. No live mesh or evaluated UV claim; Windows acceptance pending.

Canonical source-only build: three plugins and twelve helpers compiled; fresh public TextureChartReader passed 12 native R19 assertions.

## Scene API R15 candidate

19 new assertions per native R19/R23 fixture, 285 prior binary regressions per core. Stored matrix/count parity, nested duplicate occurrences, unresolved assets, no preview generation, detachment, opt-in, budget, cycles, depth, invalid values and absent caches. 568 exact ABI declarations; 538 preserved. 196 installer fixture checks. No live rendered geometry or freshness guarantee. Windows acceptance pending.

Canonical public build: three plugins and thirteen helpers compiled; fresh CacheReader passed 19 native R19 assertions.

## Scene API R16 candidate

19 new assertions per native R19/R23 fixture, 304 prior binary regressions per core. Stored matrix and note metadata parity, occurrence identity, detachment, opt-in, independent domains, budget, invalid and absent data. 594 exact ABI declarations; 568 preserved. 210 installer fixture checks. No live geometry or simulator export validity guarantee. Windows acceptance pending.

Canonical public build: three plugins and fourteen helpers compiled; fresh RaceCacheReader passed 19 native R19 assertions.

## Scene API R17 candidate

21 new assertions per native R19/R23 fixture, 323 prior binary regressions per core. Optional interface discovery, nearest-node ties/radius, native sample-chord projection, stacked and sloped triangles, reversed winding, exclusions, boundary and no-hit semantics, budget, thread, readiness, invalid data and detachment. 629 exact ABI declarations; 594 preserved. 224 installer fixture checks. Native spline sampling behavior retained, not exact rendered geometry. Windows acceptance pending.

Canonical public build: three plugins and fifteen helpers compiled; fresh SpatialReader passed 21 native R19 assertions.

## Scene API R18 candidate

21 new assertions per native R19/R23 fixture, 344 prior binary regressions per core. Optional interface, valid/no-op plan, name validation, detached observation, superseded tokens, stale name, replaced/reordered road, project replacement, closure, readiness and thread checks. 658 exact ABI declarations; 629 preserved. 238 installer fixture checks. No actual edits or undo integration. Windows acceptance pending.

Canonical public build: three plugins and sixteen helpers compiled; fresh EditPreflightReader passed 21 native R19 assertions.

## R19 transaction research checkpoint

30 isolated native undo-list assertions and 16 native serialization assertions passed across both supported cores. Four full native restore attempts failed; the prototype is not exposed to plugins. The serializer also modifies native bookkeeping before file creation. History rollback is not scene rollback. R18 remains the current source-only contract; 730 R18 regression assertions passed again, with no runtime or installer change. Full editor undo/redo, save/restore and dirty-state ownership remain required before enabling writes.

## R20 restore research checkpoint

Four instrumented headless native restore suites passed (68 assertions, including 16 repeated save assertions and 52 restore/candidate assertions). Eight native reader calls restored tested names and control nodes. Seven calculation/rendering routines were suppressed in isolated test assemblies; no change to maintained runtime or public contract. Candidate loader preserves the original venue reference and cursor in tested cases, but not proven all global state. Full unmodified editor restore, dirty-state lifecycle, rollback and rendering remain gates.

## R21 consolidated native reading

19 new assertions per R19/R23, 365 existing assertions per core; 252 installer fixture checks. Native definition parity, detachment, budget and invalid input tests. Stored data only; live buffers, resolved geometry and Windows acceptance remain pending. 658 prior declarations retained; exact 848 reference/runtime ABI.

Canonical public build: three plugins and seventeen helpers compiled; fresh NativeReadReader passed 19 native R19 assertions.
