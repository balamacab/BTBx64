# Asset reader (R9 scene candidate)
Source-only helper, not a standalone plugin. Call AssetReader.Summarize(scene)
on the UI thread with a discovered ISceneV1. Checks capability 4096 before
using new members. Enumerates loaded package asset entries without file I/O.
