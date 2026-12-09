# SDK development changelog

## 2026-12-09 — Scene API R2 candidate

- Public compile-only scene contract and additive service discovery.
- Native read-only project, road nodes, logical terrain, material references,
  blending and background plane snapshots (R1).
- R2 opt-in native spline segments and sampled XYZ coordinates.
- All 105 prior public scene declarations retained; 12 additive declarations.
  Host DLL unchanged from R1. Existing default capture unchanged.
- 48 spline fixture checks (24 each R19/R23), 42 prior R1 fixture regressions
  using original binaries, 28 installer checks, ABI checks passed. Source-only
  helper compiled and invoked against actual native fixtures.
- Native render mesh layout investigated; actual GPU buffer capture is not
  implemented or validated. Windows full-editor acceptance pending.
- No runtime release or proprietary binaries published in this documentation
  increment.

## 2026-12-09 — Initial plugin SDK

- API v1 source-only contract, JSON manifest schema, examples and build tools.
- Native menu/toolbar API validated in R6 host fixture.
- Future scene API design published separately.
