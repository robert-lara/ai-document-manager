# Security policy

## Reporting a vulnerability

Please do not open a public issue for security problems.

Report them privately using GitHub's "Report a vulnerability" button on the repository's Security tab. Include what you found, the steps to reproduce it and the impact you expect.

You can expect an acknowledgement within a few days. Please give us reasonable time to fix the problem before you disclose it.

## Scope

In scope: sign-in and sessions, invitations, roles, per-document permissions, access to other people's documents (including through the AI assistant), file upload and download, and the Docker image.

Out of scope: problems that need a compromised server or volume, and the known limits below.

## Known limits

- There is no password reset, multi-factor sign-in or audit log.
- Session-signing keys in `/data/keys` are stored unencrypted, so access to the data volume must be restricted.
- SQLite supports one running instance only.

## Supported versions

Only the latest commit on `main` receives security fixes.
