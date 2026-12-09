# Width and camber reader (R6 scene candidate)
Reusable source-only helper, not a standalone plugin. Call
WidthCamberReader.Summarize(scene) on the UI thread with a discovered ISceneV1.
Checks capability bit 128 before using new members. Reads configured width
multipliers and camber angles, not resolved or rendered road geometry.
