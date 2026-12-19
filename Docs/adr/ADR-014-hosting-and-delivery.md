# ADR-014: Hosting, environments and delivery

- **Status:** Proposed
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
Environments dev / staging / prod are required, with no secrets in the repository. The cloud, region and data-protection constraints are open (Docs/compliance-and-hosting.md).

## Decision
GitHub Actions builds one immutable chiseled container image per commit (SBOM + provenance, Trivy gate) pushed to GHCR, and promotes it dev -> staging -> prod through GitHub Environments with required reviewers. Cloud credentials use OIDC (no long-lived keys); application secrets come from the cloud secret manager. Database migrations are idempotent SQL bundles run by a pre-deploy job as the owner role - never on application startup in production - using expand/contract. Infrastructure as code (Terraform) arrives in Phase 14.

## Consequences
Reproducible, auditable releases. The deploy job bodies in `.github/workflows/cd.yml` are skeletons until a hosting platform is chosen.
