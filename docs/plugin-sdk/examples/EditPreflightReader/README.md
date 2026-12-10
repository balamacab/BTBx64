# Edit preflight reader (R18 candidate)

Source-only helper, not a standalone plugin. Discovers IEditPreflightSceneV1, observes one road by current native index, validates a proposed name and reports whether it would change. Call on the UI thread. The observation supersedes the previous shared service token; no write or undo is performed. Compatible candidate runtime required; Windows acceptance pending.
