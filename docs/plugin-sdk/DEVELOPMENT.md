# Development, packaging and acceptance

## Engineering rules

Separate domain computation from WinForms adapters. Prefer deterministic pure
functions with test fixtures, explicit SI units, input limits, cancellation and
progress. Keep Register fast. Do not assume a loaded project. Use an owned
dialog; close/dispose only your own resources. Run long I/O, parsing, geometry
and GPU work outside UI thread; use BackgroundWorker or compatible Thread
primitives, report progress through UI marshaling. Do not mutate controls from
workers. Cancellation should stop only your own work and not publish partial
results as success. Never terminate BTB or unrelated processes. There is no
host cancellation or shutdown callback. Catch/report errors, keep original
inputs and separate temporary outputs, release file handles/bitmaps.

GPU features must have equivalent automatic CPU fallback on no compatible
GPU/driver, initialization, allocation or recoverable computation errors.
Compare numerical/geometry results and record fallback cause. Never silently
lower fidelity. Do not assume NVIDIA, CUDA, OptiX, AMD or Intel support.
Data providers require explicit user selection, authorization, attribution and
license compliance. Do not substitute providers secretly, or distribute
proprietary BTB assets.

## Independent plugin delivery

Depend on versioned public API, not a particular host hash/release or core
executable. Never patch/reinstall the host as part of plugin-only installation.
Declare actual dependencies; no automated dependency resolver. Direct Plugins/
DLLs are scanned, so avoid dropping unrelated libraries there. Any custom
dependency loading is your responsibility and must be tested. Use unique
vendor-owned resource directories; avoid shared dependency replacement.
Do not put a compile-only API DLL, host DLL, commercial original or user data
in your package. Separate reference-only and distribution outputs.

Deliver source, DLL, matching JSON, own resources, dependency notices/licenses,
build instructions, version notes and SHA-256 list. Installer (or manual
procedure) verifies own payload, closes BTB/XPacker, checks known existing
plugin-owned hashes, stages both DLL and JSON, backs up previous files, verifies
installed hashes and rolls back on failure. Never overwrite unknown files
silently or modify plugins.order. Restart manually. The current R6 UI supports
DLL plus adjacent JSON, not ZIP/dependency installation. Source-only packages
can be authored and compiled without BTB; runtime testing requires compatible
licensed BTB and host. Installing files alone is not evidence of registration.

## Test matrix

- Compile with compatible CLR references and x64 target; check assembly identity,
  unique ID, API version, manifest filename and schema. Confirm no proprietary
  binary is needed for the build.
- Pure data/algorithm tests: valid, empty, malformed, huge, cancelled, negative
  paths; deterministic output and resource bounds. No source mutation.
- Real host: cold start, successful registration, menu/toolbar click,
  malformed sidecar, missing dependency, duplicate ID/label, failed Register,
  callback errors, disabled state. Manifest grouping with other plugins.
- Custom location/order, Save, Cancel, restart, Use default, global reset;
  activation preserved; no duplicate headings; old hosts fallback.
- Installation: fresh, known upgrade, idempotence, unknown file rejection,
  checksum mismatch and rollback; host/core/config/unrelated files untouched.
- Scene editing (when a documented service exists): snapshot/transaction
  revision checks, undo/redo, save/reopen, shared consumers and export, no partial
  state on error. See scene specification; do not claim v1 provides these.
- Actual Windows interaction and real workloads before claiming production
  compatibility. Distinguish compilation, fixture tests, native registration,
  full end-to-end editing and public release.

## Troubleshooting

No menu: confirm real host installed, compatible x64 .NET framework target,
enabled plugin, exact identity and ID, matching basename, valid menu path,
no duplicate labels, dependencies. Look at manager status (Loaded, Disabled,
Failed / incompatible, etc.). BTBPlugins.log is written only when host
diagnostics marker BTBCpu.enabled is present; do not enable persistent public
logging automatically. For runtime compatibility issues provide sanitized
logs and exact plugin version; avoid publishing project/user paths or secrets.

Never substitute reference assembly for runtime to fix missing host.
A successful compile against the reference is not a functional host test.
