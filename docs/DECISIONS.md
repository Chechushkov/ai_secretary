# Decision Log (ADR-lite)

| ID | Date | Decision | Context / Rationale | Status |
|----|------|----------|---------------------|--------|
| D-001 | 2026-12-02 | Target framework net10.0 pinned in Directory.Build.props | Single TFM for all projects; deterministic builds required by CI | Accepted |
| D-002 | 2026-12-02 | Central Package Management (Directory.Packages.props), floating versions forbidden | Reproducible builds, supply-chain control; CI fails on missing pinned versions | Accepted |
| D-003 | 2026-12-02 | Layered solution skeleton: Domain -> AgentRuntime/Persistence/Connectors/Speech/Telegram -> Host | Domain must stay pure (no infra SDKs); enforced by ArchTests | Accepted |
| D-004 | 2026-12-02 | Secretary.Domain has zero dependencies on Microsoft.Agents.*, Microsoft.Extensions.AI.*, Telegram.Bot, Whisper.net, EF Core/Npgsql | Business rules must be testable and portable; enforced by tests/Secretary.Tests.Arch | Accepted |
| D-005 | 2026-12-02 | No external Security Department gate. Internal SECURITY-CHECKLIST + explicit risk acceptance by Product Owner | Process must not block MVP; residual risk owned by Product Owner. Technical security requirements remain mandatory | Accepted |
| D-006 | 2026-12-02 | Secrets only via .env (gitignored) / environment variables; .env.example is the only committed template | Prevent credential leakage into git history | Accepted |
