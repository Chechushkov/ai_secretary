# Internal Security Checklist (replaces external InfoSec approval gate)

Process: no separate Information Security department sign-off and no external approval loop.
Each release/feature passes this checklist internally; remaining risks are explicitly accepted
and signed by the Product Owner. Technical security requirements below are MANDATORY.

## Per-release checklist
- [ ] SEC-01 Secrets: no credentials in git, logs, or fixtures; only .env (gitignored) / env vars / secret store.
- [ ] SEC-02 Dependencies: all packages pinned via Directory.Packages.props; `dotnet list package --vulnerable` clean.
- [ ] SEC-03 Transport: all outbound calls (Google, Telegram) over TLS 1.2+.
- [ ] SEC-04 AuthN/AuthZ: OAuth scopes minimal (e.g., calendar read/write only as needed); bot access restricted by allowlist.
- [ ] SEC-05 Input validation: user/speech/telegram inputs validated at boundary; no injection sinks in Domain.
- [ ] SEC-06 Data retention: PII (calendar events, voice recordings) retention policy defined; deletion path implemented.
- [ ] SEC-07 Logging: no PII/tokens in logs; structured logging with redaction.
- [ ] SEC-08 Write operations: any connector write action requires explicit confirmation flow (MVP constraint).
- [ ] SEC-09 CI: build/test/arch tests green; analyzers enabled, warnings-as-errors policy reviewed.

## Sign-off
| Release | Date | Reviewer | Unmitigated risks accepted by (Product Owner) | Signature |
|---------|------|----------|-----------------------------------------------|-----------|
| skeleton (phase 0) | 2026-12-02 | Tech lead | R-004 | TBD |
