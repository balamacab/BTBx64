# Road control point reader (R4 candidate)
Reusable source-only helper, not a separately installable plugin. Call
ControlPointReader.Summarize(scene) with a discovered ISceneV1. Checks
capability 32 before calling a non-inlined method that uses additive members,
so earlier scene runtime candidates can return an unavailable message.
Road line mode is the native configured mode, not a guarantee of a particular
sampler algorithm. Bezier offsets are local XYZ metres relative to each node.
