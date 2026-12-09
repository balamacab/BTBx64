# Wall and catalog reader (R8 scene candidate)
Source-only helper, not a standalone plugin. Call WallCatalogReader.Summarize(scene)
on the UI thread with a discovered ISceneV1. Checks both capabilities before
using new members. No archive I/O or mesh generation.
