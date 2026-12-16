# Nordpolen Logistikk AS

## Stack

- **Backend:** C# / ASP.NET Core (.NET 10, Minimal APIs) + Dapper + PostgreSQL (Neon / `Npgsql`)
- **Frontend:** Vue 3 + TypeScript + Vue Router + Vite + Tailwind CSS v4
- **Linter / Formatter (frontend):** Oxlint + Oxfmt

## Kom i gang

### Forutsetninger

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Node.js](https://nodejs.org/) (`^22.18.0 || >=24.12.0`)

Alle kommandoer kjøres fra rotmappen. Installer avhengigheter én gang (dette installerer også frontend, som er et npm workspace):

```bash
npm install
```

### 1. Database (Neon)

Backend og `npm run db:*`-kommandoene leser `DATABASE_URL` fra `.env` i rotmappen. Kopier `.env.example` til `.env` og lim inn connection URL-en (`postgresql://...`) fra Neon-dashboardet. `.env` er gitignored.

Opprett tabellen og testdataene:

```bash
npm run db:reset
```

`db:reset` kjører `database/schema.sql` og så `database/seed.sql`. `schema.sql` sletter tabellen med alle data, så kjør den bare når dere vil starte på nytt.

### 2. Start appen

```bash
npm run dev
```

Starter backend og frontend samtidig. Bruk `npm run api` eller `npm run web` for å starte bare den ene.

- API: `http://localhost:5257`
- OpenAPI / Scalar: `http://localhost:5257/scalar/v1`
- Frontend: `http://localhost:5173` (`/api/*` proxies til `http://localhost:5257`)

## Kommandoer

- `npm run dev` — start backend og frontend
- `npm run api` — start backend (`dotnet run`)
- `npm run web` — start Vite dev-server
- `npm run build` — bygg backend, så type-check + bygg frontend
- `npm run build:api` / `npm run build:web` — bygg bare backend / frontend
- `npm run type-check` — kjør `vue-tsc`
- `npm run lint` — kjør Oxlint
- `npm run format` / `npm run format:check` — formater / sjekk med Oxfmt
- `npm run db:schema` — kjør `database/schema.sql` (sletter tabellen og alle data)
- `npm run db:seed` — kjør `database/seed.sql`
- `npm run db:reset` — kjør begge
