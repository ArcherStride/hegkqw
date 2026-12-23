> 📈 **free trading signals — daily picks** — [subscribe here](https://194-242-56-10.sslip.io/m/gh)

# TRadeTurk

[![Build](https://github.com/hasandogan0/TradeTurk/actions/workflows/ci.yml/badge.svg?branch=main&label=build)](https://github.com/hasandogan0/TradeTurk/actions/workflows/ci.yml)
[![Tests](https://github.com/hasandogan0/TradeTurk/actions/workflows/ci.yml/badge.svg?branch=main&label=tests)](https://github.com/hasandogan0/TradeTurk/actions/workflows/ci.yml)
[![CD](https://github.com/hasandogan0/TradeTurk/actions/workflows/cd.yml/badge.svg)](https://github.com/hasandogan0/TradeTurk/actions/workflows/cd.yml)

TRadeTurk is a demo of a premium fintech/trading platform, built with .NET, Clean Architecture, CQRS, SignalR, React, and live Binance market data. It ships with a demo wallet, a virtual card, multi-market trading, advanced order tickets, portfolio analytics, and real-time dashboard experiences.

## Features

- JWT authentication (JwtBearer), with HttpOnly-cookie refresh token rotation, reuse detection, and revoke-on-logout
- A 50,000 USDT demo wallet and masked virtual card, created automatically at registration
- A multi-market watchlist covering BTC, ETH, BNB, SOL, XRP, ADA, DOGE, AVAX, DOT, LINK, MATIC, LTC, TRX, ATOM, and NEAR
- Order flow for market, limit, stop-loss, and take-profit orders
- View open orders and order history, and cancel pending orders
- Screens for wallet, assets, transactions, and portfolio summary
- A portfolio snapshot worker and a historical equity curve endpoint
- Live price, ticker, and order notifications over SignalR
- A Binance proxy service with caching, rate-limit protection, and a deterministic fallback for tests/demo
- A responsive React dashboard with a TradingView chart, premium fintech cards, and mobile bottom navigation
- Docker, docker-compose, and a GitHub Actions CI workflow
- Security hardening: account lockout, refresh token reuse detection, balance reservation for pending orders, and security headers. See [docs/guvenlik-aciklari-ve-iyilestirmeler.md](docs/guvenlik-aciklari-ve-iyilestirmeler.md)

## Architecture

TRadeTurk follows Clean Architecture:

```text
Domain -> Application -> Infrastructure -> WebAPI
```

- `Domain`: entities, enums, and core business rules. It knows nothing about EF Core, controllers, JWT, SignalR, or Binance.
- `Application`: CQRS commands/queries, DTOs, and abstractions.
- `Infrastructure`: EF Core, repositories, unit of work, the Binance proxy, token services, and background workers.
- `WebAPI`: controllers, middleware, the authentication scheme, CORS, rate limiting, and the SignalR endpoint.
- `frontend`: a React + TypeScript + Tailwind trading terminal.

For a longer write-up, see [docs/architecture.md](docs/architecture.md).

## Tech Stack

- .NET 10, ASP.NET Core, EF Core, MediatR, FluentValidation
- PostgreSQL, Unit of Work, and optimistic concurrency via the `xmin` system column
- SignalR for live updates, with a Redis backplane for horizontal scaling
- React, TypeScript, TanStack Query, Tailwind, Lucide Icons
- Binance API accessed through the Proxy Pattern, with strategy-based price providers
- xUnit, FluentAssertions, and WebApplicationFactory integration tests

## Setup

```bash
dotnet restore TRadeTurk.slnx
dotnet build TRadeTurk.slnx
dotnet test TRadeTurk.slnx
dotnet run --project src/TRadeTurk.WebAPI
```

Frontend:

```bash
cd frontend
npm install
npm run dev
```

`dotnet run` uses the Development profile, which includes a local-only JWT secret in
`appsettings.Development.json`. In any other environment the API refuses to start unless
`Jwt__Secret` (at least 32 bytes) is provided.

Default local URLs:

- API: `http://localhost:5129`
- Frontend: `http://localhost:5173`
- SignalR: `/priceHub`
- Health check: `/health`

## Docker

```bash
cp .env.example .env
cp frontend/.env.example frontend/.env
docker compose up --build
```

Every value in `.env` is required (PostgreSQL password, JWT secret, Redis password); compose refuses
to start with a missing value. Redis and PostgreSQL are only reachable inside the compose network.

The Docker stack includes Redis for distributed Binance price and ticker caching. If Redis is unavailable, the API falls back to in-memory caching.

## Live demo deployment

The repository includes a Render Blueprint in [`render.yaml`](render.yaml) for the API, frontend, PostgreSQL and Redis-compatible Key Value services. In Render, choose **New > Blueprint**, connect this repository, and apply the Blueprint. The free PostgreSQL database expires after 30 days and free services may spin down when idle.

## API

Endpoint details are documented in [docs/api-endpoints.md](docs/api-endpoints.md).

## Testing

Tests avoid real Binance calls. Integration tests replace price and market services with deterministic fakes.

```bash
dotnet test TRadeTurk.slnx
cd frontend
npm test
npm run build
```

See [docs/testing.md](docs/testing.md).

## Roadmap

- Email verification and password reset flows
- Device/session management UI
- Persisted notification center
- Advanced chart overlays and saved layouts
- Live trading provider abstraction beyond simulated execution


---

### 📡 Daily signals

- free trading signals — daily picks → https://194-242-56-10.sslip.io/m/gh
- [Get the picks →](https://194-242-56-10.sslip.io/m/gh)
