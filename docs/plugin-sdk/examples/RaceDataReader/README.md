# Race data reader (R11 scene candidate)
Source-only helper. Call RaceDataReader.Summarize(scene) on the UI thread
with a discovered ISceneV1. Checks capabilities before reading detached
camera definitions, driveline paths and existing waypoint storage.
No regeneration, export or AIW validity guarantee.
