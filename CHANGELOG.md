# GamingFer BTBx64 v0.1.6 — Guateque / RBR pipeline preview

This cumulative portable preview brings the latest Guateque-tested RBR lighting and shadow pipeline into the public BTBx64 distribution.

## Richard Burns Rally
- Spatial Shadows are the default high-detail shadow mode, with independent tile size, density, sampling and GPU memory allowance. The traditional adaptive atlas remains available as an exclusive alternative.
- Preserve the original or post-smoothing float vertex normals when reconstructing shadow proxies and complementary geometry, eliminating the known normal-reencoding fallback that caused localized shoulder shadow bleeding. Existing normal tolerance remains unchanged.
- Optional contact shadows are modulated by existing receiver lighting; contact-shadow preparation is optimized without changing generated geometry or modulation. Contact Shadows are independent of spatial/atlas mode.
- Colour Harmonization: analyze object texture colours in XPacker, apply group-specific colour factors and opacity in BTB, preserve current cached assignments and refresh stale placements on export. Native RBR capture transfers authored group RGB; interactive assets remain excluded from inappropriate static group processing.
- Separate terrain/object shadow lift and highlight reduction controls. The final DDS terrain and vegetation RGB compensation controls can be enabled independently or together; terrain compensation defaults on and vegetation compensation defaults off. Original diffuse files, texture alpha and mip structures are retained; corrected variants are scoped by receiver category rather than overwriting shared textures.
- Preserve road section welding, DDS passthrough, native interactive rigid objects and fences, persisted export settings and official RC7 integration from v0.1.5.

## BTB and XPacker
- Colour Harmonization editor controls, selected-object preparation, group grades, stage reload and automatic refresh following terrain or placement changes.
- Detached viewport toolbars and menus for Top, Front, Left and 3D; independent toolbar visibility.
- Startup and stage-load progress windows; the startup launcher delegates to the managed BTB core, and the stage-load indicator is independent of the editor window.
- XPack Receive Lighting XML loading corrected while retaining instance overrides.

## rFactor / rFactor 2
- Road section welding for overlapping authored road geometry (preview).
- Preserve authored vertex alpha in native object GMT export, including tree billboards, without changing legacy blending. Retain segmented high-poly SObjects and optional invisible automatic collision walls.

## Downloads
- **Base ZIP:** BTBx64, XPacker, application libraries, plugins and the isolated ditch runtime. Supply compatible Blender and Gmsh separately.
- **Full Bundle ZIP:** identical application payload plus the existing portable Blender 5.3.0 and Gmsh 4.15.2 distributions with upstream notices and source archives.
- The [Dynamic Fences XPack](https://github.com/balamacab/BTBx64/releases/download/v0.1.5/GamingFer-Dynamic-Fences-XPack.zip) remains compatible and is separately downloadable.

No installer. Extract the ZIP directly into a separate copy of your legitimately obtained BTB installation. Close BTB and XPacker before upgrading. Original commercial resources and private stages/XPacks are not redistributed. The separately licensed official RBR Track Exporter rc.7 must be obtained from its publisher. See README-EXTRACT.txt and SHA256SUMS.txt.

## Validation and limitations
- Full private Guateque export: 264,427 of 265,130 eligible spatial-shadow triangles entered the atlas (99.73%); normal-related rejections fell to zero, with 703 non-normal fallback triangles. Export finished with zero native errors/warnings and the in-game visual result was accepted with both RGB compensations enabled. Single-stage observations, not a guarantee of the same coverage on other stages.
- Public port: managed member reference audit passed; native GMT/SCN regression reproduced all 12 prior output files byte-for-byte using test GPU buffers. Authored vertex alpha test verified 96 vertices across 12 GMTs, only alpha bytes changed. RC7 Blender fixture mapped 202/202 candidate triangles and preserved 31/31 DDS variants byte-identically, zero native errors/warnings. Settings and RGB controls, colour refresh and cache regressions passed.
- The combined public portable build is an experimental preview and has not undergone a fresh interactive Windows or RBR/rFactor in-game acceptance run. No experimental private Stage Generator, Object Islands, long-road research, or unlicensed commercial assets are included. Existing project backups are recommended; open older projects in the newer build rather than relying on an older build to read newly saved data.

## Previous releases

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

## Previous releases

# GamingFer BTBx64 v0.1.4 — cumulative preview

Changes since v0.1.3:

- **Terrain editing:** accepted Split Edge P6 optimizations ported to the public core, including spatial/incidence lookup, localized moves, selected-buffer reuse and parallel terrain scheduling. Public CPU fallback and water-aware topography remain intact. Mass Delete unsaved-project handling corrected.
- **Ditches and Canals:** Gmsh-backed excavation along roads and free painted paths, independent materials, material reachability, snow-bank material controls, preflight, gap and overlap handling, variable-depth transitions and mesh fill quality. 53 registered regression cases passed. Includes its isolated Python 3.13, NumPy and Shapely/GEOS runtime.
- **Native RBR export:** geometry preflight, mixed per-instance render/physical flags, collision-only objects, persistent shadow groups and DDS mode selector (Auto Preserve, Force Recompress, Strict Preservation). Compatible DDS files retain their original compressed blocks and mipmaps; verification reports mismatches. Native fixture verified all 13 distinct DDS files and 32 references byte-for-byte. Incompatible or incomplete DDS chains are recompressed in Auto and rejected in Strict.
- **Plugin Manager:** JSON defaults, native menu adapters, per-plugin configuration and Scene API R21 native-read SDK support. Surface Set To editor included. Existing Import Stage functionality is retained; the separate experimental Stage Generator plugin, its workers and Vulkan stage experiments are **not included**. Private-only native ditch-profile development and unqualified SObject experiments also remain private.
- **Packaging:** installer and complete extract-and-run package share the same application component inventory. Original commercial BTB resources are not redistributed; use your own legitimately obtained original 32-bit installation. The portable ZIP includes Blender, Gmsh, application-local DirectX redistributables and the isolated ditch runtime. The separately licensed official RBR exporter core must be obtained from its publisher as in v0.1.3. Installer preserves the original installation and existing user resources.

This is a preview: offline native/managed and filesystem tests are not a substitute for interactive Windows and in-game acceptance of this combined build. Back up your projects before upgrading. Existing private development overlays are not silently overwritten. See CHANGELOG.md and SHA256SUMS.txt.

## Previous releases

# GamingFer BTBx64 v0.1.3 — Full Migration Installer

- First-time setup requires an existing legitimately obtained original BTB 32-bit installation. Choose its folder and a separate new or empty destination. Setup copies the entire installation (XPacks, XPacker, Pacenotes, projects and resources), verifies it, and upgrades the copy to x64. The original stays unchanged. No purchase verification is claimed and no original commercial asset library is supplied.
- Complete cumulative x64 product: all previously public R19 features, XPacker, terrain generation, AIW, RBR export, aerial raster, normal smoothing, terrain UV controls, Vulkan option and official dependency setup. Existing compatible x64 installations can be updated directly with backups and rollback.
- Automatic CPU fallback in terrain anchor merging and topography when CUDA is unavailable, including systems without NVIDIA drivers. Native corridor generation correction retained. Water-aware topography reconstructs missing lake and river heights and nominal ocean levels using the Copernicus water-body mask and Google DTM shoreline information; valid DTM and road samples remain unchanged.
- User confirmed working lake generation on Windows and accepted Windows functionality for this release. Offline exact-candidate installation tests cover first-time migration, 25 historical upgrades, idempotence, rollback and safety guards; actual end-to-end GUI migration, Windows Radeon, full-corridor coverage and independent surveyed water accuracy have not been independently verified. Water estimates are experimental, not certified elevations. See DATA-SOURCES.txt for attribution and terms. Internet access and administrator approval may be required for dependencies.
- Development logging remains disabled. Private Stage Generator and SObject experiments are not included in this public release.

Download **GamingFer-BTB-v0.1.3-Full-Migration-Setup.exe**.

## Previous releases

# GamingFer BTBx64 v0.1.2 — R19 Terrain Fix Full Installer

- Replaces fragile terrain generation reflection metadata tokens with exact method signatures, preventing parameter-count mismatch when method metadata changes.
- Provides an English diagnostic for the specific parameter-count error.
- Retains the complete standalone Windows x64 installer, XPacker, minimal starter XPacks, required runtime libraries, optional Vulkan and portable dependency setup from v0.1.1. No prior BTB installation or GamingFer login required.
- Preserves all other R19 program binaries, existing user assets and configurations. Development diagnostic logging remains disabled.
- Native boundary and multi-panel tests passed against the corrected binaries. The reported private R23 failure was reproduced; the original public R19 test fixture did not reproduce it. Actual interactive Windows terrain generation and first launch remain unverified. Internet access and administrator approval may be required for system prerequisites. Original commercial asset libraries are not included.

Download **GamingFer-BTB-v0.1.2-R19-Full-Setup.exe**.

## Previous release history

# GamingFer BTBx64 v0.1.1 — R19 full installer

This release corrects the v0.1.0 installer, which incorrectly required a previous BTB x64 installation.

- Install into a new or empty folder, or upgrade a known supported installation.
- Includes the unchanged R19 application, XPacker, GeoTIFF, SharpDX and SharpZipLib runtime libraries and their applicable notices.
- Provides minimal independently generated Default and Common starter XPacks (basic tarmac, concrete and grass; not the original commercial asset library). Existing XPacks are preserved.
- Automatically provisions missing Microsoft DirectX legacy runtimes and Windows .NET prerequisites; Blender, the RBR exporter and Gmsh are downloaded from their verified publisher archives when selected (default).
- DXVK remains optional and selected by default. A failed Vulkan probe preserves native Direct3D 9 or the existing graphics configuration.
- No prior BTB x64 installation or GamingFer login required. Internet access and administrator approval may be required for system prerequisites.
- Experimental build; fresh directory file deployment is tested, but interactive Windows first launch, GDI+ starter icons, runtime downloads/install and GPU behavior have not been tested on a clean Windows machine. No original private installation snapshot or commercial asset library is included. Existing licensing requirements are not altered.

Download **GamingFer-BTB-v0.1.1-R19-Full-Setup.exe**.

## Previous R19 release history

# GamingFer BTBx64 v0.1.0 — R19 All Changes

Public experimental release, published as the latest regular GitHub release. No GamingFer account or login is required. An existing compatible BTB x64 installation is required. Back up projects and close BTB and XPacker before installation.

## Changes since v0.1.0-alpha.7

### Terrain material editing
- Expanded primary terrain material UV controls for selected polygons: rotation, scaling, offsets and fitting, without modifying secondary blending layers.
- Boundary and surface fitting, arbitrary rotation angles, stable vertex-bound UV mapping and metric fitting to reduce texture distortion.
- Global restores native primary UV mapping, clears custom transforms and fitted UVs, and resets U/V controls.
- Optional UV Wireframe and stretch heatmap: enable UV Diagnostics in Options > Advanced, then use Shift+W. W retains the original viewport modes.

### Terrain normals
- Flat, Smooth by Angle and Smooth All normal policies, with angle control and native reset.
- F12 smooths a region around the 3D target (default 500 m, configurable); Shift+F12 smooths the entire terrain with progress and cancellation before commit.
- Parallel native x64 CPU processing, local cache updates and one-pass terrain anchor invalidation.
- Preserve geometry, collision topology, texture coordinates and blending. Persist per-face normal policies in the project and editable recovery data; regional/global session state is not persisted.

### Export and editing fixes
- RBR wall specular layer export using UV2 and specular strength, connected to the existing Blender RBR Track Exporter. Diffuse-only and collision-only workflows remain unchanged.
- Correct the Align Terrain to Point Cloud 3D brush radius indicator; selection radius and per-vertex sample radius retain their separate meanings.
- All previous AIW collision corridor, rFactor export, kart AI, terrain, aerial, SObject and XPacker improvements retained. No native rFactor 2 exporter is introduced.

### Installation and compatibility
- Consolidated 37-component R19 baseline. Verified upgrades from supported historical builds, with backup, checksum verification, rollback and protection against unknown modifications.
- Graphical AMD64 installer, bundled official DXVK 3.2, optional pinned Blender/RBR and Gmsh setup. Existing dependency and Vulkan choices remain selected by default; Vulkan activation requires a successful probe.
- Persistent development log sinks disabled in the public variant, including terrain-normal timing and Python bridge file logging; live progress, error messages and operational exporter files remain. Root development logs are emptied after successful verified installation/reinstall.

### Important limitations
- Experimental build, not a claim of production stability. Full Windows GUI/GPU and simulator validation remains pending. The installer is unsigned.
- Projects saved with v16 terrain-normal data require a compatible R16-or-later reader. Keep a separate pre-upgrade project backup.
- Wall specular is limited to the supported RBR material layer; no per-material glossiness or bump/height mapping is introduced.
- Third-party worker and operational export logs may still exist. Visual UV diagnostics remain optional.
- TerrainNormalsSource.zip accompanies the new native normal backend, with its corresponding source and third-party license notices.

## Earlier cumulative public history

# GamingFer BTBx64 v0.1.0-alpha.7 — R6 KISS

Experimental prerelease. Existing compatible BTB x64 installation required. Close BTB and XPacker, and keep project backups.

## Changes since alpha.6
- Blue AI collision corridors: direct native mouse editing, fixed 20 cm minimum separation from the road corridor, a single Seed Collision Corridors button disabled once data exists, and darker interpolated sections. Save/reload and AIW collision width export, including pit corridors and extensions. Existing racing paths and speed calculations are retained.
- Faster native FASTEST optimization with equivalent numerical results and reuse of identical calculations.
- Faster SObject GMT export with linear index remapping; existing geometry and materials are preserved.
- Existing rFactor export summary and all previously accepted modeling, terrain, aerial imagery, XPacker and exporter functions retained.
- Persistent development diagnostics disabled in the public build, including export performance tracing. Live progress, error handling and operational export files retained. Root diagnostic logs are emptied after verified installation or exact-version reinstall, before startup.
- Existing graphical AMD64 installer, verified backups and rollback, pinned optional portable dependencies, and bundled official DXVK 3.2. Dependency and Vulkan choices remain checked by default. Vulkan activation requires a successful device probe.

## Validation and limitations
- R6 collision corridor operation was confirmed by the developer in rFactor 2. The public variant differs only in diagnostic sinks; calculation data and other method bodies are verified unchanged. This is not a native rFactor 2 exporter.
- New collision corridor project data requires an R6-compatible reader. Keep a pre-upgrade project copy.
- Full Windows graphical installer, GPU and dependency validation on the target system remain pending. Existing compatible BTB x64 required; unsigned installer may trigger SmartScreen.

## Earlier cumulative public history

# GamingFer BTBx64 v0.1.0-alpha.6 — R3 Clean

Experimental prerelease; existing compatible BTB x64 installation required. Keep project backups. Changes since alpha.4, including the alpha.5 maintenance correction:

## Maintenance update
- Refined internal calculations for AIW export and lap-time estimation.
- Maintained compatibility with existing projects and installer options.

## Driveline and AIW
- FASTEST, BLOCK, LEFT and RIGHT independent editable named paths, native spline controls, corridor widths, generation and persistence. Improved fastline and defensive line geometry, centerline entry guards and straight transitions. Native generation validation retained; user-authored path edits are not vetoed at export.
- Pit Path Extensions: directed open auxiliary paths, native node/corridor editing, contrasting node colors, preserved 3D right-click camera control and Ctrl-click insertion on a selected spline. AIW branch/cap/merge handling, saved project support and undo integration. Actual simulator pit navigation pending.
- rFactor export supports named paths and vehicle speed profiles; legacy unchecked export retained. Optional X30-class kart physics, bounded forward/backward braking and export-only FASTEST optimization with corridor inset, pit connection pins and fallback. BLOCK, LEFT/RIGHT and pit geometry preserved.
- Export completion summary reports selected vehicle model and FASTEST/BLOCK time parsed from generated AIW. Missing or retained values are identified. Exporter is native rFactor 1, not a native rFactor 2 exporter.

## SObjects, terrain and performance
- Independent SObject duplicate/edit, longitudinal dimension preservation, transverse origin/width controls and optional continuous UV mapping for repeatable materials. Continuous UV is opt-in; atlas materials should not use it. Newer project formats may be unreadable by earlier versions; keep backups.
- CUDA topography tile batching with CPU fallback; existing managed entry points retained. Parallel Gmsh execution preferences and worker; terrain extension uses local target-size grading. For a synthetic 25 km extension with 250 m target, faces 257,050 to 80,696, mesh phase 23.334 to 4.569 s, far median edge 118.28 to 239.92 m. This is a headless synthetic benchmark, not Windows performance or strict edge limit. Simplified contour area discrepancy remains known; precise outer contour passes the tested cases.
- Native rFactor export temporarily reconstructs verified unloaded external terrain and retains original textures/materials, invokes the original exporter and restores editor state even on failure. Invalid or missing archives fail before export. Native RBR workflow retained.
- Cumulative XPacker AMD64 repair, existing modeling controls and all prior public features retained.

## Installer and dependencies
- Branded graphical AMD64 installer with folder selection, exact hashes, compatible baseline checks, idempotent target detection, verified backups/rollback, version receipt and optional dependency setup enabled by default.
- Windows x64, PowerShell and .NET startup prerequisites checked; .NET 3.5 Windows feature offered if required and selected. Blender 5.3.0, RBR Track Exporter 1.0.0-rc.6 and Gmsh 4.15.2 official pinned portable archives verified; existing verified installations reused. NVIDIA CUDA driver probed; no automatic system driver changes.
- Official DXVK 3.2 x64 d3d9.dll and license bundled. Vulkan checkbox checked by default; uncheck to preserve existing graphics settings. Actual D3D9 device/clear/scene probe must pass before enabling. Local DLL backup, no system DLL modifications, native D3D9 switch via Set-BTB-Vulkan.ps1 -Mode Disable. Installer-launched BTB suppresses DXVK HUD/logs. DXVK requires a compatible Vulkan driver; this probe is not full GPU certification.
- Public build suppresses project-added persistent development diagnostic sinks, retains operational files and live progress. Private diagnostic R3 is unchanged.

## Validation and limitations
- Automated public-binary tests: ten shared suites, native named AIW writer and unchecked parity, 32 summary checks, estimated kart dynamics and optimizer; resource/method identity audit. Native mesh and topography worker evidence inherited from R3 where resources are identical. Full Windows graphical installation, actual Vulkan device probe on target, native GMT/RBR export, pit navigation, continuous UV rendering and live racing behavior remain unverified. Unsigned installer; Windows may show SmartScreen. No standalone licensed BTB installation supplied.
- No unmerged or experimental developer branches beyond consolidated R3. Earlier known limitations remain.

## Earlier cumulative public history

# GamingFer BTBx64 v0.1.0-alpha.4 — YR Clean

## Critical project compatibility fix (since alpha.3)
- Fix Invalid Venue.bin when Optimize Terrain by Visibility creates a snapshot of a project with sectional SObject scaling (native version 5).
- Centralize native project validation for versions 4 and 5 in VenueBackups.Check; visibility commit and external terrain recovery now share it. Existing completion marker, checksum and transaction safeguards retained. Other backup consumers including autosave, mesh fill, terrain deletion and road editing inherit the fix.
- Real native v4/v5 headless save, snapshot, reload, autosave and invalid-header/footer rejection and rollback tests passed for both diagnostic and public variants. GPU-only driveline methods bypassed in the test fixture. Existing backup retention and protected deletion tests passed. Windows interactive visibility operation and complete RBR/rFactor simulator validation remain pending.
- No change to project format, geometry, XPacker, pinned portable dependencies or exporter geometry logic. Existing compatible x64 installation required.

## Previous release history
# GamingFer BTBx64 v0.1.0-alpha.3 — YQ Clean

Experimental pre-release; changes since v0.1.0-alpha.2 (XV Clean). Existing compatible BTB x64 installation required. Keep backups of projects.

## Highlights
- Gmsh 4.15.2 meshing, globally persistent preferences and automatic hole detection.
- Adaptive topography sampling and terrain height fallback for sparse point clouds.
- Direct 2D object and SObject editing and node/Bezier handle priority.
- Continuous sectional SObject scaling in the viewport, duplicate SObjects, and negative spacing for interlocking pieces.
- AMD64 XPacker compatibility repair. One graphical installer deploys BTB, XPacker and all current adapter components, with default-selected portable dependency setup, official pinned downloads and SHA-256 checks.
- Public clean build suppresses project-added persistent diagnostic logs while retaining operational files and live progress. Development diagnostics remain unchanged.

## Complete development history since XV
XW: dynamic signal range numeric controls and min/max intensity sliders; apply on release or explicit Apply button. Native palette, point values and importer unchanged. Independent point cloud frustum culling switch for visual A/B testing. Managed range and editing regressions passed; Windows visual testing pending.

XX: Generate Surface Mesh uses a shared custom exterior triangulator for original generation and extending the existing terrain footprint. Select extension distance and maximum horizontal triangle edge (1-5000 m), gradual resolution transition, terminal-resolution offset arcs, scrollable dialog with separate mode panels. Existing anchor positions preserved; boundary faces may be subdivided to stitch. No native shoulder generation or global terrain merge in extension mode. Synthetic topology and native seam/rollback tests passed; actual Windows project and UI unvalidated.

XY: both exterior mesh modes start at the arithmetic mean of original exposed boundary edge lengths. Duplicate/zero/internal edges excluded. No smaller initial cell when requested edge cap is lower; effective cap is raised to permit the original mean cell diagonal and reported. Original anchors retained. Shared generator retries with translated grid phase on topology failure before refining offset arc only. Worker emits authoritative spacing metadata, checked by managed validator. Synthetic and native seam tests passed; Windows validation pending.

XZ: File > Venue Backup Manager > Restore selected. Single-selection restore saves verified current Venue.bin (including unsaved edits) as Venue Restore before atomic replacement, reloads via existing native recovery path, and rolls back on reload failure. Recorded checksums verified; legacy backups require native header/trailer and checked copy. No asset restoration or project duplication. Generic restore is blocked for projects with an external-terrain recovery marker or unresolved external layer. Existing delete, open folder and retention rules remain. Synthetic file transaction and native method-contract tests passed; interactive Windows reload pending.

YA: common exterior offset validation for both terrain modes, independent of mesh spacing. Offset distance measured from existing terrain in extension mode and road edge in normal mode. Explicit spacing is node separation, not triangle diagonal: final target = max(original arithmetic mean, requested outer spacing). Existing automatic density and extended bands retained. Logs reference, offset, domain, worker mesh, managed mesh, committed anchor bounds and measured offset samples. Reports reference and final spans. Rejects invalid offsets/extent mismatch, retains existing transaction rollback. Shared automatic constrained mesh-fill routine reused; older manual single-contour Mesh Fill unchanged. Adaptive grid and clipped seam edges mean individual triangle lengths vary. Synthetic 5km offsets and native commit/regression tests passed; Windows real-project validation pending.

YB: median of original boundary node separations with a 1m minimum replaces arithmetic mean in both automatic terrain modes. Manual Mesh Fill now derives synthetic closure and interior spacing from the median of original selected boundary edges (minimum 1m), retaining original anchors and native commit. Requested outer spacing is still max(initial,requested). Two-stage 5km center-based offset tests at origin and arbitrary X/Z pass; second expansion 4999.907m along all four axes. Existing offset validation retained; real project discrepancy not yet reproduced. Existing automatic bands and other tools retained. Manual and automatic triangulation engines remain separate. Synthetic/native regression tests passed; Windows visual validation pending.

YC: experimental optional Gmsh 2D backend for manual Mesh Fill (Gmsh...) and both Generate Surface Mesh modes via Mesher button. Choose existing standalone gmsh.exe (tested Linux CLI 4.15.2; not bundled or linked). Algorithms 1 MeshAdapt, 2 Automatic, 5 Delaunay, 6 Frontal-Delaunay, 7 BAMG, 8 Frontal-Delaunay for Quads with recombination disabled. Existing BTB mesher remains available/default in surface dialog. Shared Gmsh worker builds plane surfaces from closed loops, associates holes, translates to local X/Z plane, uses median>=1m and continuous distance fields, retains original boundary constraints, first-order triangles, verifies topology/area/extent before native commit. Manual Gmsh retains original XYZ and interpolates heights from validated fill; automatic reuses existing native height/seam/transaction routines. Gmsh target sizes are not strict maximum edge lengths; original boundary constraints may force local refinement. Gmsh path remembered for current session only. Windows GUI/child launch untested. All six algorithms passed synthetic single-loop and 50km ring tests, Frontal-Delaunay passed translated52km-to152km extent and native managed import/rollback; legacy regression tests passed.

YD: persistent global Gmsh preferences; default MeshAdapt, smoothing1, factor1, first-order triangles, no subdivision; automatic min/max retain operation sizing and 1m median floor. Explicit global max overrides sizing targets. Installer downloads and SHA256-verifies official Gmsh 4.15.2 x64, caches archive and auto-detects executable. Resizable preferences and surface dialogs. Existing legacy mesher remains selectable. Windows UI and download execution pending.

YE: default automatic Gmsh sizing grows continuously over full terrain width rather than saturating at 256m after 2km. Automatic outer target max(initial,previous terminal,width*density/50); positive global max sets terminal for automatic mode, with factor compensated. Explicit outer spacing, extended ranges, manual fill and legacy BTB unchanged. Global legacy distance bands checkbox preserves former Gmsh automatic behavior. Logs YE_GMSH_GRADING; rejects missing reference curves for graded fields. 25km radius actual MeshAdapt grading test passed; native and legacy regressions passed; Windows project validation pending.

YF: positive global Gmsh maximum is the authoritative outer sizing target in normal generation, custom spacing, extended bands and terrain extension. Zero preserves operation sizing. Explicit maximum can clamp starting median; manual Mesh Fill retains uniform median with global limits. Factor compensation preserves maximum in metres. Existing band profiles retained and normalized to positive global target. Preferences explain Gmsh default 1e22 (not a hard limit), BTB input range 1-100000m, zero automatic. Actual Gmsh target and native commit tests passed; Windows validation pending.

YG: outer Gmsh boundary resolution follows effective terminal element size in both automatic terrain modes. Rounded offset uses spacing-derived chord tolerance capped at 2 percent of offset or original strict tolerance if greater; sampled distance, bounds and containment checked before meshing. Existing inner seam, manual fill and legacy BTB mesher unchanged. Globally saved Precise outer boundary option restores original strict mode. Offset tolerance and measured range reported. Real Gmsh 25km radius and 50km extension tests show 316 to 20 and 468 to 60 exterior nodes, respectively, with zero exterior triangles below 30 degrees in those fixtures. Native commit and rollback and prior strict-mode regression tests passed; Windows validation pending.

YH: Mesh Fill (detect holes) finds enclosed terrain boundary loops from native face incidence, using selected nodes only to identify regions. Multiple independent holes supported; unselected boundary nodes retained, exterior openings ignored, unrelated selections ignored. Mesh Fill (Gmsh...) now opens preferences then detects holes. Existing selected-contour modes remain available under explicit labels. Uses global mesher and median spacing minimum1m, preserves native boundary anchors and existing faces. Validates actual rendered terrain and road occupancy before commit, backup for saved projects, transactional rollback and native refresh/undo. Ambiguous road-linked boundaries and holes containing occupied islands are rejected rather than overwritten; Windows actual project and menu validation pending. Native multiple-hole and coverage rejection tests plus prior regressions passed.

YI: globally persisted editable Generate Topography distance/spacing bands, default 15/30/50/100/250/500m through 100km; original 15/30/50m profile remains selectable. Road profile unchanged. Adaptive Calculate Terrain enabled by default, retains native valid Ground samples, otherwise nearest valid Ground point within adjustable maximum fallback radius (default1000m, native initial radius preserved), respects vertical cutoff and preserves Y if missing; global disable retains original behavior. Existing CUDA initial sampling retained with CPU indexed fallback. Synthetic 100km estimator reduces 12679994 to373455 points; native sparse/vertical/CPU-CUDA hybrid and editing/scene/median regressions passed. Full Windows UI and live download/large project performance pending.

YJ: single right-click Mesh Fill entry, automatically detects selected enclosed gaps first; if no selected closed hole, retains existing selected-contour fill with global mesher. No preferences or success popup; missing executable refers to Generate Surface Mesh > Gmsh Mesh Preferences. Native Fill and Flatten retained. Existing coverage rejection is not bypassed by fallback after a detected hole fails validation. Menu consolidation and repeated scan, native hole/median and scene/edit regressions passed; Windows click integration pending.

YK: Gmsh extension targets cannot fall below the original boundary median, even when global maximum or size factor is smaller. Normal and manual global limits unchanged. Shared sizing feeds outer geometry resolution and mesh generation; managed reader rejects invalid extension target before commit. Regression contract reproduces 52km terrain +50km extension with median2001.918/max1000, all six Gmsh algorithms and sizing cases. Mandatory meshing gate and dependency map saved on build host. Windows project validation pending.

YL: New 2D Objects and SObjects toolbar toggle (off by default). Native wireframe only in orthographic views; direct left-button movement, no separate editing command. Native grounding retained; grounded splines follow terrain. Existing 3D paths unchanged. Windows UI and graphics validation pending.

YM: Selected SObject node and Bezier handles take priority over whole-spline dragging in 2D. Only the chosen node or control point changes; wireframe body still moves the entire spline. Native culling and executable unchanged. Windows interaction pending.

## Sectional scaling (YN–YO)
- Add/remove sections, movable cross-section line in 2D/3D, modeless list, X/Y/Z 1–500%, Scale/Tile textures and width anchor. Only existing vertices move; no added topology or piece count changes. X scales individual piece lengths, so gaps/overlaps are possible. Y is height; Z is width.
- Settings are persisted per instance. Projects with scale data use native version 5 and newer profile codec when necessary; older BTB builds cannot read all such projects. Keep original project copies.
- YO workflow approved after interactive Windows test; black marks at 20% lateral scale remain open (#39).

## Duplication (YP)
- Toolbar icon duplicates the selected SObject in place, selects the independent copy in movement mode, preserves properties, nodes, patterns, randomness and scale profile. Unique name, native undo. Avoids the legacy clone path that changes original CanStretch.

## Signed spacing (YQ)
- Space Before/After accepts actual negative offsets; corrected advance and placement for curved, rigid and grounded paths plus transform-only export. A 1.06m test piece advances 0.86m with -0.20m total spacing. Zero/positive behavior retained. Invalid nonpositive/near-zero pitch falls back to safe nonnegative spacing; internal overlaps work best with first-before and last-after zero. Native spline endpoint clamping remains.
- 866 signed-spacing and 726 duplication assertions passed in headless fixtures; ten inherited managed suites passed in diagnostic YQ.

## XPacker and setup
- XPacker 0.4.0.0 retargeted to AMD64 and GamingFer.MDX64, determinant compatibility helper. Exact public candidate assembly/JIT, real 3DS parse and XPack archive roundtrip passed. Full GUI/import still needs Windows verification.
- Blender 5.3.0, RBR Track Exporter 1.0.0-rc.6 and Gmsh 4.15.2 download from official publishers, not bundled. Reuse verified portable installs. See DEPENDENCIES.json for versions, URLs, hashes and install locations. If a dependency fails, core remains installed and the installer reports partial success. Retry Setup-Dependencies.ps1 with -BtbRoot pointing to BTB. Unmanaged/incomplete existing Blender runtime may require manual preservation/renaming before retry.
- Existing compatible BTB AMD64 installation, Windows PowerShell/.NET, compatible GPU driver for GPU tools, Internet for first-time portable downloads. DXVK optional and not included. No standalone licensed BTB installation.

## Known limitations / validation
- Unsigned experimental installer; Windows SmartScreen may prompt. Actual Windows installer, complete live save/undo, native RBR and rFactor 1 exported collision/visual validation still pending. Do not interpret automated headless tests as simulator certification.
- Sectional scaling black marks (#39); no automatic topology repair. rFactor 2 is outside current scope. 1 MB development log rotation is not part of this release.
