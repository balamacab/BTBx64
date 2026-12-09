# Instructions for independent AI coding agents

Read README.md, API.md, MANIFEST.md, DEVELOPMENT.md and SCENE-INTEGRATION.md
and SCENE-API.md before generating a BTBx64 plugin. Treat the compile-only source as the exact
API v1 compiler contract, not a mock implementation to ship. Read the scene
proposal only as future design. Do not invent functions, use private reflection,
or claim mesh/road/node edits through APIs that are not implemented.

## Required workflow

1. Determine the requested capability and whether v1 can implement it. A menu,
   toolbar, plugin-owned dialog or external file processor is supported. Read-only native scene access is available in the R10 candidate via SCENE-API.md.
   Other native operations need a documented additional service. If absent, identify the
   missing read/write contract, produce independent algorithm tests and propose
   integration; never pretend a nonworking scene method exists.
2. Choose a stable vendor-specific ID and assembly basename, actual version,
   one public concrete IPluginV1 class and API version 1.
3. Use C# compatible with CLR 2.0 libraries, x64 target; compile the reference
   source separately with exact identity. Reference it, do not copy it into
   package. No BTB binary needed.
4. Implement pure computations separately; register only menu and optional
   toolbar. Prompt for input explicitly; own your resources and dialogs.
   Defer lengthy work; progress, cancellation and rollback; use English UI.
5. Generate same-basename JSON with all manifest fields, meaningful default
   grouping/ranks. Respect custom layout and enabled choices; never write
   plugins.order or force layout. Validate with supplied linter.
6. Deliver source and plugin-only DLL/JSON/resources, build instructions,
   hashes, dependencies, license notices and test evidence. No host/core
   hash coupling; no host modification. Keep reference DLL out.
7. Run compatible compile and pure tests; clearly identify real host tests
   still required. Do not claim Windows acceptance from compilation or Mono.
   For scene integrations require transaction/undo/export parity tests.

## Prompt to reuse

"Create a BTBx64 plugin implementing the documented API v1. Use only the
published compile-only contract and standard compatible framework APIs.
Generate a separate same-basename schema-1 JSON manifest with default menu,
section and order. Preserve user configuration. Do not assume proprietary
binaries, undocumented scene members or a specific host hash. Keep domain
logic separate, validate inputs, provide cancellation and compatible CPU
fallback when applicable. Produce reproducible source, plugin-only package
and tests; state which real host and scene validation remains necessary.
If a requested editor operation is not exposed, specify the missing typed
service without falsely implementing a native integration."

## Expected output

Source tree and code, manifest, build command and output file list, expected
menu behavior and user overrides, tests actually run with results, unresolved
API/dependency/runtime requirements. Clearly mark future/proposed contracts.
Do not include credentials, private assets, internal server paths or
proprietary host implementations.
