# GamingFer BTBx64 v0.1.5 — portable preview

Changes since v0.1.4 (December 10, 2026):

## Richard Burns Rally
- Updated the integration for the official RBR Blender Track Exporter 1.0.0-rc.7.
- Native interactive fences and rigid objects: embedded XPack properties, persistence, capture and export, including multipart fence receivers and surface-based lighting interpolation.
- Per-project RBR export settings persist across export and project changes. Advanced export options include split LBS, texture compression, optional stage centering/altitude, cloud overrides, and shadow simplification and quality controls.
- Consecutive authored road sections are welded before lighting; normals and vertex lighting are reconciled at junctions.
- Adaptive shadow atlas follows the actual authored BTB centreline, with configurable shadow strength, density, range and resolution. Complementary local planar baking and final native RBR shadow-map reconciliation reduce discontinuities on winding roads.
- DDS passthrough retains compatible original compressed texture blocks and mipmaps, with final byte-level verification.

## rFactor / rFactor 2
- Large SObjects are segmented into compatible native GMTs while preserving visual/material data and ordinary object export behavior.
- Optional automatic invisible, double-sided collision walls for SObjects, with BTB and XPacker property controls and persistence. The visual mesh remains separate from the collision mesh. Stale SCN protection and temporary mesh cleanup are retained.

## Distribution
Two ZIPs, no installer:
- **Base:** BTBx64, XPacker, application-local libraries, plugins and bridge scripts, including the existing isolated ditch Python runtime. Blender and Gmsh are not included; use compatible existing or separately obtained runtimes.
- **Bundle:** same application files plus the portable Blender 5.3.0 and Gmsh 4.15.2 runtimes from the previous bundle, with their notices and source archives.

Extract into a separate copy of your legitimately obtained original BTB installation. Original commercial content, private projects, XPacks and experimental private Stage Generator/colour-harmonization work are not redistributed. Native Import Stage is retained. The official RBR exporter add-on is not redistributed; obtain rc.7 from its publisher and extract it to RBR/Addons/rbr_track_exporter. Define a BTB centreline before exporting with the adaptive shadow atlas enabled, or disable the atlas for vertex-only lighting. Native D3D9 remains the default.

## Validation and known limitations
- The accepted private Guateque Windows export and in-game review reduced 382 of 383 selected native seam gaps; average measured gap fell from 33.952 to 4.771 on a 0–255 scale. A residual lighting band near 6.6 km remains; the full-stage export was slower. These are single-stage observations, not a guarantee for every track.
- The public port was checked for managed dependencies; the native GMT/SCN fixture reproduced 12 accepted private output files byte-for-byte with mocked GPU buffers. An RC7 Blender/native fixture completed without native errors or warnings. The combined public build has not had a new interactive Windows or in-game acceptance run.
- The separate experimental rFactor road-weld, Object Islands, and unfinished colour-harmonization changes are not included. No installer is provided.
