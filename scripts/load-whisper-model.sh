#!/usr/bin/env bash
# =============================================================================
# Загрузка GGUF-модели Whisper small q5_1 для Whisper.net (локальный стенд).
#
# Цель по задаче: whisper small / q5_2. Проверено (2026-12-02): в официальном
# репозитории ggerganov/whisper.cpp для small доступны q5_0/q5_1/q8_0, а q5_2
# отсутствует. Выбран ближайший — ggml-small-q5_1.bin (docs/DECISIONS.md D-009).
#
# ВАЖНО: скрипт НЕ является шагом CI. Unit/integration тесты не требуют ни эту
# модель, ни вообще наличие файлов Whisper (см. .github/workflows/ci.yml).
# =============================================================================
set -euo pipefail

REPO="ggerganov/whisper.cpp"
FILE="${WHISPER_FILE:-ggml-small-q5_1.bin}"
DEST_DIR="${WHISPER_MODEL_DIR:-models/whisper}"
URL="https://huggingface.co/${REPO}/resolve/main/${FILE}"

log() { printf '[load-whisper-model] %s\n' "$*"; }

cd "$(dirname "$0")/.."
mkdir -p "$DEST_DIR"

DEST="${DEST_DIR}/${FILE}"

if [ -s "$DEST" ]; then
  log "Model already exists at $DEST ($(du -h "$DEST" | cut -f1)), skipping download."
  exit 0
fi

log "Downloading $FILE (~199 MB) to $DEST ..."
if command -v curl >/dev/null 2>&1; then
  curl -fL --retry 3 --continue-at - "$URL" -o "${DEST}.part"
else
  wget -O "${DEST}.part" "$URL"
fi
mv "${DEST}.part" "$DEST"

log "Done. Set Speech:WhisperModelPath=$DEST in configuration if it differs."
