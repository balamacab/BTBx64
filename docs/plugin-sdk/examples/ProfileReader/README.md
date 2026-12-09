# Profile reader (R5 candidate)
Source-only helper, not a standalone plugin. Call ProfileReader.Summarize(scene)
on the UI thread using a discovered ISceneV1. Checks capability bit 64 before
entering the non-inlined reader. Counts configured native surface modifiers,
active shape points and active material spans. Raw profile coordinates are not
world positions, and material spans are not rendered triangle assignments.
