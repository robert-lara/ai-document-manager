# AI Document Manager

Upload, organise and full-text search documents (PDF, DOC, DOCX, MD, TXT, JSON, CSV), and ask an AI assistant questions about them. Documents are never edited.

- Angular front end and .NET 10 Web API in one Docker image, published as `ghcr.io/robert-lara/ai-document-manager`.
- You bring three services: an Azure SQL (or SQL Server) database, an Azure Blob Storage account and a SendGrid account. Documents go in Blob Storage, everything else in the database.
- Settings are environment variables. Nothing secret is written inside the container.
- Claude (through the Microsoft Agent Framework) answers questions with cited sources, summarises uploads, files them into folders and reads scanned PDFs. All of it is optional: without an Anthropic API key the app still stores and searches documents.
- Sign-in uses ASP.NET Core Identity, with email verification, invitations and per-document permissions.
- People can connect their own Claude (desktop app, claude.ai or Claude Code) to search, read and, if they allow it, save, move and delete their documents. See [Use with Claude](#use-with-claude).

## Deploy to Azure

[![Deploy to Azure](https://aka.ms/deploytoazurebutton)](https://portal.azure.com/#create/Microsoft.Template/uri/https%3A%2F%2Fraw.githubusercontent.com%2Frobert-lara%2Fai-document-manager%2Fmain%2Fdeploy%2Fazure%2Fazuredeploy.json)

You need an Azure account, and your SQL database, Blob Storage account and SendGrid account already made.

1. Click the "Deploy to Azure" button above.
2. Sign in to Azure in the browser if it asks.
3. Pick your subscription.
4. For the resource group, click "Create new" and type a name like `ai-document-manager`.
5. Pick a region near you.
6. Paste your database connection string.
7. Paste your Blob Storage connection string.
8. Paste your SendGrid API key.
9. Type your SendGrid sender email.
10. Type your own email as the admin email.
11. Click "Review + create", then "Create".
12. Wait a few minutes until Azure says the deployment is complete.
13. Open your email, click the invitation link and choose your password.

To find the app's address later, open the resource group in the Azure portal, click the container app and copy the "Application Url".

Azure creates only two things: the container app and the Container Apps environment it runs in. When Azure restarts or updates the app, everyone has to sign in again. Your documents and accounts are not affected.

## Run it with Docker Compose

You need Docker, a SQL database, a Blob Storage account and a SendGrid account with a verified sender address. Create those first: this app only connects to them.

1. On this GitHub page, click Code → Download ZIP and unzip it. You only need `docker-compose.yml`, `Caddyfile` and `.env.example`.
2. Copy `.env.example` to `.env`.
3. Fill in these values in `.env`:
   - `DATABASE_CONNECTION_STRING`: your SQL Server or Azure SQL connection string.
   - `BLOB_CONNECTION_STRING`: your Azure Blob Storage connection string.
   - `SENDGRID_API_KEY` and `SENDGRID_FROM_EMAIL`: your SendGrid key and verified sender address.
   - `ADMIN_EMAIL`: your own email address. You become the System Admin.
   - `DOMAIN`: the address people will use, for example `docs.example.com`. Leave `localhost` to try it on your own computer.
4. Start it. Docker downloads the published image, so nothing is built on your computer:
   ```bash
   docker compose up -d
   ```
5. Open your email and find the invitation from AI Document Manager.
6. Click the link, then choose your name and password. You are now signed in as the System Admin.

To update later, run `docker compose pull` and then `docker compose up -d`.

After that, invite people from Admin → People as User, Admin or System Admin. Invitation emails go out through SendGrid, and accepting one also verifies that person's address.

No email? Check your spam folder, then restart the app: while no administrator exists, every start sends a new invitation and the old link stops working.

### Sign-in keys and restarts

ASP.NET Core keeps its sign-in keys in the `keys` volume that the compose file creates. As long as that volume exists, people stay signed in across restarts. If you delete it, everyone has to sign in again. Run only one copy of the container: a second copy would need to share the same volume.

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

## Use with Claude

Each person can connect their own Claude to the app. Claude then works as that person and only sees documents they can see.

Before anyone connects:

1. The app must be reachable on the internet over HTTPS. The Claude desktop app and claude.ai connect from Anthropic's servers, not from the person's computer.
2. The app must know its exact public address. With Docker Compose, set `DOMAIN` in `.env` (for example `docs.example.com`). Anywhere else, set `App__PublicUrl` (for example `https://docs.example.com`).
3. If a firewall sits in front of the app, allow Anthropic's addresses `160.79.104.0/21`.

The app's Claude address is your app address plus `/mcp`, for example `https://docs.example.com/mcp`.

### Claude desktop app and claude.ai

1. Go to claude.ai → Customize → Connectors.
2. Click Add, then Add custom connector.
3. Type a name, such as `AI Document Manager`, and paste the `/mcp` address.
4. Leave the sign-in settings as Claude detects them ("Use Claude's published identity").
5. Click Add, then Connect.
6. Sign in to AI Document Manager in the window that opens.
7. Choose "Read your documents" or "Read and change your documents", then click Allow.

The connector also appears in the Claude desktop app and on mobile. On Team and Enterprise plans an Owner adds it under Organization settings → Connectors, and each member then clicks Connect.

### Claude Code

1. Run:
   ```bash
   claude mcp add --transport http ai-documents https://docs.example.com/mcp
   ```
2. Start Claude Code and type `/mcp`.
3. Pick `ai-documents` and sign in in the browser window that opens.
4. Choose what Claude may do and click Allow.

### What Claude can do

| Access | Tools |
| --- | --- |
| Read your documents | Search, list folders, read a document (up to 100,000 characters) |
| Read and change your documents | All of the above, plus save a new text file (.md, .txt, .json or .csv, up to 1 MB), move a document, delete a document |

- Claude asks before deleting.
- Every read, upload and delete through Claude shows in Admin → Activity as "Read by Claude", "Uploaded by Claude" or "Deleted by Claude".
- Each person sees their connections under Security → Connected apps and can disconnect them there. Disconnecting stops Claude at once.
- Deactivating someone, changing their role, or requiring two-factor sign-in when they don't have it also stops their Claude at once. They connect again after signing in.

### Private networks

If the app is only reachable inside your network, the Claude desktop app and claude.ai can't connect to it. Claude Code still works, because it connects from the person's own computer. Enterprise plans can also use Anthropic's MCP tunnels.

### If it doesn't connect

- "Couldn't reach the MCP server": check that `https://your-address/.well-known/oauth-protected-resource/mcp` opens in a browser and shows your address.
- Sign-in fails right after you allow it: check that the app's public address (`DOMAIN` or `App__PublicUrl`) matches the address you pasted, without `/mcp`.
- Claude was connected before but stopped working: the person may have been deactivated, changed role or disconnected it. Click Connect again.

## Run it from source

Requirements: .NET 10 SDK, Node 22 and Docker.

```bash
cp .env.example .env
docker compose -f docker-compose.dev.yml up -d
export Database__ConnectionString="Server=localhost;Database=AiDocumentManager;User Id=sa;Password=<your SQL_SA_PASSWORD>;TrustServerCertificate=True"
export Setup__AdminEmail="you@example.com"
dotnet run --project backend/src/AiDocumentManager.Api
cd frontend && npm start
```

Set `SQL_SA_PASSWORD` in `.env` first. The Blob Storage connection (`UseDevelopmentStorage=true`) is already the default in development. In development SendGrid is optional: the invitation link is printed in the log instead of emailed. Set `Setup__AdminEmail` to your email before you start it.

## Deploy to production

See [docs/deployment.md](docs/deployment.md): building the image, pushing it to Azure Container Registry, and running it on Azure.

## Security model

- Built on ASP.NET Core Identity: users, roles, password hashing, lockout, email confirmation and cookie sign-in all come from the framework.
- Cookie sessions (HttpOnly, SameSite=Strict, Secure outside development). Every API write must carry an `X-Requested-With` header, which cross-site requests cannot send.
- Passwords need 12 characters. Five wrong passwords lock the account for 15 minutes. Forgotten passwords are reset through an emailed link that works once and expires after 2 hours; resetting signs the account out everywhere.
- Two-factor sign-in with an authenticator app (any TOTP app, such as Microsoft Authenticator) can be turned on under Security, with 10 single-use recovery codes. A System Admin can reset it for someone who lost their phone, and can require it for everyone under Admin → Settings: people without it are sent to set it up before they can use the app, and it can't be turned off while required.
- An audit log records who uploaded, downloaded or deleted which document, and which documents the AI assistant read for whom. Admins and System Admins see it under Admin → Activity. Sign-in and invitation endpoints are also rate limited per IP address.
- The first administrator is invited by email to the address in `ADMIN_EMAIL`. Only the owner of that inbox can finish setup.
- Invitation links are single-use, expire after 7 days and are stored only as hashes. Accepting one confirms that person's address.
- Role changes and deactivation take effect on the next request, and the person has to sign in again.
- The AI assistant reads documents through the same permission checks as the user asking, so it can only use what that person is allowed to read.
- Claude connections use OAuth through ASP.NET Core Identity and OpenIddict. Only Claude's own published client IDs are accepted, each person approves the access level, and the tokens are protected by the same sign-in keys. Every request from Claude is checked again, so disconnecting, deactivation and role changes apply at once.
- Uploaded document text is treated as untrusted data in every AI prompt.
- Security headers (CSP, nosniff, frame denial, no-referrer) are sent on every response.
- Secrets live only in environment variables. Blob Storage holds only the uploaded documents. The sign-in keys are kept in the `keys` volume, unencrypted, like the default ASP.NET Core setup; anyone who can read that volume could forge sign-in cookies, so keep it private.

Known limits: the audit log keeps entries forever.

## Tests

The backend tests run against a real SQL Server (with full-text search) and Azurite, because search and storage are part of what they check. The easiest way is the dev compose file:

```bash
docker compose -f docker-compose.dev.yml up -d
export AI_DOCUMENT_MANAGER_TEST_SQLSERVER="Server=localhost;User Id=sa;Password=<your SQL_SA_PASSWORD>;TrustServerCertificate=True;Encrypt=False"
export AI_DOCUMENT_MANAGER_TEST_BLOB="UseDevelopmentStorage=true"
dotnet test backend
cd frontend && npm run build
```

Each test class creates and deletes its own database and blob container, so use a throwaway server.

## Contributing and security

See [CONTRIBUTING.md](CONTRIBUTING.md). Report vulnerabilities privately as described in [SECURITY.md](SECURITY.md). This project follows the [Code of Conduct](CODE_OF_CONDUCT.md).

## License

[MIT](LICENSE)

## Configuration

Everything is an environment variable (use `__` for `:`). The compose file maps the `.env` names for you.

| Setting | Purpose |
| --- | --- |
| `Database__ConnectionString` | Required. SQL Server or Azure SQL connection string. The server needs Full-Text Search (Azure SQL has it). Use `Authentication=Active Directory Default` to sign in with a managed identity instead of a password |
| `FileStorage__ConnectionString` | Required unless `FileStorage__AccountUrl` is set. Blob Storage connection string |
| `FileStorage__AccountUrl` | Alternative to the connection string: `https://<account>.blob.core.windows.net`. The app signs in with its managed identity, which needs the Storage Blob Data Contributor role |
| `FileStorage__ContainerName` | Blob container for the uploaded documents (default `documents`). Created automatically |
| `SendGrid__ApiKey`, `SendGrid__FromEmail`, `SendGrid__FromName` | Required in production. Invitation emails. The sender must be verified in SendGrid |
| `Setup__AdminEmail` | Required. The first System Admin's email address. While no user exists, every start emails a fresh invitation to it |
| `App__PublicUrl` | Required in production. The site's address, used in email links, for example `https://docs.example.com`. Filled in automatically on Azure Container Apps and App Service, and by the compose file from `DOMAIN` |
| `Anthropic__ApiKey` | Optional. Enables the AI features |
| `Anthropic__AssistantModel`, `Anthropic__LightweightModel` | Model names (defaults `claude-sonnet-5-5`, `claude-haiku-5-5`) |
| `DataProtection__KeysDirectory` | Where the sign-in keys are kept (`keys` locally, `/keys` in Docker) |
| `Security__RequireSecureCookies` | `true` by default outside development |
| `Security__LoginAttemptsPerMinute` | Sign-in rate limit per IP address (default 10) |
| `AllowedHosts` | Restrict accepted host names, for example `docs.example.com` |

If a required setting is missing, the app refuses to start and the log names the missing variables.
