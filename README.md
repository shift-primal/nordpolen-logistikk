# Nordpolen Logistikk AS

Et internt verktøy for nissene på Nordpolen: registrer barn, logg snille og slemme hendelser, og godkjenn eller avslå ønskelister ut fra hvordan barnet har oppført seg.

**Live:** [npl.haugestol.com](https://npl.haugestol.com/)

## Funksjoner

- **Oversikt:** startsiden viser antall barn, hendelser og godkjente ønsker, hvor mange barn som er snille, under vurdering og slemme, og de siste hendelsene.
- **Barn:** liste over alle barn med status, og et skjema for å registrere nye.
- **Hendelser:** hver hendelse gir mellom -10 og 10 poeng. Summen avgjør statusen: over 0 er snill, 0 er under vurdering og under 0 er slem.
- **Ønsker:** hvert barn har en ønskeliste med prioritet 1–3. Et ønske kan bare godkjennes når barnet har 0 poeng eller mer.

## Stack

- **Backend:** C# / ASP.NET Core (.NET 10, Minimal APIs) + Dapper + PostgreSQL (Neon / `Npgsql`)
- **Frontend:** Vue 3 + TypeScript + Vue Router + Vite + Tailwind CSS v4
- **Tester:** xUnit
- **Linter og formatering (frontend):** Oxlint + Oxfmt
- **Deploy:** Komodo + Docker (compose)

## Struktur

```text
backend/Api/        API-et, én mappe per funksjon under Features/
backend/Api.Tests/  enhetstester for poengsum, alder og godkjenning av ønsker
frontend/           Vue-appen
database/           schema.sql og seed.sql
scripts/            kjører SQL-filene mot databasen
docs/               spesifikasjon og plan for frontend
```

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

Opprett tabellene og testdataene:

```bash
npm run db:reset
```

`db:reset` kjører `database/schema.sql` og så `database/seed.sql`. `schema.sql` sletter tabellene med alle data, så kjør den bare når dere vil starte på nytt.

### 2. Start appen

```bash
npm run dev
```

Starter backend og frontend samtidig. Bruk `npm run api` eller `npm run web` for å starte bare den ene.

- API: `http://localhost:5257`
- OpenAPI / Scalar: `http://localhost:5257/scalar/v1`
- Frontend: `http://localhost:5173` (`/api/*` proxies til `http://localhost:5257`)

## Kommandoer

- `npm run dev`: start backend og frontend
- `npm run api`: start backend (`dotnet run`)
- `npm run web`: start Vite dev-server
- `npm run build`: bygg backend, så type-check og bygg frontend
- `npm run build:api` / `npm run build:web`: bygg bare backend / frontend
- `npm run type-check`: kjør `vue-tsc`
- `npm run lint`: kjør Oxlint
- `npm run format` / `npm run format:check`: formater / sjekk med Oxfmt
- `npm run db:schema`: kjør `database/schema.sql` (sletter tabellene og alle data)
- `npm run db:seed`: kjør `database/seed.sql`
- `npm run db:reset`: kjør begge

## Tester

```bash
dotnet test backend/Api.sln
```

## Deploy

`Dockerfile` bygger frontend og backend til ett image. API-et serverer den ferdige frontenden og sender ukjente stier til `index.html`, slik at Vue Router tar over. Start med Docker Compose:

```bash
docker compose up --build
```

Compose leser `DATABASE_URL` fra `.env` og starter appen på `http://localhost:8080`. Sett `APP_PORT` for å bruke en annen port.

Live-versjonen på [npl.haugestol.com](https://npl.haugestol.com/) kjører på denne måten via Komodo. Den har ingen innlogging, så alle som har lenken kan lese og legge inn data. Ikke skriv inn ekte personopplysninger.

## Team

- [evilimas](https://github.com/evilimas)
- [malinfossum](https://github.com/malinfossum)
- [shift-primal](https://github.com/shift-primal)

## Lisens

[MIT](LICENSE)
