"""
download_clips.py
Downloads a 20-second audio clip for every entry in music_restructured.json,
starting at the entry's startTime, using yt-dlp.

Requirements:
    pip install yt-dlp
    ffmpeg must be installed and on your PATH (needed for audio extraction + trimming)

Usage:
    python download_clips.py
    python download_clips.py --json path/to/other.json
    python download_clips.py --output ./clips --category Anime
"""

import json
import os
import re
import argparse
import subprocess
import sys

# ── Config ────────────────────────────────────────────────────────────────────
CLIP_DURATION = 30          # seconds to download
DEFAULT_JSON   = "music_restructured.json"
DEFAULT_OUTPUT = "clips"
AUDIO_FORMAT   = "mp3"
# ─────────────────────────────────────────────────────────────────────────────


def sanitize(name: str) -> str:
    """Strip characters that are unsafe in filenames."""
    return re.sub(r'[\\/*?:"<>|]', "", name).strip()


def seconds_to_hhmmss(seconds: int) -> str:
    """Convert integer seconds to HH:MM:SS string for yt-dlp."""
    h = seconds // 3600
    m = (seconds % 3600) // 60
    s = seconds % 60
    return f"{h:02d}:{m:02d}:{s:02d}"


def build_output_name(entry: dict) -> str:
    """
    Use audioFile if present (it already has a clean name from the Unity project),
    otherwise build one from source + musicName.
    """
    audio_file = (entry.get("audioFile") or "").strip()
    if audio_file:
        return audio_file

    source     = sanitize(entry.get("source", "Unknown"))
    music_name = sanitize(entry.get("musicName", "track"))
    return f"{source}_{music_name}".replace(" ", "")


def download_clip(entry: dict, output_dir: str) -> bool:
    """
    Run yt-dlp for a single entry. Returns True on success, False on failure.
    """
    url = (entry.get("links") or "").strip()
    if not url:
        print(f"  [SKIP] No URL — {entry.get('musicName', '?')}")
        return False

    start_raw = (entry.get("startTime") or "").strip()
    if not start_raw:
        print(f"  [SKIP] No startTime — {entry.get('musicName', '?')}")
        return False

    try:
        start_sec = int(float(start_raw))
    except ValueError:
        print(f"  [SKIP] Invalid startTime '{start_raw}' — {entry.get('musicName', '?')}")
        return False

    end_sec  = start_sec + CLIP_DURATION
    start_ts = seconds_to_hhmmss(start_sec)
    end_ts   = seconds_to_hhmmss(end_sec)
    out_name = build_output_name(entry)
    out_path = os.path.join(output_dir, out_name)   # yt-dlp appends the extension

    # Skip if already downloaded
    expected_file = f"{out_path}.{AUDIO_FORMAT}"
    if os.path.exists(expected_file):
        print(f"  [EXISTS] {os.path.basename(expected_file)}")
        return True

    cmd = [
        "yt-dlp",
        "--no-playlist",                          # never pull the whole playlist
        "--download-sections", f"*{start_ts}-{end_ts}",
        "-x",                                     # extract audio only
        "--audio-format", AUDIO_FORMAT,
        "--audio-quality", "0",                   # best quality
        "--force-keyframes-at-cuts",              # accurate cut points via ffmpeg
        "-o", f"{out_path}.%(ext)s",
        url,
    ]

    print(f"  [DL] {out_name}  ({start_ts} -> {end_ts})")
    result = subprocess.run(cmd, capture_output=True, text=True)

    if result.returncode != 0:
        print(f"  [ERROR] {result.stderr.strip()[-200:]}")
        return False

    return True


def main():
    parser = argparse.ArgumentParser(description="Download 20-second clips via yt-dlp")
    parser.add_argument("--json",     default=DEFAULT_JSON,   help="Path to music_restructured.json")
    parser.add_argument("--output",   default=DEFAULT_OUTPUT, help="Output directory for clips")
    parser.add_argument("--category", default=None,           help="Filter by category (e.g. Music, Anime)")
    parser.add_argument("--source",   default=None,           help="Filter by source/artist (e.g. ArianaGrande)")
    parser.add_argument("--dry-run",  action="store_true",    help="Print commands without downloading")
    args = parser.parse_args()

    # ── Load JSON ──────────────────────────────────────────────────────────────
    if not os.path.exists(args.json):
        print(f"ERROR: JSON file not found: {args.json}")
        sys.exit(1)

    with open(args.json, encoding="utf-8") as f:
        data = json.load(f)

    entries = data.get("entries", [])

    # ── Filter ─────────────────────────────────────────────────────────────────
    if args.category:
        entries = [e for e in entries if (e.get("category") or "").lower() == args.category.lower()]
    if args.source:
        entries = [e for e in entries if (e.get("source") or "").lower() == args.source.lower()]

    if not entries:
        print("No entries matched the given filters.")
        sys.exit(0)

    print(f"Entries to process : {len(entries)}")
    print(f"Output directory   : {args.output}")
    print(f"Clip duration      : {CLIP_DURATION}s")
    print("-" * 50)

    # ── Create output dir ──────────────────────────────────────────────────────
    if not args.dry_run:
        os.makedirs(args.output, exist_ok=True)

    # ── Download ───────────────────────────────────────────────────────────────
    success, skipped, failed = 0, 0, 0

    for i, entry in enumerate(entries, 1):
        label = f"[{i}/{len(entries)}] {entry.get('source','?')} — {entry.get('musicName','?')}"
        print(label)

        if args.dry_run:
            start = int(float(entry.get("startTime") or 0))
            print(f"  [DRY-RUN] {build_output_name(entry)}  "
                  f"{seconds_to_hhmmss(start)} -> {seconds_to_hhmmss(start + CLIP_DURATION)}")
            continue

        url       = (entry.get("links") or "").strip()
        start_raw = (entry.get("startTime") or "").strip()
        if not url or not start_raw:
            skipped += 1
            continue

        ok = download_clip(entry, args.output)
        if ok:
            success += 1
        else:
            failed += 1

    # ── Summary ────────────────────────────────────────────────────────────────
    if not args.dry_run:
        print("-" * 50)
        print(f"Done.  success={success}  skipped={skipped}  failed={failed}")


if __name__ == "__main__":
    main()
