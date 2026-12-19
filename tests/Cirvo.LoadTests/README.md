# Cirvo.LoadTests

Performance test host described in `Docs/BACKEND_ROADMAP.md` §11.1 (smoke, load, stress, spike, soak, capacity, noisy-neighbour).

- Runs only against a production-like **staging** stack — never production.
- Scenarios are added by the phase that owns the hot path (auth P2, attendance P6, world server P8, reports P7, uploads P10).
- Runner choice (NBomber vs k6) is gated on the NBomber licence check — see `Docs/adr/ADR-013-load-test-runner.md`.
