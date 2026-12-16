# Alborsa Platform

Production-oriented rebuild of Alborsa with a .NET 10 modular monolith backend, SQL Server and Flutter clients.

## Repository layout

- `backend/` — ASP.NET Core API and module projects
- `frontend/` — Flutter Android/iOS/Web client
- `infra/` — local infrastructure, including SQL Server Compose
- `docs/` — architecture and delivery notes

## Local setup

```bash
cp .env.example .env
# If Docker is available:
docker compose -f infra/docker-compose.yml up -d

export PATH="$HOME/.dotnet:$HOME/flutter/bin:$PATH"
dotnet restore backend/Alborsa.slnx
dotnet build backend/Alborsa.slnx
flutter pub get --directory frontend
flutter analyze --directory frontend
```

No production credentials or existing database are used by this repository.
