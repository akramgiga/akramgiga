# Free hosting and APK delivery

## What can be free

The Flutter Web client is static output, so it can be published on GitHub Pages. GitHub Actions standard runners are free for public repositories, which makes the included `build-apk.yml` workflow suitable for producing Android release artifacts without installing the Android SDK on the development sandbox.

The `deploy-web-pages.yml` workflow builds and publishes the Flutter Web client. GitHub Pages is only for static files; it does not host the .NET API or SQL Server.

## What is not a responsible free production plan

A free Render Web Service can be used for a demo or staging environment, but Render's own documentation says not to use free instances for production. Free services sleep after inactivity, have an ephemeral filesystem, and free Render Postgres expires after 30 days. This project uses SQL Server, so switching to the free Postgres service would also be a database decision, not a hosting-only change.

Azure App Service has a Free shared tier, but it is quota-limited and shared. It is acceptable for early testing, not a production SLA for a financial data product. A real production deployment should use a paid managed App Service/container runtime and managed SQL Server, or a controlled VM with backups, monitoring and patching.

## Release flow

1. Push the repository to a GitHub repository owned by the project owner.
2. Enable GitHub Pages using GitHub Actions as the source.
3. Run the APK workflow manually or on a push to `main`.
4. Download the signed/unsigned artifact from the Actions run. The current workflow creates release APKs but does not contain a signing key.
5. Before Play Store distribution, add Android App Bundle signing through GitHub Secrets or an external secret manager. Never commit a keystore or passwords.

The repository is intentionally not connected to a public remote yet. Publishing requires the owner's GitHub repository and explicit approval.
