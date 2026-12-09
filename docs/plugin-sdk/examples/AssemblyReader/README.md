# Assembly reader (R13 scene candidate)
Source-only helper. Call AssemblyReader.Summarize(scene) on the UI thread
with a discovered ISceneV1. Checks capability flags before reading native
group occurrences, hierarchy templates and SObject definitions.
No assembly expansion or geometry rebuild.
