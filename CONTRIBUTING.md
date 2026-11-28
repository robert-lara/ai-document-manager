# Contributing to AI Document Manager

Thanks for helping. Small, focused pull requests are easiest to review.

## Set up

Requirements: .NET 10 SDK, Node 22 and Docker.

```bash
cp .env.example .env
docker compose -f docker-compose.dev.yml up -d
export Database__ConnectionString="Server=localhost;Database=AiDocumentManager;User Id=sa;Password=<your SQL_SA_PASSWORD>;TrustServerCertificate=True"
export Setup__AdminEmail="you@example.com"
dotnet run --project backend/src/AiDocumentManager.Api
cd frontend && npm install && npm start
```

Set `SQL_SA_PASSWORD` in `.env` first. Without SendGrid, the invitation link for the first administrator is printed in the log: open it to set your password. An Anthropic API key is optional.

## Build and test

```bash
export AI_DOCUMENT_MANAGER_TEST_SQLSERVER="Server=localhost;User Id=sa;Password=<your SQL_SA_PASSWORD>;TrustServerCertificate=True;Encrypt=False"
export AI_DOCUMENT_MANAGER_TEST_BLOB="UseDevelopmentStorage=true"
dotnet test backend
cd frontend && npm run build
```

The tests need the SQL Server and Azurite containers from the step above, and use a throwaway database and containers per test class. Both commands must pass before you open a pull request. CI runs the same commands.

To try your local changes in the full Docker setup, build the image under the published name, then start compose as usual (it uses the local image):

```bash
docker build -t ghcr.io/robert-lara/ai-document-manager:latest .
```

## Conventions

- Backend code follows [CLAUDE_BACKEND.md](CLAUDE_BACKEND.md) and frontend code follows [CLAUDE_FRONTEND.md](CLAUDE_FRONTEND.md).
- Every new backend rule needs a test in `backend/tests/AiDocumentManager.Api.Tests`, especially anything about permissions.
- Schema changes need an EF Core migration (see [CLAUDE.md](CLAUDE.md)).
- Never commit secrets, API keys, connection strings, `.env` files or the `keys` folder.

## Pull requests

- Describe what changed and why.
- Keep unrelated changes in separate pull requests.
- Security problems must be reported privately, not as pull requests. See [SECURITY.md](SECURITY.md).

By contributing you agree that your work is released under the [MIT License](LICENSE).
