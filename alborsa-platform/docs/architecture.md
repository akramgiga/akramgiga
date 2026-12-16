# Alborsa Platform Architecture

## Stack

- Backend: ASP.NET Core 10 Web API
- Architecture: Modular Monolith, one deployable process and one SQL Server database with module-owned schemas/tables
- Frontend: Flutter for Android, iOS and Web
- Database: SQL Server 2022 in development; managed SQL Server in production
- Edge: Nginx or managed load balancer with TLS

## Modules

- Identity: registration, login, refresh tokens, password reset, MFA, roles
- MarketData: instruments, latest quotes, candles, official/parallel sources and imports
- Portfolios: user holdings, valuation and history
- Alerts: price and percentage alerts with push/email delivery
- News: normalized external news ingestion and moderation
- Admin: audit log, data imports, user moderation, feature flags

## Security baseline

- Short-lived access tokens + rotating refresh tokens
- Password hashing through ASP.NET Core Identity-compatible password hasher
- Per-user authorization checks in the application layer
- Rate limiting on auth and public API routes
- Strict CORS allowlist; no wildcard credentials
- Security headers and production CSP at the reverse proxy
- Secrets only through environment/secret manager; never in Flutter assets
- Audit events for admin and sensitive user actions
- Database migrations reviewed and applied as a deployment step
- Structured logs with correlation IDs; no passwords, tokens or full PII

## Delivery phases

1. Foundation and secure API shell
2. Identity and account lifecycle
3. Market data and chart history
4. Portfolio, converter and alerts
5. News and admin console
6. Mobile/web polish, observability, backups and production rollout
