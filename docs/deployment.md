# Deploying DocuVault

DocuVault ships as one Docker image: the API serves the compiled Angular app, so there is a single container to run. It listens on port 8080 and exposes `GET /healthz` for probes.

## Before you start

- The image keeps its SQLite database, uploaded files and session-signing keys in `/data`. That folder must be a **persistent volume** or everything is lost on redeploy.
- Run **one instance only**. SQLite is a single-writer database, and the search index lives inside it.
- The session-signing keys in `/data/keys` are stored unencrypted. Anyone who can read the volume can forge sign-in sessions, so restrict access to it.
- Terminate HTTPS in front of the container (ingress, load balancer or reverse proxy) and set `Security__RequireSecureCookies=true` (the default in production). Do not expose port 8080 directly to the internet: the app trusts `X-Forwarded-*` headers from whatever sits in front of it.

## Build and push to Azure Container Registry

```bash
az group create --name docuvault-rg --location eastus
az acr create --resource-group docuvault-rg --name <registryName> --sku Basic
az acr build --registry <registryName> --image docuvault:1.0.0 .
```

`az acr build` builds the image in Azure from the `Dockerfile` in the repository root, so Docker does not need to be installed locally. To build locally instead:

```bash
docker build -t <registryName>.azurecr.io/docuvault:1.0.0 .
az acr login --name <registryName>
docker push <registryName>.azurecr.io/docuvault:1.0.0
```

## Run the image

Whatever hosts the container (Azure Container Apps, App Service for Containers, AKS, a VM with Docker) needs these settings:

| Setting | Value |
| --- | --- |
| `Bootstrap__Email` | Email of the first System Admin |
| `Bootstrap__Password` | Its password (12+ characters). Store it as a secret, not plain text |
| `Anthropic__ApiKey` | Optional. Enables the AI features. Store it as a secret |
| `SendGrid__ApiKey`, `SendGrid__FromEmail`, `SendGrid__PublicBaseUrl` | Optional. Email invitations through SendGrid. The from address must be a verified sender in SendGrid. Store the key as a secret |
| `AllowedHosts` | Your public host name, for example `docuvault.example.com` |
| `Security__RequireSecureCookies` | `true` (default in production) |

Mount a persistent volume at `/data` and keep the replica count at exactly 1.

### Azure Container Apps example

```bash
az containerapp env create --resource-group docuvault-rg --name docuvault-env --location eastus
az containerapp create \
  --resource-group docuvault-rg --name docuvault --environment docuvault-env \
  --image <registryName>.azurecr.io/docuvault:1.0.0 \
  --registry-server <registryName>.azurecr.io --registry-username <user> --registry-password <password> \
  --target-port 8080 --ingress external --min-replicas 1 --max-replicas 1 \
  --secrets bootstrap-password=<password> anthropic-key=<key> \
  --env-vars Bootstrap__Email=<email> Bootstrap__Password=secretref:bootstrap-password \
             Anthropic__ApiKey=secretref:anthropic-key AllowedHosts=<hostname>
```

Mounting a volume on Container Apps is done through the app's YAML definition (`az containerapp show --output yaml`, add a `volumes` entry backed by an Azure Files share and a `volumeMounts` entry for `/data`, then `az containerapp update --yaml`).

### Storage limits you should know about

SQLite does not work reliably on network file shares such as Azure Files (SMB) because of file locking. Prefer storage that behaves like a local disk: a managed disk on a VM or AKS, or a Docker volume on a single host. If you need Azure Files, Azure Blob Storage, several replicas or managed backups, the next step is to replace the SQLite database with Azure SQL or PostgreSQL and the local file store with Blob Storage. Both sit behind interfaces (`IDocumentFileStore` and the repository and reader interfaces), but neither replacement exists yet.

## Operating it

- **Backups**: stop the container or take a volume snapshot, and copy `/data` (database, `files/` and `keys/`).
- **Upgrades**: build a new tag and redeploy. Database migrations run automatically on start.
- **Locked out**: the Bootstrap account is only created when there are no users. If every System Admin is lost, delete `docuvault.db` (losing all data) or edit the `Users` table directly.
- **Rotating the Anthropic key or bootstrap values**: change the setting and restart. Changing `Bootstrap__Password` after the first start has no effect, because that account already exists.
