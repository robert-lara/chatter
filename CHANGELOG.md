# Changelog

## 1.0.0

First public release.

- Invitation-only accounts with administrator and user roles, password reset, lockout, and optional two-factor sign-in (authenticator app and recovery codes).
- Chats with Claude through flows built in a visual editor (input, output, prompt, run and condition steps), with optional chat memory.
- Per-user chat ownership, an audit log, rate limits, and a required-header check on all changes.
- Security headers with a strict content policy, secure cookies over HTTPS, request logs without secrets, and live and ready health checks.
- One Docker image (`ghcr.io/robert-lara/chatter`) and a `docker-compose.yml` with SQL Server and automatic HTTPS through Caddy. See the README to deploy.
