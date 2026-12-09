# Cloud reader (R10 scene candidate)
Source-only helper. Call Summarize(scene) on the UI thread with a discovered
ISceneV1 for cached counts and metadata. ReadPage(scene,cloud,offset) reads
at most 10,000 Road points in native octree storage order. Check result status,
NextOffset and HasMore; stop or restart if the native cloud changes.
No stable cursor across scene edits, no GPU or file I/O.
