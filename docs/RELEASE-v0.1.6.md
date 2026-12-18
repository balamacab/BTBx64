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
