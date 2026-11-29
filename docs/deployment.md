# Deploying Chatter

Chatter ships as one Docker image, `ghcr.io/robert-lara/chatter`: the API serves the compiled Angular app, so there is a single container to run. It listens on port 8080. `GET /api/health/live` says the app is running and `GET /api/health/ready` says the database answers (503 if not).

## Easiest: Docker Compose on any server

1. Put `docker-compose.yml`, `Caddyfile` and `.env.example` in a folder. Copy `.env.example` to `.env` and fill it in (see the [README](../README.md#run-it-with-docker-compose)).
2. Run `docker compose up -d`. It downloads the published image.
3. Open the invitation email sent to `ADMIN_EMAIL` and choose your password.

Compose needs version 2.20 or newer (`docker compose version`).

The compose file starts up to three containers. `chatter` is the app. `caddy` is the web server in front of it: it gets and renews the HTTPS certificate for your domain and passes traffic on. `sql` is a SQL Server for Chatter, started only while `COMPOSE_PROFILES=bundled-db` is set in `.env`. Point your domain's DNS at the server and open ports 80 and 443.

## Deploy to Azure button

The README's "Deploy to Azure" button opens the Azure portal with `deploy/azure/azuredeploy.json`. It asks for your database connection string, the Anthropic key, the SendGrid key and sender, and the admin email. It creates a Container Apps environment and a container app running the published image (one replica, port 8080, HTTPS from Azure, secrets stored as Container Apps secrets). It does not create a database or a volume: sign-in keys live in the container, so people sign in again after a restart or update. The app's public address is worked out automatically, so email links work.

You need a SQL Server database first. The cheapest option is an Azure SQL Database on the free or serverless tier. Use its ADO.NET connection string and put your password in it.

## Azure Container Apps or App Service for Containers by hand

1. Use the image `ghcr.io/robert-lara/chatter:latest`. To pin a release, use its version tag, for example `ghcr.io/robert-lara/chatter:1.0.0`.
2. Set these environment variables (store the keys as secrets):
   - `ConnectionStrings__Chatter`
   - `App__PublicUrl`: the app's address, for example `https://chat.example.com`
   - `App__AdminEmail`: your email address
   - `Anthropic__ApiKey`
   - `SendGrid__ApiKey` and `SendGrid__FromEmail`
   - `Security__TrustForwardedHeaders=true` (these platforms put a proxy in front of the app)
   - `AllowedHosts` set to your host name, if you want the app to refuse other host names
3. These platforms already provide HTTPS, so you do not need Caddy.
4. Mount a small volume at `/keys` so people stay signed in across restarts. Azure Files is fine because the folder only holds a few small files.
5. Run one replica. Rate limits are kept per container.

Never expose port 8080 directly to the internet with `Security__TrustForwardedHeaders=true`: the app would trust `X-Forwarded-*` headers from anyone.

## The published image

Every push to `main` publishes `ghcr.io/robert-lara/chatter:latest` (GitHub Actions, `.github/workflows/publish.yml`). A tag like `v1.2.0` also publishes `:1.2.0`. Every image also gets a `sha-…` tag for the exact commit.

To build the image yourself:

```bash
docker build -t chatter .
```

## Notes

- The sign-in keys in the `keys` volume are not encrypted. Anyone who can read that volume could forge sign-in cookies, so restrict access to it.
- If the `keys` volume is lost, everyone is signed out and unused email links stop working. Nothing else is lost.
- The first administrator is invited by email. If the email is lost or the link expires, restart the app: while no user exists, every start sends a new invitation.
- Mock email (`Providers__UseMocks=true`) prints invitation links in the log. Use it for development only.

## Operating it

- **Backups**: back up the database. With the bundled database that is the `sql-data` Docker volume. With Azure SQL, use its built-in backups.
- **Upgrades**: pull the newer image (`docker compose pull`, then `docker compose up -d`, or point your cloud app at the new tag). Database migrations run automatically on start.
- **Missing settings**: the app refuses to start and the log names the missing variables (`docker compose logs chatter`).
- **Locked out**: five wrong passwords lock an account for 15 minutes. If every administrator is lost, fix it in SQL: set `LockoutEnd = NULL` on the account in `AspNetUsers`, and add a row to `AspNetUserRoles` linking it to the `Admin` role in `AspNetRoles`.
