# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project: FoodCookingSoul

A recipe analysis web app that maps dishes onto the **Salt / Fat / Acid / Heat** compass — the four elemental forces from Samin Nosrat's framework. Users and restaurants log in via Google or Apple OAuth, enter recipes, and receive an interactive SFAH visualization. An LLM-powered conversation layer probes cooking style and personal taste.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend API | ASP.NET Core 8 Web API (C#) |
| Relational DB | PostgreSQL (recipes, users, ingredients, techniques) |
| Document DB | MongoDB (LLM conversation history, analysis snapshots) |
| Frontend | React 18 + TypeScript + Vite |
| Auth | ASP.NET Core Identity + OAuth (Google, Apple) |
| LLM | OpenAI GPT-4o via a thin service wrapper |
| ORM | Entity Framework Core 8 (PostgreSQL) + MongoDB .NET Driver |

---

## Repository Layout

```
FoodCookingSoul/
├── src/
│   ├── Api/                        # ASP.NET Core Web API
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   └── Api.csproj
│   ├── Application/                # Use cases / business logic (no framework deps)
│   │   ├── Recipes/
│   │   ├── Analysis/
│   │   ├── Users/
│   │   └── Application.csproj
│   ├── Domain/                     # Core entities, value objects, enums
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   └── Domain.csproj
│   ├── Infrastructure/             # EF Core, MongoDB, OpenAI client, OAuth
│   │   ├── Persistence/
│   │   │   ├── Postgres/           # EF Core DbContext + migrations
│   │   │   └── Mongo/              # MongoDB collections
│   │   ├── LLM/                    # OpenAI service wrapper
│   │   └── Infrastructure.csproj
│   └── Web/                        # React frontend (Vite)
│       ├── src/
│       │   ├── pages/
│       │   │   ├── Landing.tsx
│       │   │   ├── Login.tsx
│       │   │   ├── RecipeForm.tsx
│       │   │   └── RecipeAnalysis.tsx
│       │   ├── components/
│       │   │   └── SfahCompass/    # SVG/canvas SFAH visualization
│       │   ├── hooks/
│       │   └── api/                # React Query + typed fetch client
│       └── package.json
├── tests/
│   ├── Unit/
│   ├── Integration/
│   └── E2E/
├── docker-compose.yml              # Postgres + MongoDB for local dev
└── FoodCookingSoul.slnx
```

---

## Development Commands

### Backend (.NET)

```bash
# Restore dependencies
dotnet restore FoodCookingSoul.slnx

# Build
dotnet build FoodCookingSoul.slnx

# Run API (from repo root)
dotnet run --project src/Api

# Run all tests
dotnet test

# Run a single test project
dotnet test tests/Unit

# Run a specific test
dotnet test tests/Unit --filter "FullyQualifiedName~RecipeAnalysisTests"

# Add an EF Core migration
dotnet ef migrations add <MigrationName> --project src/Infrastructure --startup-project src/Api

# Apply migrations
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

### Frontend (React)

```bash
cd src/Web

# Install dependencies
npm install

# Dev server (proxies /api to localhost:5000)
npm run dev

# Type-check
npm run type-check

# Lint
npm run lint

# Build
npm run build

# Run tests
npm test
```

### Local infrastructure

```bash
# Start Postgres + MongoDB
docker compose up -d

# Stop
docker compose down
```

---

## Architecture Overview

### Clean Architecture layers

The backend follows Clean Architecture. Dependency direction: `Api → Application → Domain`. `Infrastructure` implements interfaces defined in `Application`; it is injected at startup in `Api`.

- **Domain** owns `Recipe`, `Ingredient`, `Technique`, `User`, `SfahScore` (value object with Salt/Fat/Acid/Heat floats 0–1), and `AccountType` enum (`Consumer | Restaurant`).
- **Application** contains use-case handlers (MediatR pattern recommended). Key use cases: `SubmitRecipe`, `AnalyzeRecipe`, `StartConversation`, `ContinueConversation`.
- **Infrastructure** holds all I/O: EF Core `AppDbContext` (Postgres), MongoDB `IConversationRepository`, and `OpenAiAnalysisService`.

### Database split rationale

- **PostgreSQL** holds the structured, relational data: users, recipes, ingredients, techniques, ingredient↔SFAH mappings, recipe↔ingredient join table.
- **MongoDB** holds free-form / evolving data: LLM conversation threads (each message is a document), and cached analysis result documents (so re-analysis is cheap).

### SFAH analysis pipeline

1. User submits recipe (ingredients + techniques + free-text method).
2. `AnalyzeRecipe` handler resolves each ingredient and technique against the `IngredientSfahProfile` and `TechniqueSfahProfile` tables to produce a weighted `SfahScore`.
3. Unknown ingredients/techniques are passed to `OpenAiAnalysisService` which returns a score + reasoning; the result is cached back to MongoDB.
4. The final `SfahScore` (four floats) is stored on the `RecipeAnalysis` entity and returned to the frontend.

### LLM wrapper

`OpenAiAnalysisService` in `Infrastructure/LLM/` wraps the OpenAI Chat Completions API. It is responsible for:
- **Analysis mode**: given ingredients + techniques, return `SfahScore` as JSON.
- **Conversation mode**: maintain a thread of probing questions about how the user cooks the dish and their preferences. Conversation history is stored in MongoDB and passed back as the `messages` array each call.

The service must never leak the raw system prompt to the API response layer.

### Auth flow

ASP.NET Core Identity handles session/JWT issuance. Google and Apple are registered as external OAuth providers. On first sign-in the user selects account type (`Consumer` or `Restaurant`); this is stored in the `Users` table and included in the JWT claims.

The React frontend stores the JWT in memory (not localStorage). The Vite dev proxy forwards `/api/*` and `/auth/*` to the .NET API.

### SFAH Compass visualization

The compass is a custom SVG (or Canvas) component in `src/Web/src/components/SfahCompass/`. It receives a `SfahScore` prop and renders four axes radiating from a center point — a radar/spider chart variant. Consider using D3.js for the animated fill. Each axis is labeled and color-coded: Salt (blue), Fat (gold), Acid (green), Heat (red).

---

## Key Domain Concepts

- **SfahScore**: four independent 0–1 floats. A recipe can be high in multiple dimensions simultaneously.
- **IngredientSfahProfile**: many-to-many between `Ingredient` and `SfahDimension` with a `weight` float and optional `notes`.
- **TechniqueSfahProfile**: same shape as above for cooking techniques (e.g. "caramelizing" → Fat + Heat).
- **AccountType**: `Consumer` and `Restaurant` share the same `User` entity; restaurants get additional fields (`restaurantName`, `cuisineType`).

---

## Environment Variables

The API reads from `appsettings.json` / environment. Required:

```
ConnectionStrings__Postgres      # postgres connection string
ConnectionStrings__Mongo         # mongodb connection string
OpenAI__ApiKey
Auth__Google__ClientId
Auth__Google__ClientSecret
Auth__Apple__ClientId
Auth__Apple__TeamId
Auth__Apple__KeyId
Auth__Apple__PrivateKey
Jwt__Secret
Jwt__Issuer
Jwt__Audience
```

Never commit secrets; use `dotnet user-secrets` locally.
