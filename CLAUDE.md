# AI Document Manager

Upload, organise and full-text search documents (pdf, doc, docx, md, txt, json, csv). No editing.

- `backend/` is the .NET Web API. Follow @CLAUDE_BACKEND.md.
- `frontend/` is the Angular app. Follow @CLAUDE_FRONTEND.md.

## Run

```bash
docker compose -f docker-compose.dev.yml up -d
dotnet run --project backend/src/AiDocumentManager.Api
cd frontend && npm start
```

The API listens on http://localhost:5188 and the Angular dev server proxies `/api` to it (`frontend/proxy.conf.json`).
Data is in SQL Server and Azure Blob Storage. The only thing on disk is the sign-in keys folder (`backend/src/AiDocumentManager.Api/keys`, git-ignored).

## Authentication

ASP.NET Core Identity does all of it: `AppUser : IdentityUser<Guid>`, `UserManager`, `SignInManager`, `RoleManager`, `IdentityDbContext`, Identity cookies, lockout, email-confirmation tokens and security-stamp validation (`AddAiDocumentManagerIdentity`). Never write a custom authenticator, session validator, password hasher or token system: extend the Identity setup instead.

- Roles are Identity roles (`User`, `Admin`, `SystemAdmin`, seeded at startup by `SeedRolesAsync`). `IUserDirectory` is the read side (users with their role and active state).
- A deactivated user is an Identity lockout with no end date. Role changes and deactivation update the security stamp, and the stamp is validated on every request, so the user is signed out immediately and signs in again to pick up a new role.
- Five wrong passwords lock an account for 15 minutes (HTTP 423). Sign-in needs a confirmed email (`RequireConfirmedEmail`); every account comes from an invitation, which confirms it.
- The sign-in cookie is protected by the Data Protection key ring, which is kept in the keys folder (see Configuration and first run).
- Invitations are the one app-specific workflow (`Invitation`): accepting one creates the user through `UserManager` with a confirmed email.
- Password reset uses Identity's reset tokens (2-hour lifespan, `DataProtectionTokenProviderOptions`): `ForgotPasswordCommand` always answers 204 and emails a link only for confirmed, non-deactivated accounts; `ResetPasswordCommand` uses `UserManager.ResetPasswordAsync` and clears a temporary lockout.
- Two-factor sign-in uses Identity's authenticator provider and recovery codes (`Users/TwoFactor`). Login answers 202 `{ requiresTwoFactor: true }`, then `/api/auth/login-2fa` calls `TwoFactorAuthenticatorSignInAsync` or `TwoFactorRecoveryCodeSignInAsync`. Changing 2FA updates the security stamp, so the account endpoints call `RefreshSignInAsync` to keep the current session.
- A System Admin can require 2FA for everyone (`SecurityPolicy`, `/api/settings/security`; they must have 2FA on themselves first). `TwoFactorRequirementMiddleware` then answers 403 `TwoFactorSetupRequired` to every API call except `/api/auth/*`, `/api/account/two-factor*` and `/api/setup/status` for people without 2FA, `CurrentUserDto.MustSetUpTwoFactor` tells the SPA to send them to `/account/security`, and turning 2FA off is refused.

## Connecting Claude (OAuth)

OpenIddict (`Api/OAuth`) runs on top of Identity so Claude can sign in as a person. Never write a custom token system or a registration endpoint.

- Only Claude's two published client IDs are registered (`ClaudeClients`, seeded at startup): `https://claude.ai/oauth/mcp-oauth-client-metadata` (claude.ai, the desktop app, mobile) and `https://claude.ai/oauth/claude-code-client-metadata` (Claude Code, a native app, so any localhost port works). Discovery advertises `client_id_metadata_document_supported` and `none` so Claude picks them (`ClientMetadataDocumentSupport`). Any other client is refused.
- Tokens are Data Protection tokens, protected by the sign-in keys folder, so they survive restarts. OpenIddict still demands signing and encryption keys at startup, so it gets throwaway ones. Never grant `openid`: identity tokens would use those throwaway keys.
- `GET /connect/authorize` sends the browser to the SPA's `/connect/approve` page. The page posts the same parameters back with `decision` (`read`, `change` or anything else to refuse). The signed-in person's cookie is SameSite=Strict, so a post from another site is treated as signed out.
- The approval page (`features/connect`) is a plain HTML form post, not an API call, so OpenIddict can redirect back to Claude. Only `/connect/approve` widens the CSP `form-action` to `https://claude.ai` and loopback addresses (`SecurityHeadersMiddleware`). It shows the return address and warns when it is a local app.
- People see and disconnect their connections on the Security page (`/api/account/connected-apps`, `ConnectedAppDirectory`). Disconnecting revokes the authorization and its tokens.
- Scopes: `documents.read`, `documents.write`, `offline_access`. Access tokens last 15 minutes and refresh tokens rotate. `/connect/token` refuses with `invalid_grant` when the person is locked out or deactivated, must set up 2FA, or has a new security stamp (role change), so they connect again.
- The resource is `App:PublicUrl` + `/mcp`. Without a public URL (Development only) resource validation is off.

## MCP endpoint (`/mcp`)

Claude talks to the app at `/mcp` (`Api/Mcp`, the `ModelContextProtocol.AspNetCore` SDK, stateless HTTP).

- Only OAuth bearer tokens work there, never the cookie: the `mcp` policy uses the MCP scheme, which forwards to OpenIddict validation and answers 401 with `WWW-Authenticate: Bearer resource_metadata=…`. `/.well-known/oauth-protected-resource/mcp` names the resource (`App:PublicUrl` + `/mcp`), the issuer and the scopes.
- Every request is checked again (`ConnectedAppTokenCheck`): the connection must not be revoked, and the person must still be allowed with the same security stamp. Disconnecting, deactivation, a role change or the 2FA policy stop Claude at once. The token needs `documents.read`.
- `HttpCurrentUser` reads `sub` and `role` from the token, so tools are scoped to the person like every other handler.
- Tools (`DocumentReadTools`) only call query handlers: `search_documents`, `list_folder` (keyset pages of 50), `read_document` (`ReadDocumentTextQuery`, up to 100,000 characters, audited as `ReadByClaude`). Domain and validation errors become MCP tool errors (`ToolErrors`).
- Write tools (`DocumentWriteTools`) need `documents.write` (`[Authorize(Policy = "mcp-write")]` with the SDK's authorization filters), so a read-only connection doesn't even see them. `upload_document` saves text files only (.md, .txt, .json, .csv, up to 1 MB) through the normal upload and background processing. `move_document` and `delete_document` reuse the commands and their access checks. Only delete is marked destructive, so Claude asks first.
- `ICurrentUser.IsConnectedApp` is true for token requests, and `AuditLog` then records `UploadedByClaude` and `DeletedByClaude` (`AuditActionRules.ThroughClaude`).

## Access control

Everything under `/api` except `/api/auth/login`, `/api/auth/accept-invitation`, `/api/setup/status` and `/healthz` needs a signed-in user (cookie session, fallback authorization policy). Roles are `User`, `Admin` and `SystemAdmin`.

- Folders and documents belong to their owner (`OwnerId`). Repositories, readers and search filter by the current user (`ICurrentUser`, implemented by `HttpCurrentUser`), so handlers never see other people's folders.
- Admins and System Admins can read and search every document. Only System Admins set per-document grants (`DocumentGrant`: View, Read, Delete, independent) and change roles. Admins can invite Users; System Admins can invite anyone.
- Reads go through `DocumentAccessFilter.ReadableBy` (owner, admin, or a Read grant). Delete and move go through `IDocumentAccess.EnsureAsync`. Unreadable documents answer 404, readable ones without the permission answer 403.
- The AI tools reuse the same readers and search, so the assistant is scoped to the asking user automatically. Never give an agent a reader that bypasses `ICurrentUser`.
- Every API write needs the `X-Requested-With: ai-document-manager` header (the Angular interceptor adds it).
- The first System Admin is invited by email at startup (see below). Accepting an invitation confirms the email.
- Tests: `dotnet test backend` (in-process API tests in `backend/tests/AiDocumentManager.Api.Tests`, run against real SQL Server and Azurite, see below). Add a test there for every new rule.
- Docker and Azure Container Registry deployment: see `README.md` and `docs/deployment.md`.

## AI (Microsoft Agent Framework + Claude)

The agents live in `backend/src/AiDocumentManager.Infrastructure/Agents` and are built on `Microsoft.Agents.AI` with Claude through the `Anthropic` SDK (`AsIChatClient`). Application only sees the ports `IDocumentAssistant`, `IDocumentSummarizer` and `IFolderSuggester`.

- Document assistant: a `ChatClientAgent` with the tools `search_documents` and `read_document`. It answers questions and reports the files it read.
- Background processing: an upload only stores the file and a `Documents` row with `ProcessingState = Processing`, then answers. `DocumentProcessingWorker` (Api, a hosted service) reads pending rows from the database (`IDocumentProcessingQueue`), three at a time, and runs `ProcessDocumentCommand`: extract text, summarise, file it if `FileWithAssistant`, then `Ready`. A file whose text cannot be read becomes `Unreadable` but stays downloadable. The worker waits on `IDocumentProcessingSignal` (sent by each upload) and never polls, so an idle app does not keep the database awake. It runs each document as its owner (`DocumentOwnerUser`), so owner scoping still applies. Pending rows survive a restart and are picked up at startup. It assumes one app instance.
- Summarizer: summarises each document in the background. Failures are logged and the document is stored without a summary.
- Folder organiser: when an upload asks for `SuggestedByAssistant`, it picks or creates a folder path in the background. A top-level answer (also what a failure or a missing key gives) leaves the document in the folder it was uploaded to, and moving the document by hand cancels the filing.
- Scanned PDF reader: PdfPig extracts text first. When a PDF yields fewer than 40 non-whitespace characters (`ScannedPdfRules`), the PDF is sent to Claude (`LightweightModel`) as a document and its transcription becomes the searchable text. PDFs above 30 MB, a missing key or an API failure leave the document with no searchable text and never block the upload.

Configure the key once (never commit it):

```bash
dotnet user-secrets set "Anthropic:ApiKey" "<key>" --project backend/src/AiDocumentManager.Api
```

`ANTHROPIC_API_KEY` also works. Optional settings: `Anthropic:AssistantModel` (default `claude-sonnet-5-5`) and `Anthropic:LightweightModel` (default `claude-haiku-5-5`). Without a key the app still runs: summaries are empty, uploads go to the chosen folder, and the assistant answers with 503.

## Email (SendGrid)

## Configuration and first run

All settings are environment variables (`Database__ConnectionString`, `FileStorage__ConnectionString` or `FileStorage__AccountUrl`, `SendGrid__*`, `Setup__AdminEmail`, `App__PublicUrl`, `Anthropic__ApiKey`). `StartupChecks.RequireConfiguration` stops the app with a message naming the missing ones; SendGrid is optional only in Development. Never write secrets to disk or add a settings UI.

- The first System Admin is invited by email: at startup, while no user exists, `InviteAdministratorCommand` revokes any pending invitation for `Setup:AdminEmail` and sends a new one (SystemAdmin role). There is no public registration and nothing depends on reading logs. `GET /api/setup/status` answers `NeedsAdministrator` or `Ready`; the SPA shows `/setup` until then.
- Email links use `App:PublicUrl` (`PublicUrlResolver`: the setting, then Azure App Service `WEBSITE_HOSTNAME`, then Azure Container Apps' name and DNS suffix). Never build links from the request's Host header in production.
- Sign-in keys (ASP.NET Core Data Protection) persist to `DataProtection:KeysDirectory` with the framework's file-system provider (`/keys` in Docker, an optional volume). Unencrypted by design; no key vault, certificate or custom encryption.
- Emails: `IInvitationEmailSender` (Application port) goes over the SendGrid v3 API through `SendGridMailClient`. A failed send is logged and never blocks the operation. In Development without SendGrid the invitation link is logged.
- `docker-compose.yml` is the deliverable for non-technical users (the published image `ghcr.io/robert-lara/ai-document-manager` plus Caddy for HTTPS, `.env` for the values). `deploy/azure/azuredeploy.json` (ARM, used by the README's Deploy to Azure button) creates only a Container Apps environment and app from that image; keep its settings in step with `StartupChecks`. `.github/workflows/publish.yml` publishes the image on every push to `main` (`latest`, `sha-…`) and on `v*` tags (`1.2.3`). `docker-compose.dev.yml` has SQL Server (with Full-Text) and Azurite for development and tests.

## Audit log

`IAuditLog` records `AuditEntry` rows (`Uploaded`, `Downloaded`, `ReadByAssistant`, `ReadByClaude`, `Deleted`, `UploadedByClaude`, `DeletedByClaude`) with the user, document id and document name at the time. The handlers that touch documents record them (upload, download, delete document, delete folder for every document inside, the assistant's `read_document` tool and the MCP `read_document` tool). This is the one place a query handler writes: the audit log is an append-only record, not application state. `GET /api/audit` (Admin and System Admin) pages backwards with `before`.

## Database and file storage

SQL Server (Azure SQL) and Azure Blob Storage only. There is one `AiDocumentManagerDbContext` and one migration set in `Persistence/Migrations`.

- Names are case-insensitive through SQL Server's default collation. Folder parents use `NoAction`, so `FolderRepository.RemoveAsync` deletes the folder subtree itself.
- Search: `DocumentSearch` uses `CONTAINSTABLE` over a full-text index created in the initial migration. It takes the top hits by rank first, then SQL cuts a 480-character window around the first word-start match (`PATINDEX`, `SUBSTRING`), so the full text never leaves the database. `SnippetBuilder.FromWindow` trims and highlights that window in C#. SQL Server indexes in the background, so a new upload can take a moment to become searchable (tests use `TestPeople.WaitUntilSearchableAsync`). The plain SQL Server image has no Full-Text Search: use `docker/mssql`.
- `AzureBlobDocumentFileStore` stores one blob per document, named by the document id. Blob Storage holds only the uploaded documents: nothing else may be written there (`BlobStorageContentsTests` checks it).
- Deleting a document or a folder runs in one transaction (`ITransactionRunner`): remove the rows, add each file's storage key to `PendingFileDeletions` (`IFileDeletionQueue`) and write the audit entries. Files are never deleted inline. `FileCleanupWorker` (Infrastructure, a hosted service) wakes on `IFileCleanupSignal`, deletes the blobs 16 at a time and removes each row only after its blob is gone, so a restart or a failed delete is retried and no file is left behind.
- Tests need `AI_DOCUMENT_MANAGER_TEST_SQLSERVER` (a server connection string without a database) and `AI_DOCUMENT_MANAGER_TEST_BLOB` (a blob connection string, `UseDevelopmentStorage=true` for Azurite). Each test class creates and deletes its own database and containers, so use a throwaway server.

## Notes

- Schema changes need a migration: `dotnet ef migrations add <Name> --project backend/src/AiDocumentManager.Infrastructure --startup-project backend/src/AiDocumentManager.Api --output-dir Persistence/Migrations`, run with `Database__ConnectionString`, `FileStorage__ConnectionString`, `SendGrid__ApiKey`, `SendGrid__FromEmail`, `Setup__AdminEmail` and `App__PublicUrl` set to any placeholder so the host can start.
- Generated migration files contain `/// <inheritdoc />` and `// <auto-generated />` comments. Strip them to honour the no-comments rule. The full-text catalog and index in the initial migration are hand-written: keep them if you regenerate it.
