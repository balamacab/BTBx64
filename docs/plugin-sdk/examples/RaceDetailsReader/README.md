# Race details reader (R12 scene candidate)
Source-only helper. Call RaceDetailsReader.Summarize(scene) on the UI thread
with a discovered ISceneV1. Checks capability flags before reading configured
gates, corridors and raw cached waypoint details. No AIW generation or validation.
