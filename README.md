# DocuVault

Upload, organise and full-text search documents (PDF, DOC, DOCX, MD, TXT, JSON, CSV), and ask an AI assistant questions about them. Documents are never edited.

- Angular front end, .NET 10 Web API, SQLite full-text search (FTS5).
- Claude (through the Microsoft Agent Framework) answers questions with cited sources, summarises uploads, files them into folders and reads scanned PDFs. All of it is optional: without an Anthropic API key the app still stores and searches documents.
- Sign-in, invitations and per-document permissions are built in.

## Who can do what

| Role | Own documents | Other people's documents | People |
| --- | --- | --- | --- |
| User | Upload, organise, search, read, delete | Only what a System Admin shared with them | None |
| Admin | Same as User | Read and search everything. Cannot delete or change permissions | Invite Users, view people |
| System Admin | Same as User | Read and search everything, and set permissions for any document | Invite anyone, change roles, deactivate accounts |

Each document can be shared with individual people using three independent permissions:

- **View**: the document appears in their "Shared with me" list.
- **Read**: they can open and download it, find it in search, and the AI assistant can read it for them.
- **Delete**: they can delete it.

Owners always have every permission. Users who cannot see a document get a 404, so its existence is not revealed.

## Run it locally

Requirements: .NET 10 SDK and Node 22.

```bash
dotnet user-secrets set "Bootstrap:Email" "you@example.com" --project backend/src/DocuVault.Api
dotnet user-secrets set "Bootstrap:Password" "a-long-password-of-12-plus-chars" --project backend/src/DocuVault.Api
dotnet user-secrets set "Anthropic:ApiKey" "<optional key>" --project backend/src/DocuVault.Api
dotnet run --project backend/src/DocuVault.Api
cd frontend && npm start
```

The first start creates a System Admin from the `Bootstrap` settings. Sign in with it, then invite everyone else from Admin → People: the app shows a one-time link to send them.

## Run it in Docker

```bash
cp .env.example .env
docker compose up --build
```

Edit `.env` first and set `BOOTSTRAP_EMAIL` and `BOOTSTRAP_PASSWORD`. To email invitations, also set `SENDGRID_API_KEY`, `SENDGRID_FROM_EMAIL` (a sender verified in SendGrid) and `PUBLIC_BASE_URL`. The app is then on http://localhost:8080. Data lives in the `docuvault-data` volume.

For anything other than local use, serve it over HTTPS and set `REQUIRE_SECURE_COOKIES=true`.

## Deploy to production

See [docs/deployment.md](docs/deployment.md): building the image, pushing it to Azure Container Registry, configuration reference, and the limits of the SQLite storage.

## Security model

- Cookie sessions (HttpOnly, SameSite=Strict, Secure outside development). Every API write must carry an `X-Requested-With` header, which cross-site requests cannot send.
- Passwords are hashed with ASP.NET Core Identity's hasher. Sign-in and invitation endpoints are rate limited per IP address.
- Invitation links are single-use, expire after 7 days and are stored only as hashes.
- Role changes and deactivation take effect on the next request, not at next sign-in.
- The AI assistant reads documents through the same permission checks as the user asking, so it can only use what that person is allowed to read.
- Uploaded document text is treated as untrusted data in every AI prompt.
- Security headers (CSP, nosniff, frame denial, no-referrer) are sent on every response.

Known limits: invitation emails need SendGrid (otherwise links are copied by hand), no password reset, no multi-factor sign-in and no audit log. See the deployment guide for storage and scaling limits.

## Tests

```bash
dotnet test backend
cd frontend && npm run build
```

## Contributing and security

See [CONTRIBUTING.md](CONTRIBUTING.md). Report vulnerabilities privately as described in [SECURITY.md](SECURITY.md). This project follows the [Code of Conduct](CODE_OF_CONDUCT.md).

## License

[MIT](LICENSE)

## Configuration

| Setting | Purpose |
| --- | --- |
| `Bootstrap:Email`, `Bootstrap:Password`, `Bootstrap:DisplayName` | Creates the first System Admin when no users exist |
| `Anthropic:ApiKey` or `ANTHROPIC_API_KEY` | Enables the AI features |
| `SendGrid:ApiKey` or `SENDGRID_API_KEY`, `SendGrid:FromEmail`, `SendGrid:FromName`, `SendGrid:PublicBaseUrl` | Emails invitation links through SendGrid. All of ApiKey, FromEmail and PublicBaseUrl (the site's public address, for example `https://docuvault.example.com`) are needed. Without them the app shows the link to copy by hand |
| `Anthropic:AssistantModel`, `Anthropic:LightweightModel` | Model names (defaults `claude-sonnet-5-5`, `claude-haiku-5-5`) |
| `DataDirectory` | Where the database, uploads and session keys are stored (`App_Data` locally, `/data` in Docker) |
| `Security:RequireSecureCookies` | `true` by default outside development |
| `Security:LoginAttemptsPerMinute` | Sign-in rate limit per IP address (default 10) |
| `AllowedHosts` | Restrict accepted host names, for example `docuvault.example.com` |

