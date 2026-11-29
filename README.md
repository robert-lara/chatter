# Chatter

A self-hosted AI chat app. Administrators invite people by email, and everyone chats with Claude through flows you design in a visual editor.

## Run it on your own server

You need a Linux server (any small cloud server works), a domain name pointing at it, and Docker installed.
You also need an [Anthropic API key](https://console.anthropic.com) and a [SendGrid](https://sendgrid.com) account with a verified sender address (it sends invitations and password resets).

1. Get the two files `docker-compose.yml` and `.env.example` from this repository into a folder on the server.
2. Rename `.env.example` to `.env` and fill in every value marked REQUIRED. For the database password, make up a long one.
3. Start it:

   ```bash
   docker compose up -d
   ```

4. Wait a minute. The administrator email you set receives an invitation. Open the link and choose a password.

HTTPS certificates are obtained automatically by Caddy. Ports 80 and 443 must be open to the internet.

Updating: `docker compose pull && docker compose up -d`.

Backups: your data lives in the Docker volumes `sql-data` (database) and `keys` (sign-in keys). Back up `sql-data` regularly.

If something does not start, `docker compose logs app` shows why. A missing required setting is named in the message.

## Trying it without keys

Set `Providers__UseMocks=true` in `.env`. Replies are fake and emails are printed in the log (`docker compose logs app`). Do not use this on a real server: anyone with log access can read the sign-in links.

## Security notes

- Everything requires sign-in. There is no public sign-up; administrators invite people.
- `Security__RequireTwoFactor=true` forces everyone to use an authenticator app.
- `docker-compose.yml` sets `Security__TrustForwardedHeaders=true` because Caddy is the only way in. Do not copy that setting to a setup where the app is reachable directly.

## Developing

- Backend: `backend/` (.NET 10). Tests need SQL Server; set `CHATTER_TEST_SQL` to a connection string and run `dotnet test`.
- Frontend: `frontend/` (Angular). `npm ci`, `npm start`, `npm test`.
- Architecture notes: `docs/BACKEND_GUIDE.md` and `docs/FRONTEND_GUIDE.md`.
