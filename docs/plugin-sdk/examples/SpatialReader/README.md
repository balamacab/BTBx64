# Spatial reader (R17 candidate)

Source-only helper, not a standalone plugin. Discovers optional ISpatialSceneV1 on the existing scene service. Returns whether a downward ray hits a free logical terrain triangle. Does not query road-linked or rendered geometry. Call on the UI thread; bounded capture and linear scan, not an interactive performance guarantee. Compatible candidate runtime required; Windows acceptance pending.
