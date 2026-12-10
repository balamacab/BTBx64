GamingFer BTBx64 v0.1.4 - Extract and run

1. Close BTB and make a complete independent copy of your original, legitimately obtained BTB 32-bit folder.
2. Extract this ZIP directly into the copy, allowing replacement of the named files.
3. Open BobsTrackBuilder.exe.

No installer, prerequisite preparation script, or Windows system changes are required by this package. It includes the unmodified application-local Microsoft D3DX9_43 and D3DCompiler_43 x64 redistributable DLLs, portable Blender and Gmsh. Existing Windows CLR support is still required. The original commercial assets, Pacenotes, XPacks and projects must come from your own 32-bit installation. No original commercial assets or private development plugins are distributed.

The standard original folder should not contain a third-party x86 d3d9.dll wrapper. If it does, preserve that wrapper outside the copied application folder. The native Windows D3D9 backend is the default; DXVK is included separately, not forced.

RBR export: the publisher's add-on includes a separately closed-source native core. Its redistribution rights are not established. If needed, obtain the official 2.53 MB archive and extract its contents into RBR\Addons\rbr_track_exporter. BTB's existing export integration loads the add-on during export; no preparation script is required. This is optional for base BTB startup.
https://github.com/RichardBurnsRally/blender-track-exporter/releases/download/v1.0.0-rc.6/rbr_track_exporter-1.0.0-rc.6-windows_x64.zip
SHA256 766490a94e26bec9a15854b397bd8350a08666ea7b61944ea9f03b1ca9b6cbcf

Microsoft redistributable use is subject to Microsoft-DXSDK-LICENSE.txt. The package is not endorsed by Microsoft. This software is based in part on the work of the Independent JPEG Group. The original Microsoft notices are provided. Blender and Gmsh retain their original licenses and corresponding upstream source releases in Sources. Additional upstream source/build information: https://developer.blender.org/docs/handbook/building_blender/ and https://gmsh.info/doc/texinfo/gmsh.html.

This cumulative preview includes the Plugin Manager, Ditches and Canals, Split Edge P6 and native DDS preservation. Stage Generator is excluded. Interactive Windows acceptance of the combined build remains pending.
