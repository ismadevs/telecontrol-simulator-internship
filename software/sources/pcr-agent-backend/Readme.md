# PCR Agent — Backend

ASP.NET Core Web API for the PCR Agent project. Exposes REST endpoints consumed by the React frontend to retrieve **Apparati**, **Enti** and **Variabili**.

***

## Tech Stack

| Tool | Version | Purpose |
|------|---------|---------|
| .NET | 8 (LTS) | Runtime |
| ASP.NET Core | 8 | Web API framework |
| Swagger / OpenAPI | — | Interactive API documentation |

***

## Project Structure

```
pcr_agent_backend/
├── Program.cs                          # App entry point — services, CORS, HTTP pipeline
├── pcr_agent_backend.csproj            # Project file and NuGet dependencies
├── Properties/
│   └── launchSettings.json             # Local dev ports and environment settings
├── Models/
│   └── Apparato.cs                     # Domain entity (Id, Nome, Tipo)
├── DTOs/
│   └── ApparatoDto.cs                  # API contract exposed to the frontend
└── Controllers/
    └── ApparatiController.cs           # REST controller — GET /api/elencoapparati
```

***

## Architecture

The project follows a **Model → DTO → Controller** pattern:

```
Apparato (Model)        ApparatoDto (DTO)              Frontend
─────────────────       ─────────────────────          ──────────────────
Id, Nome, Tipo    →     Id, Nome, Tipo,          →     "Root 1 (HMR9)"
                        DisplayName (computed)
```

- **Models** represent internal domain entities and will map directly to database tables in future iterations
- **DTOs** define the public API contract — they decouple the internal model from what is sent over the wire
- **Controllers** orchestrate the mapping and return HTTP responses

***

## Getting Started

### Prerequisites

- **.NET 8 SDK** — https://dotnet.microsoft.com/download
- Any IDE: **Visual Studio 2022** (with *ASP.NET and web development* workload) or **VS Code** with the *C# Dev Kit* extension

### Installation

```bash
# Clone the repository
git clone https://github.com/your-org/pcr-agent.git
cd pcr-agent/backend

# Restore NuGet packages
dotnet restore
```

### Running in Development

```bash
dotnet run
```

The API will be available at:

- HTTP → `http://localhost:5096`
- HTTPS → `https://localhost:7096`

> Ports are defined in `Properties/launchSettings.json`.

### Hot Reload

```bash
dotnet watch run
```

Automatically restarts the server on file save.

***

## API Reference

### Apparati

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/elencoapparati` | Returns the full list of Apparati |

**Example response:**

```json
[
  { "id": "a1b2c3...", "nome": "Root 1", "tipo": "HMR9", "displayName": "Root 1 (HMR9)" },
  { "id": "d4e5f6...", "nome": "Root 2", "tipo": "HMR9", "displayName": "Root 2 (HMR9)" },
  { "id": "g7h8i9...", "nome": "Root 3", "tipo": "SIAP", "displayName": "Root 3 (SIAP)" }
]
```

***

## Swagger UI

With the server running, navigate to:

```
http://localhost:5096/swagger
```

Swagger is enabled in development mode only and provides a full interactive interface to explore and test every endpoint without any additional tooling.

***

## CORS Configuration

The frontend runs on `localhost:3000` while the backend runs on `localhost:5096`. Cross-Origin Resource Sharing (CORS) is configured in `Program.cs` to allow the React app to communicate with the API during local development:

```csharp
builder.Services.AddCors(options =>
    options.AddPolicy("AllowReactApp", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()
    )
);

// Must be placed before UseAuthorization() and MapControllers()
app.UseCors("AllowReactApp");
```

> **Note:** the current policy is intentionally permissive for local development. Before any production deployment it must be restricted to the actual frontend origin.

***

## Available Commands

| Command | Description |
|---------|-------------|
| `dotnet restore` | Restore NuGet packages |
| `dotnet build` | Compile without running |
| `dotnet run` | Start the API server |
| `dotnet watch run` | Start with hot reload |

***

## Roadmap

- [ ] Connect to a real database via Entity Framework Core
- [ ] Add endpoints for Enti and Variabili
- [ ] Add authentication / authorisation layer
- [ ] Restrict CORS policy for production