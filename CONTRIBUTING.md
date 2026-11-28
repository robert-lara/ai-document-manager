# Contributing to DocuVault

Thanks for helping. Small, focused pull requests are easiest to review.

## Set up

Requirements: .NET 10 SDK and Node 22.

```bash
dotnet user-secrets set "Bootstrap:Email" "you@example.com" --project backend/src/DocuVault.Api
dotnet user-secrets set "Bootstrap:Password" "a-long-password-of-12-plus-chars" --project backend/src/DocuVault.Api
dotnet run --project backend/src/DocuVault.Api
cd frontend && npm install && npm start
```

An Anthropic API key is optional. Without it the app still runs, but the AI features are disabled.

## Build and test

```bash
dotnet test backend
cd frontend && npm run build
```

Both must pass before you open a pull request. CI runs the same commands.

## Conventions

- Backend code follows [CLAUDE_BACKEND.md](CLAUDE_BACKEND.md) and frontend code follows [CLAUDE_FRONTEND.md](CLAUDE_FRONTEND.md).
- Every new backend rule needs a test in `backend/tests/DocuVault.Api.Tests`, especially anything about permissions.
- Schema changes need an EF Core migration (see [CLAUDE.md](CLAUDE.md)).
- Never commit secrets, API keys, `.env` files or the `App_Data` folder.

## Pull requests

- Describe what changed and why.
- Keep unrelated changes in separate pull requests.
- Security problems must be reported privately, not as pull requests. See [SECURITY.md](SECURITY.md).

By contributing you agree that your work is released under the [MIT License](LICENSE).
