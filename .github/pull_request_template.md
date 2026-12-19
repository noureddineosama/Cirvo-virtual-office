## What & why
<!-- One paragraph. Link the roadmap phase/task and any ADR. -->

## Type
<!-- Conventional Commit type: feat | fix | refactor | perf | test | docs | build | ci | chore -->

## Definition of Done (roadmap §15)
- [ ] Acceptance criteria met
- [ ] Unit + integration tests added/updated and passing
- [ ] **Security** tests: new endpoints registered in the authorization matrix
- [ ] **Tenant-isolation** tests: new tenant-owned entities/routes covered (query filter + RLS)
- [ ] Hot path? NBomber/k6 scenario added or updated
- [ ] Authorization, tenant scoping and validation tested (server-side)
- [ ] Logs / metrics / error codes in place; no PII or secrets in logs
- [ ] Docs, ADR or runbook updated if behaviour or decisions changed
- [ ] No secrets committed; no new High/Critical vulnerable packages
- [ ] Migrations are backwards compatible (expand/contract)
