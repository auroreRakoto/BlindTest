"""
serveur.py
Serveur local pour le Blind Test Unity.
- /audio?url=URL&start=SEC  -> streame 30s d'audio MP3
- /thumbnail?url=URL        -> retourne la thumbnail YouTube en JPEG

Requirements:
    pip install flask yt-dlp
    ffmpeg doit etre installe et dans le PATH

Usage:
    double-cliquer sur serveur.py  OU  python serveur.py
"""

import os
import re
import subprocess
import tempfile
import threading
import json
from flask import Flask, request, send_file, jsonify

app = Flask(__name__)

CLIP_DURATION = 30      # secondes
AUDIO_FORMAT  = "webm"
YTDLP_PATH    = r"C:\Program Files\Virtual Desktop Streamer\yt-dlp.exe"

# Cache simple en memoire { url -> chemin fichier temp }
_audio_cache: dict[str, str] = {}
_cache_lock = threading.Lock()


# ── Helpers ───────────────────────────────────────────────────────────────────

def seconds_to_hhmmss(sec: int) -> str:
    h = sec // 3600
    m = (sec % 3600) // 60
    s = sec % 60
    return f"{h:02d}:{m:02d}:{s:02d}"


def get_audio_clip(url: str, start_sec: int) -> str:
    """
    Telecharge (ou recupere depuis le cache) un clip audio de CLIP_DURATION
    secondes a partir de start_sec.
    Retourne le chemin vers le fichier MP3 temporaire.
    """
    cache_key = f"{url}@{start_sec}"

    with _cache_lock:
        if cache_key in _audio_cache:
            path = _audio_cache[cache_key]
            if os.path.exists(path):
                return path
            del _audio_cache[cache_key]

    # Fichier temporaire (on le garde jusqu'a la fin du process)
    tmp = tempfile.NamedTemporaryFile(
        suffix=f".{AUDIO_FORMAT}", delete=False
    )
    tmp.close()
    out_path = tmp.name

    start_ts = seconds_to_hhmmss(start_sec)
    end_ts   = seconds_to_hhmmss(start_sec + CLIP_DURATION)

    cmd = [
        YTDLP_PATH,
        "--no-playlist",
        "--download-sections", f"*{start_ts}-{end_ts}",
        "-x",
        "--audio-format", "webm",
        "-f", "bestaudio[ext=webm]/bestaudio",
        "--audio-quality", "0",
        "--force-keyframes-at-cuts",
        "-o", out_path,
        url,
    ]

    result = subprocess.run(cmd, capture_output=True, text=True)
    if result.returncode != 0:
        print("=== ERREUR YT-DLP ===")
        print("STDOUT:", result.stdout)
        print("STDERR:", result.stderr)
        print("=====================")
        raise RuntimeError(result.stderr[-400:])

    # yt-dlp ajoute parfois .mp3.mp3, on cherche le bon fichier
    real_path = out_path
    if not os.path.exists(real_path):
        candidate = out_path + f".{AUDIO_FORMAT}"
        if os.path.exists(candidate):
            real_path = candidate
        else:
            raise FileNotFoundError(f"Fichier audio introuvable: {out_path}")

    with _cache_lock:
        _audio_cache[cache_key] = real_path

    return real_path


def get_thumbnail(url: str) -> str:
    """
    Recupere la thumbnail de la video YouTube.
    Retourne le chemin vers le fichier JPEG temporaire.
    """
    # Extraire l'ID YouTube
    match = re.search(r"(?:v=|youtu\.be/)([A-Za-z0-9_-]{11})", url)
    if not match:
        raise ValueError(f"Impossible d'extraire l'ID YouTube depuis: {url}")

    video_id = match.group(1)

    # Essaie les qualites dans l'ordre
    thumbnail_urls = [
        f"https://img.youtube.com/vi/{video_id}/maxresdefault.jpg",
        f"https://img.youtube.com/vi/{video_id}/hqdefault.jpg",
        f"https://img.youtube.com/vi/{video_id}/mqdefault.jpg",
        f"https://img.youtube.com/vi/{video_id}/default.jpg",
    ]

    import urllib.request
    for thumb_url in thumbnail_urls:
        try:
            tmp = tempfile.NamedTemporaryFile(suffix=".jpg", delete=False)
            tmp.close()
            urllib.request.urlretrieve(thumb_url, tmp.name)
            # Verifier que le fichier n'est pas vide
            if os.path.getsize(tmp.name) > 1000:
                return tmp.name
            os.unlink(tmp.name)
        except Exception:
            continue

    raise RuntimeError(f"Impossible de recuperer la thumbnail pour {url}")


# ── Routes ────────────────────────────────────────────────────────────────────

@app.route("/audio")
def audio():
    """
    GET /audio?url=URL_YOUTUBE&start=SECONDES
    Retourne un fichier MP3 de 30 secondes.
    """
    url   = request.args.get("url", "").strip()
    start = request.args.get("start", "0").strip()

    if not url:
        return jsonify({"error": "Parametre 'url' manquant"}), 400

    try:
        start_sec = int(float(start))
    except ValueError:
        return jsonify({"error": f"'start' invalide: {start}"}), 400

    try:
        path = get_audio_clip(url, start_sec)
        return send_file(path, mimetype="audio/mpeg")
    except Exception as e:
        return jsonify({"error": str(e)}), 500


@app.route("/thumbnail")
def thumbnail():
    """
    GET /thumbnail?url=URL_YOUTUBE
    Retourne une image JPEG (thumbnail YouTube).
    """
    url = request.args.get("url", "").strip()

    if not url:
        return jsonify({"error": "Parametre 'url' manquant"}), 400

    try:
        path = get_thumbnail(url)
        return send_file(path, mimetype="image/jpeg")
    except Exception as e:
        return jsonify({"error": str(e)}), 500


@app.route("/ping")
def ping():
    """Verifie que le serveur tourne."""
    return jsonify({"status": "ok"})


# ── Main ──────────────────────────────────────────────────────────────────────

if __name__ == "__main__":
    print("=" * 50)
    print("  Blind Test - Serveur local")
    print("  http://localhost:5000")
    print("  Ctrl+C pour arreter")
    print("=" * 50)
    app.run(host="127.0.0.1", port=5000, debug=False, threaded=True)
