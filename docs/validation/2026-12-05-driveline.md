# Driveline validation checkpoint — 2026-12-05

User reported that the current working installation is good and requested that the validations be committed. This records the cumulative development validations through Adapter01YX; the exact Windows-installed hashes were not independently retrieved in this turn. No new installer or public release is implied.

## Validated cumulative changes

| Candidate | Feature | Automated evidence |
|---|---|---|
| Adapter01YT | Optimize Fastline, Car / single-speed Kart, circular virtual links, mobile pitlane anchors | 747 checks; native persistence / AIW lateral intersection; 10 managed regression suites |
| Adapter01YU | Actual road coverage during optimization; adaptive subdivision refinement; replay capture | Exact synthetic failure reproduced and corrected; 747 checks; 10 regression suites |
| Adapter01YV | Compact native cubic Bezier Fastline | 751 checks; straight 61→2, hairpin 171→6, circular fixture 128→4 editable nodes; native tangent persistence; 10 regression suites |
| Adapter01YW | Object/SObject visibility while editing driveline | 1,536 render-gate checks; 751 Fastline checks; 10 regression suites |
| Adapter01YX | Fast edit button synchronized with main toolbar eye | 1,152 state/render checks; 751 Fastline checks; native preview/pacenote tests; 10 regression suites |

The recorded attestation files for all five candidates were checked again successfully against their respective binary and evidence files. Latest cumulative Fastline helper SHA-256: `3aaed0ffa2e9a8f84059e5121257dce6a32910de5854a38477b5020adf49bd84`. Windows interaction is user-reported good, not a separate instrumented regression report. Full simulator export and collision validation remain outstanding. The profiles are generic dynamics approximations, not telemetry-calibrated lap-time predictions.

## Issue #40 — experimental Pit Path Extensions

Separate research prototype, not installed in the current Windows build. Open one-way paths with capped start and single downstream attachment, native node/corridor editing integration, Pitlane defaults (-4, -2, +2, +4 m), per-node interpolation. Daytona reference findings are documented in issue #40. Native AIW writer tested with two extensions (seven additional waypoint records); 21 pre-existing path records are preserved after necessary special-position index remapping. 58 core assertions and headless base-v4 native project save/reopen pass. Shared project validator changes compile for development and public variants; the new extension envelope is validated structurally before accepting it. The full v5/v6, autosave, backup, external terrain and shared-process regression suite has not yet been run on this updated prototype. Windows editor/undo and live rFactor AI driving remain unverified. PitExtensionsStart header semantics, garage association and simulator compatibility remain open. No candidate package, promotion, or release.

This document contains only validation metadata, not proprietary binaries, source material from Daytona, or private project files.
