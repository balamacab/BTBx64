#!/usr/bin/env python3
import copy
import importlib.util
import json
from pathlib import Path
import tempfile

root = Path(__file__).resolve().parent.parent
spec = importlib.util.spec_from_file_location("manifest", root / "tools/validate-manifest.py")
mod = importlib.util.module_from_spec(spec)
spec.loader.exec_module(mod)
hello = root / "examples/Hello/ExampleVendor.BTB.HelloPlugin.json"
kml = root / "examples/KmlInspector/ExampleVendor.BTB.KmlInspectorPlugin.json"
base = mod.validate(hello, "examplevendor.hello")
mod.validate(kml, "examplevendor.kml-inspector")
print("PASS two example manifests")
with tempfile.TemporaryDirectory() as directory:
    p = Path(directory) / "test.json"
    def reject(text):
        p.write_text(text, encoding="utf-8")
        try:
            mod.validate(p)
        except ValueError:
            return
        raise AssertionError("Invalid manifest accepted")
    for key, value in [("schemaVersion", 2), ("apiVersion", True),
                       ("id", "import-stage"), ("defaultEnabled", 1),
                       ("name", ""), ("id", "bad id")]:
        bad = copy.deepcopy(base)
        bad[key] = value
        reject(json.dumps(bad))
    for value in ["Plugins/Bad", "Rally//Bad", "Rally/../Bad", "Rally/" + "x"*81]:
        bad = copy.deepcopy(base)
        bad["menu"]["path"] = value
        reject(json.dumps(bad))
    reject('{"id":"a","id":"b"}')
print("PASS eleven invalid manifest cases")
