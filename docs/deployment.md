# Deploying AI Document Manager

AI Document Manager ships as one Docker image: the API serves the compiled Angular app, so there is a single container to run. It listens on port 8080 and exposes `GET /healthz` for probes.

You bring a SQL database, a Blob Storage account and a SendGrid account. The container keeps nothing else except the sign-in keys folder.

## Easiest: Docker Compose on any server

1. Copy `.env.example` to `.env` and fill it in (see the [README](../README.md#run-it-with-docker-compose)).
2. Run `docker compose up -d`. It downloads the published image.
3. Open the invitation email sent to `ADMIN_EMAIL` and choose your password.

The compose file starts two containers. `ai-document-manager` is the app. `caddy` is the web server in front of it: it gets and renews the HTTPS certificate for your domain and passes traffic on. Point your domain's DNS at the server and open ports 80 and 443.

## Deploy to Azure button

The README's "Deploy to Azure" button opens the Azure portal with `deploy/azure/azuredeploy.json`. It asks for the connection strings, the SendGrid key and sender, the admin email and an optional Anthropic key, and creates a Container Apps environment and a container app running the published image (one replica, port 8080, HTTPS from Azure, secrets stored as Container Apps secrets). It does not create a database, storage or a volume: sign-in keys live in the container, so people sign in again after a restart or update. The app's public address is detected automatically, so email links work without setting `App__PublicUrl`.

## Azure Container Apps or App Service for Containers by hand

1. Use the published image `ghcr.io/robert-lara/ai-document-manager:latest`. To pin a release, use its version tag instead, for example `ghcr.io/robert-lara/ai-document-manager:1.0.0`.
2. Create the app from that image and set these as environment variables, stored as secrets:
   - `Database__ConnectionString`
   - `FileStorage__ConnectionString`
   - `SendGrid__ApiKey` and `SendGrid__FromEmail`
   - `Setup__AdminEmail` set to your email address
   - `App__PublicUrl` set to the app's address (Azure Container Apps and App Service fill this in automatically, so you can leave it out there)
   - `AllowedHosts` set to your host name
3. These platforms already provide HTTPS, so you do not need Caddy. Keep `Security__RequireSecureCookies` at its production default of `true`.
4. Mount a small volume at `/keys` so people stay signed in across restarts. Azure Files is fine because the folder only holds a few small files.
5. Run one replica.

Do not expose port 8080 directly to the internet: the app trusts `X-Forwarded-*` headers from whatever sits in front of it.

## The published image

Every push to `main` publishes `ghcr.io/robert-lara/ai-document-manager:latest` (GitHub Actions, `.github/workflows/publish.yml`). A tag like `v1.2.0` also publishes `:1.2.0`. Every image also gets a `sha-…` tag for the exact commit.

To build the image yourself instead, for example to push it to your own Azure Container Registry:

```bash
az acr build --registry <registryName> --image ai-document-manager:1.0.0 .
```

## Using managed identity instead of passwords

**SQL.** Use a connection string with no password:

```
Server=tcp:<server>.database.windows.net,1433;Database=<db>;Authentication=Active Directory Default;Encrypt=True
```

Then, as an Entra admin of the server, give the app's managed identity access to the database:

```sql
CREATE USER [<app identity name>] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [<app identity name>];
ALTER ROLE db_datawriter ADD MEMBER [<app identity name>];
ALTER ROLE db_ddladmin ADD MEMBER [<app identity name>];
```

`db_ddladmin` lets the app run its migrations, including the full-text index, on start.

**Blob Storage.** Set `FileStorage__AccountUrl=https://<account>.blob.core.windows.net` instead of the connection string, and give the identity the **Storage Blob Data Contributor** role on the account.

## Notes

- Full-text search needs the SQL Server Full-Text feature. Azure SQL Database and Managed Instance have it. The plain SQL Server Docker images do not: `docker/mssql/Dockerfile` adds it for local use.
- SQL Server updates the search index in the background, so a new upload can take a moment to show up in search.
- The sign-in keys in the `keys` volume are unencrypted. Anyone who can read that volume could forge sign-in cookies, so restrict access to it. Blob Storage holds only the uploaded documents.
- If the `keys` volume is lost, everyone is signed out and unused email links stop working. Nothing else is lost.
- The first administrator is invited by email. If the email is lost or the link expires, restart the app: while no user exists, every start sends a new invitation.
- Rate limits are per container.

## Operating it

- **Backups**: use Azure SQL backups and Blob Storage soft delete or snapshots.
- **Upgrades**: pull the newer image (`docker compose pull`, or point your cloud app at the new tag) and restart. Database migrations run automatically on start.
- **Missing settings**: the app refuses to start and the log names the missing variables.
- **Locked out**: sign-in needs a confirmed email, and five wrong passwords lock an account for 15 minutes. If every System Admin is lost, fix it in SQL: set `EmailConfirmed = 1` and `LockoutEnd = NULL` on the account in `AspNetUsers`, and add a row to `AspNetUserRoles` that links it to the `SystemAdmin` role in `AspNetRoles`.
