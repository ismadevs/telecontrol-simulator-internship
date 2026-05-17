# syntax=docker/dockerfile:1.7

# =====================================================================
# Stage 1 — Frontend build
# Produce la build statica del frontend (CRA → cartella "build/")
# che sarà copiata in /app/dist/wwwroot nello stage finale.
# =====================================================================
FROM node:20-alpine AS frontend-build
WORKDIR /fe

# additional_contexts "frontend" è definito in docker-compose-local.yml
# e punta a software/sources/pcr-agent-frontend
COPY --from=frontend package.json package-lock.json ./
RUN npm ci

COPY --from=frontend . ./
RUN npm run build

# =====================================================================
# Stage 2 — Backend build
# Compila e pubblica il backend .NET in /app/publish
# =====================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /src

COPY pcr-agent-backend.csproj ./
RUN dotnet restore pcr-agent-backend.csproj

COPY . ./
RUN dotnet publish pcr-agent-backend.csproj -c Release -o /app/publish /p:UseAppHost=false

# =====================================================================
# Stage 3 — Runtime
# Layout finale:
#   /app/dist/
#     ├── bin/      ← output di dotnet publish (ContentRoot)
#     └── wwwroot/  ← build statica del frontend (servita dal backend)
# =====================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

# Gli artefatti immutabili vivono in /build/dist (dentro l'immagine).
# All'avvio vengono sincronizzati in /app/dist, che è la directory
# montata come bind volume dall'host (vedi docker-compose-local.yml).
COPY --from=backend-build /app/publish /build/dist/bin/
COPY --from=frontend-build /fe/build /build/dist/wwwroot/

WORKDIR /app/dist/bin

ENV ASPNETCORE_URLS=http://+:5096
ENV ASPNETCORE_ENVIRONMENT=Development

EXPOSE 5096

# Sync /build/dist → /app/dist all'avvio, poi lancia il backend.
ENTRYPOINT ["/bin/sh", "-c", "rm -rf /app/dist/bin /app/dist/wwwroot && mkdir -p /app/dist && cp -r /build/dist/. /app/dist/ && cd /app/dist/bin && exec dotnet pcr-agent-backend.dll"]
