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
read native spline data successfully. Cardinal open/closed roads tested;
Bezier, live Direct3D buffers and full Windows editor acceptance remain pending.
See [SCENE-API.md](../SCENE-API.md) and [CHANGELOG.md](../CHANGELOG.md).
