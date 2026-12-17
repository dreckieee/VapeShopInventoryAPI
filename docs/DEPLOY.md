# Deployment and configuration

Read before any deploy or config change.

## Configuration

- Local file-based resources (e.g. the SQLite database) use an absolute path in production through an environment-specific override (`appsettings.Production.json`); `appsettings.json` keeps the relative path for local development. This avoids a mismatch between the folder where migrations run and the folder where the service runs.
- This is for local resource paths only, not secrets. Real secrets (signing keys, passwords, API keys) never go in a committed appsettings file; they come from environment variables.
- Confirm `ASPNETCORE_ENVIRONMENT=Production` is set in the systemd service. If it is unset, the app silently falls back to development config with no error.
- A value with one correct answer for every environment (e.g. `Jwt:Issuer`, `Jwt:Audience`) is committed in `appsettings.json`. A value that varies per environment or is secret (`Jwt__SigningKey`, `Auth__OwnerUsername`, `Auth__OwnerPassword`) comes from outside.
- Secrets go into the systemd unit through an editor, never typed as a shell command (shell history keeps them).

## Deploy flow

1. On the server, `git status` in the source folder: a clean tree proves no hand-edited file blocks the pull.
2. `git pull`.
3. If the release includes a schema change: `ASPNETCORE_ENVIRONMENT=Production dotnet ef database update` from the `.Api` source folder, BEFORE publishing.
4. `dotnet publish -c Release -o /var/www/vapeshop-api`.
5. `systemctl restart vapeshop-api`, then check the service status and logs.

- Transitive migration rule: before treating two features as independently deployable, check whether either one's code references a table the other's migration creates. A feature with no migration of its own can still depend on another feature's migration.
- Deploy finished, tested work on its own; change one variable per release.

## Auth deploy (not yet done)

- Never deploy auth piecemeal: the startup seeder and the settings check crash the app without the `AddUser` migration and the settings, and the role attributes plus the fallback policy return 401 on every endpoint except login and the catalog.
- Order: HTTPS on the server first (domain, certificate, proxy; the rate limiter needs forwarded-address handling behind the proxy), then the `AddUser` migration, then the Owner settings and a production-only signing key in the systemd unit, then deploy, then publish the URL.
- The Owner settings can be removed after the first start (the seeder only runs on an empty Users table).
