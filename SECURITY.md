# Security policy

## Reporting a vulnerability

Please do not open a public issue for a security problem.
Use GitHub's private reporting instead: on the repository page choose **Security**, then **Report a vulnerability**.

Include what you found, how to reproduce it, and which version you used. We aim to reply within a few days.

## Supported versions

Only the latest release receives security fixes.

## For people running Chatter

- Keep your `.env` file private and never commit it.
- Run it behind HTTPS (the included `docker-compose.yml` does this with Caddy).
- Set `Security__TrustForwardedHeaders=true` only when a reverse proxy is the sole way to reach the app.
- Update regularly: `docker compose pull && docker compose up -d`.
