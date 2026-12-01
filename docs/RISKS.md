# Risk Register

| ID | Risk | Likelihood | Impact | Score | Mitigation | Residual-risk owner | Status |
|----|------|-----------|--------|-------|------------|---------------------|--------|
| R-001 | Domain layer polluted with infra SDK references | Medium | High | H | ArchTest in CI blocks merge on violation | Tech lead | Mitigated |
| R-002 | Floating package versions break reproducible builds | Low | High | M | CPM + pinned versions; CI restore from lock of props | Tech lead | Mitigated |
| R-003 | Secrets committed to repository | Medium | Critical | H | .gitignore covers .env; .env.example template only; checklist item SEC-01 | Product Owner | Mitigated |
| R-004 | No external security review gate; internal checklist may miss issues | Medium | High | H | SECURITY-CHECKLIST.md mandatory per release; Product Owner signs risk acceptance | Product Owner | Accepted (risk owned by Product Owner) |
| R-005 | Third-party API rate limits (Google/Telegram) degrade UX | Medium | Medium | M | Retry/backoff policies planned in connectors; quota monitoring | Tech lead | Open |
