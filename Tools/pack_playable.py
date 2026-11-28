#!/usr/bin/env python3
"""
Pack a Unity WebGL build (made with the PlayableAd template) into ONE self-contained
HTML file, which is what most playable-ad networks require.

    python Tools/pack_playable.py Builds/WebGL                 # -> Builds/playable.html
    python Tools/pack_playable.py Builds/WebGL --mraid         # adds <script src="mraid.js">
    python Tools/pack_playable.py Builds/WebGL -o out.html --limit-mb 5

How it works: the loader script is inlined, and the .data / .framework.js / .wasm files are
embedded as base64 and turned into blob: URLs at runtime. The template's paUrl() helper
picks those up, so Unity's loader needs no changes. Build compression must be Disabled
(Snowball Rush > Apply Playable Player Settings does this).
"""
import argparse
import base64
import json
import re
import sys
from pathlib import Path

MIME = {".wasm": "application/wasm", ".js": "application/javascript", ".data": "application/octet-stream"}


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("build_dir", type=Path, help="Folder containing index.html and Build/")
    ap.add_argument("-o", "--out", type=Path, help="Output HTML (default: <build_dir>/../playable.html)")
    ap.add_argument("--mraid", action="store_true", help="Insert <script src=\"mraid.js\"> for MRAID networks")
    ap.add_argument("--limit-mb", type=float, default=5.0, help="Warn when the output is larger than this")
    args = ap.parse_args()

    index_path = args.build_dir / "index.html"
    build = args.build_dir / "Build"
    if not index_path.is_file() or not build.is_dir():
        print(f"error: {args.build_dir} does not look like a WebGL build (need index.html and Build/)", file=sys.stderr)
        return 1

    files = sorted(p for p in build.iterdir() if p.is_file())
    if any(p.suffix in (".gz", ".br", ".unityweb") for p in files):
        print("error: build is compressed. Set WebGL compression to Disabled and rebuild.", file=sys.stderr)
        return 1

    loader = next((p for p in files if p.name.endswith(".loader.js")), None)
    if loader is None:
        print("error: no *.loader.js in Build/", file=sys.stderr)
        return 1

    html = index_path.read_text(encoding="utf-8")

    # 1) Embed every other build file as base64 -> blob URL.
    entries = []
    for p in files:
        if p == loader:
            continue
        mime = MIME.get(p.suffix, "application/octet-stream")
        b64 = base64.b64encode(p.read_bytes()).decode("ascii")
        entries.append(f'A[{json.dumps("Build/" + p.name)}]=u({json.dumps(mime)},"{b64}");')
        print(f"  embedded {p.name:40s} {p.stat().st_size / 1048576:6.2f} MB")

    assets_js = (
        "<script>(function(){var A=window.__PA_ASSETS={};"
        "function u(m,b){var s=atob(b),n=s.length,a=new Uint8Array(n);for(var i=0;i<n;i++)a[i]=s.charCodeAt(i);"
        "return URL.createObjectURL(new Blob([a],{type:m}));}"
        + "".join(entries)
        + "})();</script>"
    )
    if "<!-- PA_ASSETS -->" not in html:
        print("error: index.html has no <!-- PA_ASSETS --> marker. Was it built with the PlayableAd template?", file=sys.stderr)
        return 1
    html = html.replace("<!-- PA_ASSETS -->", assets_js, 1)

    # 2) Inline the loader script.
    loader_js = loader.read_text(encoding="utf-8").replace("</script", "<\\/script")
    pattern = re.compile(r'<script src="Build/' + re.escape(loader.name) + r'"></script>')
    if not pattern.search(html):
        print("error: could not find the loader <script> tag in index.html", file=sys.stderr)
        return 1
    html = pattern.sub(lambda _: "<script>" + loader_js + "</script>", html, count=1)

    # 3) Optional MRAID include.
    html = html.replace("<!-- PA_MRAID -->", '<script src="mraid.js"></script>' if args.mraid else "", 1)

    out = args.out or args.build_dir.parent / "playable.html"
    out.write_text(html, encoding="utf-8")
    size_mb = out.stat().st_size / 1048576
    print(f"\nwrote {out}  ({size_mb:.2f} MB)")
    if size_mb > args.limit_mb:
        print(f"warning: larger than {args.limit_mb} MB, the usual network limit. See README > Size budget.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
