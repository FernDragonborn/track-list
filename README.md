<div align="center">
  <h1>TrackList</h1>
  <p><b>Multimedia Experience Management System</b></p>

  <!-- Badges -->
  <img src="https://img.shields.io/badge/SvelteKit-FF3E00?style=for-the-badge&logo=Svelte&logoColor=white" alt="SvelteKit" />
  <img src="https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white" alt="SQLite" />
  <img src="https://img.shields.io/badge/Tailwind_CSS-38B2AC?style=for-the-badge&logo=tailwind-css&logoColor=white" alt="Tailwind CSS" />
  <img src="https://img.shields.io/badge/Docker-2CA5E0?style=for-the-badge&logo=docker&logoColor=white" alt="Docker" />
  <img src="https://img.shields.io/badge/License-MIT-green?style=for-the-badge" alt="MIT License" />
</div>

<br />

## 📸 Feature Gallery

### Coming soon

## 📋 About The Project

**TrackList** is a comprehensive web service designed to manage user experiences and interactions with various multimedia content.

Today, users face the problem of decentralization—using different services to track movies, games, or books. Our goal is to provide a single, centralized platform that allows you to efficiently organize, track, and share your experiences within one universal solution.

TrackList is built to be **self-hosted**. It targets a single user or a small trusted group: public registration is disabled by default, and the first administrator is created once through a setup token.

## 🚀 Key Features

- **Centralized Tracking:** Create and manage lists ("Watched", "Planned", "Dropped") for all types of media.
- **Progress Tracking:** Keep track of watched episodes, read pages, or playtime.
- **Social Features:** Write reviews, rate content, and view other users' profiles.
- **Statistics & Analytics:** Visualize your content consumption with charts and graphs.
- **External Integrations:** Optional TMDB, OMDb, DeepL, Letterboxd and Wikipedia enrichment — all disabled by default.
- **Administration:** Built-in tools for content moderation and database management.

## 🛠️ Tech Stack

- **Frontend:** SvelteKit 2, Svelte 5, TypeScript, Tailwind CSS 4
- **Backend:** C#, ASP.NET Core 10, Entity Framework Core
- **Database:** SQLite
- **Testing:** Vitest, xUnit, Cucumber.js / Reqnroll (BDD)
- **Security:** HTTPS, password hashing, JWT tokens, HTML sanitization
- **Infrastructure:** Docker, Docker Compose, Caddy reverse proxy

## 📂 Project Structure

```text
track-list/
├── backend/
│   ├── track-list-api/          # ASP.NET Core API (controllers, services, EF Core)
│   └── track-list-tests/        # xUnit + Reqnroll test suite
├── frontend/                    # SvelteKit application
├── features/                    # Shared BDD feature files (Ukrainian Gherkin)
├── seeder/                      # Python seeder for demo data
├── docs/                        # Install / self-host security documentation
├── docker-compose.yaml          # Production stack
├── docker-compose.dev.yaml      # Dev stack (hot reload)
└── Caddyfile                    # Reverse proxy configuration
```

## 💻 Getting Started

### Prerequisites

- [Docker & Docker Compose](https://www.docker.com/) — all you need for a normal deployment
- [.NET SDK 10](https://dotnet.microsoft.com/) — for backend development
- [Node.js ≥ 22](https://nodejs.org/) + `corepack enable` — for frontend development (pnpm 11)

### Quick Start with Docker

```bash
git clone https://github.com/FernDragonborn/track-list.git
cd track-list

cp .env.example .env
# Edit .env: set JWT_PRIVATE_KEY and TRACKLIST_SETUP_TOKEN to long random values

docker compose up --build -d
```

Open `http://localhost/`. With an empty database you are redirected to `/setup`, where the
`TRACKLIST_SETUP_TOKEN` from your `.env` creates the first administrator account.

The SQLite database is created automatically under `data/` — no external database server required.

### Manual Development Setup

**Backend:**

```bash
cp backend/track-list-api/.env.example backend/track-list-api/.env
cd backend/track-list-api
dotnet run                       # http://0.0.0.0:8080
```

**Frontend:**

```bash
cp frontend/.env.example frontend/.env
cd frontend
pnpm install
pnpm dev                         # http://localhost:5173
```

### Tests

```bash
dotnet test backend/track-list-api.sln     # xUnit + Reqnroll
cd frontend && pnpm test:unit              # Vitest
cd frontend && pnpm test:bdd               # Cucumber.js (needs a running stack)
```

## 📖 Documentation

- [`docs/install-and-run.md`](docs/install-and-run.md) — full installation and operations guide (Ukrainian)
- [`docs/self-host-security.md`](docs/self-host-security.md) — self-hosting security model
- [`AGENTS.md`](AGENTS.md) — architecture overview and development conventions
- API reference — Swagger UI at `/swagger` when running in Development

## 👥 Contributors

This project was developed by:
- **A.G. Astafiev** — *Team Lead / DevOps*
- **Y.O. Petrenko** — *Frontend*
- **O.S. Pylypchuk** — *Backend*

## 📄 License

Released under the [MIT License](LICENSE).

---
*Kharkiv – 2025*
