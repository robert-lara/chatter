# Contributing

Thanks for helping. Small, focused pull requests are easiest to review.

## Before you start

For anything larger than a bug fix, open an issue first so we can agree on the approach.

## Setup

- Backend (.NET 10): `cd backend && dotnet build Chatter.sln`. Tests need SQL Server: `docker compose -f docker-compose.dev.yml up -d` starts one. Set `CHATTER_TEST_SQL` to a connection string for it (each test creates and drops its own database), then `dotnet test`.
- Frontend (Angular): `cd frontend && npm ci && npm start`. Run `npm test` for unit tests and `npm run e2e` for the browser test (it also needs `CHATTER_TEST_SQL`).
- Set `Providers__UseMocks=true` to run without Anthropic or SendGrid keys.

## Code style

Follow `docs/BACKEND_GUIDE.md` and `docs/FRONTEND_GUIDE.md`. The main points: onion architecture, commands and queries kept separate, one type per file.

## Pull requests

- Add or update tests for the behaviour you change.
- CI must pass: `backend`, `frontend`, `e2e` and `image`.
- Never include secrets, real emails or personal data in code, tests or logs.

By contributing you agree that your work is released under the MIT license.
