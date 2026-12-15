# Nordpolen Logistikk AS

## Stack

- **Backend:** C# / ASP.NET Core (.NET 10, Minimal APIs) + Dapper + PostgreSQL (Neon / `Npgsql`)
- **Frontend:** Vue 3 + TypeScript + Vue Router + Vite + Tailwind CSS v4
- **Linter / Formatter (frontend):** Oxlint + Oxfmt

## Kom i gang

### Forutsetninger

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Node.js](https://nodejs.org/) (`^22.18.0 || >=24.12.0`)

### 1. Database (Neon)

Add connection stringen:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection-string>" --project backend/Api
```

Alternativt kan du opprette `backend/Api/appsettings.Local.json` (denne er gitignored by default)

Opprett tabellen og testdataene i Neon SQL Editor: kjør først `database/schema.sql`, så `database/seed.sql`. `schema.sql` sletter tabellen med alle data, så kjør den bare når dere vil starte på nytt.

### 2. Backend

```bash
dotnet run --project backend/Api
```

- API: `http://localhost:5257`
- OpenAPI / Scalar: `http://localhost:5257/scalar/v1`

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
```

- Frontend: `http://localhost:5173` (`/api/*` proxies til `http://localhost:5257`)

## Kommandoer

### Frontend (`cd frontend`)

- `npm run dev` — start Vite dev-server
- `npm run build` — type-check + bygg
- `npm run type-check` — kjør `vue-tsc`
- `npm run lint` — kjør Oxlint
- `npm run format` / `npm run format:check` — formater / sjekk med Oxfmt

### Backend

- `dotnet build backend/Api.sln`
