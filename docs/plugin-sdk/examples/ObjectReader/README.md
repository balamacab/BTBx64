# Object reader (R7 scene candidate)
Reusable source-only helper, not a standalone plugin. Call
ObjectReader.Summarize(scene) on the UI thread with a discovered ISceneV1.
Checks both capabilities before using new members. Counts stored ordinary
object instances and SObject path nodes, not expanded pieces or meshes.
