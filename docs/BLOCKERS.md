# Blockers

Open blockers that stop or slow the current phase.

| ID | Date | Blocker | Impact | Owner | Mitigation / Next step | Status |
|----|------|---------|--------|-------|------------------------|--------|
| B-001 | 2026-12-02 | Google Calendar OAuth client not provisioned (no credentials) | Blocks Connectors.GoogleCalendar implementation (post-skeleton) | Product Owner | Create OAuth consent screen & service account; store in .env (never commit) | Open |
| B-002 | 2026-12-02 | Telegram bot token not issued | Blocks Secretary.Telegram wiring | Product Owner | Register bot via @BotFather; token to .env | Open |
| B-003 | 2026-12-02 | Whisper model file size vs. deployment image constraints | Speech latency/cost unknown | Tech lead | Benchmark small/base models before pinning | Open |

Closed blockers are moved to DECISIONS.md or removed after verification.
