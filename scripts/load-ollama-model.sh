#!/usr/bin/env bash
# =============================================================================
# Первичная загрузка LLM-модели в Ollama.
# Цель: Qwen2.5 7B Instruct, квантование q4 (GGUF внутри Ollama).
#
# Точный тег q4_K_M в официальной библиотеке ollama/qwen2.5 отсутствует;
# выбран ближайший доступный q4-тег "qwen2.5:7b-instruct-q4_0"
# (обоснование и дата проверки — docs/DECISIONS.md D-008).
#
# Запуск против контейнера из docker-compose.yml (по умолчанию) или локального
# Ollama на хосте (OLLAMA_HOST=http://localhost:11434 ./scripts/load-ollama-model.sh).
# Скрипт идемпотентен: если модель уже есть — повторная загрузка пропускается.
# НЕ является шагом CI (unit/integration тесты модель не требуют).
# =============================================================================
set -euo pipefail

# Ближайший доступный официальный тег 7B instruct q4 (проверено по ollama.com/library/qwen2.5/tags).
MODEL="${OLLAMA_MODEL:-qwen2.5:7b-instruct-q4_0}"
COMPOSE_SERVICE="${OLLAMA_COMPOSE_SERVICE:-ollama}"
HOST_URL="${OLLAMA_HOST:-}"

log() { printf '[load-ollama-model] %s\n' "$*"; }

if [ -n "$HOST_URL" ]; then
  log "Using Ollama at $HOST_URL"
  if curl -fsS "$HOST_URL/api/tags" | grep -q "\"name\":\"$MODEL\""; then
    log "Model '$MODEL' already present, skipping pull."
    exit 0
  fi
  log "Pulling '$MODEL' (this downloads several GB, one-time)..."
  curl -fsS "$HOST_URL/api/pull" -d "{\"name\": \"$MODEL\", \"stream\": false}" >/dev/null
else
  cd "$(dirname "$0")/.."
  log "Using 'docker compose exec $COMPOSE_SERVICE ...'"
  if ! docker compose ps --format '{{.Name}}' 2>/dev/null | grep -q .; then
    log "Compose stack is not running. Start it first: docker compose up -d postgres ollama"
    exit 1
  fi
  if docker compose exec -T "$COMPOSE_SERVICE" ollama list 2>/dev/null | grep -q "$MODEL"; then
    log "Model '$MODEL' already present, skipping pull."
    exit 0
  fi
  log "Pulling '$MODEL' inside the ollama container (one-time, several GB)..."
  docker compose exec -T "$COMPOSE_SERVICE" ollama pull "$MODEL"
fi

# Прогрев: короткий запрос, чтобы модель была загружена в память до первых /health/ready.
log "Warming up model '$MODEL'..."
if [ -n "$HOST_URL" ]; then
  curl -fsS "$HOST_URL/api/generate" -d "{\"model\": \"$MODEL\", \"prompt\": \"ping\", \"stream\": false, \"options\": {\"num_predict\": 1}}" >/dev/null || \
    log "WARN: warm-up failed (model may load on first real request)."
else
  docker compose exec -T "$COMPOSE_SERVICE" ollama run "$MODEL" "ping" >/dev/null 2>&1 || \
    log "WARN: warm-up failed (model may load on first real request)."
fi

log "Done. Model: $MODEL"
