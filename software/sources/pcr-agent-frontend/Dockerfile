# syntax=docker/dockerfile:1.7

# Build stage
FROM node:20-bookworm-slim AS frontend-build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . ./
RUN npm run build

# Runtime stage — static serve via nginx
FROM nginx:1.27-alpine AS runtime

COPY --from=build /app/build /usr/share/nginx/html

EXPOSE 80
