# Security policy

## Reporting a vulnerability

Please do not open a public issue for security problems.

Report them privately using GitHub's "Report a vulnerability" button on the repository's Security tab. Include what you found, the steps to reproduce it and the impact you expect.

You can expect an acknowledgement within a few days. Please give us reasonable time to fix the problem before you disclose it.

## Scope

In scope: sign-in and sessions, first-administrator invitation, invitations, password reset, two-factor sign-in, the audit log, roles, per-document permissions, access to other people's documents (including through the AI assistant), file upload and download, and the Docker image.

Out of scope: problems that need a compromised server or volume, and the known limits below.

## Known limits

- Two-factor sign-in is optional unless a System Admin requires it for everyone (Admin → Settings).
- The Data Protection keys (they protect sign-in cookies) are stored unencrypted in the `keys` volume, so access to that volume must be restricted.

## Supported versions

Only the latest commit on `main` receives security fixes.
