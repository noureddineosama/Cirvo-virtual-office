# Spike List

Time-boxed experiments that de-risk a phase. A spike ends with a written **go / no-go** in the linked ADR. Keep this list visible: an open spike blocks the phase that depends on it.

| # | Spike | Phase | Time-box | Question | Pass criteria | Fallback | Status |
|---|---|---|---|---|---|---|---|
| S-01 | Wolverine on .NET 11 | P1 | 2 days | Does WolverineFx 7.x target .NET 11 and work with EF Core 11 + Npgsql, and under PgBouncer transaction mode? | Sample command publishes inside the same transaction; consumer runs idempotently; survives restart | Custom `outbox_messages`/`inbox_messages` behind `IIntegrationEventPublisher` (ADR-006) | Open |
| S-02 | RLS + PgBouncer | P1 | 2 days | Does `set_config('app.tenant_id', id, true)` per transaction stay isolated through PgBouncer (port 6432) under concurrent tenants A/B? | Zero context bleed; no tenant set returns zero rows; `cirvo_app` cannot bypass | Reduce pool mode or per-connection reset | Open |
| S-03 | LiveKit Egress topology | P9 | 3 days | Egress to object storage for long (2h+) sessions; webhook reliability | 2-hour recording finalizes and uploads; webhook replay is idempotent | Composite vs track egress adjustments | Open |
| S-04 | Drive resumable upload at scale | P10 | 3 days | Throughput, quotas and resume after failure with many parallel uploads | No duplicates under duplicate triggers, 429, 403 quota, 401 revoked, dropped network | Queue throttling per org | Open |
| S-05 | World-server tick budget | P8 | 3 days | Tick duration and fan-out at target concurrency per shard | p95 tick under budget at the interim concurrency target | Lower tick rate; area-of-interest tuning; more shards | Open |
| S-06 | Aspire AppHost on .NET 11 | P8 | 1 day | Are Aspire packages available for .NET 11 and worth adding once there are 2+ .NET hosts? | AppHost starts API + Worker + World Server with the compose stack | Stay on docker-compose (ADR-012) | Deferred |
| S-07 | NBomber licence | before P8 | 0.5 day | Does the licence permit our organizational use? | Written confirmation | k6 (ADR-013) | Open |

## Rules
- A spike's code is thrown away or promoted deliberately; never merged by accident.
- Record results, versions tested and the decision in the ADR, then set Status to **Done (go)** or **Done (fallback)**.
