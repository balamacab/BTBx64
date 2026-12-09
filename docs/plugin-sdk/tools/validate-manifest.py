#!/usr/bin/env python3
"""Strict authoring linter; no BTB binaries or third-party Python packages."""
import json
import re
import sys
from pathlib import Path

RESERVED = set("rally-original import-stage generate-topography import-geotiff import-las generate-aerial generate-surface-mesh normalize-roadside external-terrain road-obstructions restore-visibility road-crown road-camber attach-terrain-nodes optimize-visibility".split())

def require(ok, message):
    if not ok:
        raise ValueError(message)

def pairs(items):
    result = {}
    for key, value in items:
        require(key not in result, "Duplicate JSON key: " + key)
        result[key] = value
    return result

def no_float(value):
    raise ValueError("Only signed 32-bit integers allowed: " + value)

def integer(value):
    n = int(value)
    require(-(2**31) <= n < 2**31, "Integer outside int32")
    return n

def text(value, limit, field, empty=False):
    require(isinstance(value, str), field + " must be a string")
    require(len(value.encode("utf-16-le")) // 2 <= limit and (empty or value.strip()), "Invalid " + field)
    require(not any(ord(c) < 32 for c in value), "Control character in " + field)

def label(value):
    text(value, 80, "menu label")
    require(value not in ("-", ".", "..") and not any(c in value for c in "&/\\|"), "Invalid menu label")

def validate(path, expected_id=None):
    raw = path.read_bytes()
    require(len(raw) <= 65536, "Manifest exceeds 64 KiB")
    obj = json.loads(raw.decode("utf-8-sig"), object_pairs_hook=pairs,
                     parse_int=integer, parse_float=no_float, parse_constant=no_float)
    require(isinstance(obj, dict), "Root must be an object")
    require(set(obj) == set("schemaVersion id name version author description apiVersion defaultEnabled menu".split()), "Incorrect root fields")
    for k in ("schemaVersion", "apiVersion"):
        require(type(obj[k]) is int and obj[k] == 1, k + " must be integer 1")
    require(isinstance(obj["id"], str) and re.fullmatch(r"[A-Za-z0-9._-]{1,128}", obj["id"]), "Invalid id")
    require(obj["id"].lower() not in RESERVED, "Reserved built-in ID")
    if expected_id is not None:
        require(obj["id"] == expected_id, "ID mismatch")
    for k, size in (("name",160),("version",64),("author",160),("description",1024)):
        text(obj[k], size, k)
    require(type(obj["defaultEnabled"]) is bool, "defaultEnabled must be boolean")
    menu = obj["menu"]
    require(isinstance(menu, dict) and set(menu) == set("path pathOrder section sectionOrder order separatorBeforeSection separatorBeforeMenu".split()), "Incorrect menu fields")
    text(menu["path"], 240, "path")
    parts = [p.strip() for p in menu["path"].split("/")]
    require(1 <= len(parts) <= 6 and parts[0].lower() != "plugins", "Invalid or reserved menu path")
    for part in parts:
        label(part)
    text(menu["section"], 80, "section", True)
    if menu["section"]:
        label(menu["section"])
    for k in ("pathOrder","sectionOrder","order"):
        require(type(menu[k]) is int, k + " must be integer")
    for k in ("separatorBeforeSection","separatorBeforeMenu"):
        require(type(menu[k]) is bool, k + " must be boolean")
    return obj

if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit("Usage: validate-manifest.py manifest.json [expected-plugin-id]")
    try:
        obj = validate(Path(sys.argv[1]), sys.argv[2] if len(sys.argv) > 2 else None)
        print("PASS", obj["id"], obj["menu"]["path"])
    except (ValueError, OSError, UnicodeError, RecursionError) as exc:
        sys.exit("Invalid manifest: " + str(exc))
