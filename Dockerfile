FROM node:22-alpine AS frontend
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS backend
WORKDIR /src
COPY backend/ backend/
RUN dotnet publish backend/src/AiDocumentManager.Api/AiDocumentManager.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DataProtection__KeysDirectory=/keys
COPY --from=backend /app/publish ./
COPY --from=frontend /src/frontend/dist/frontend/browser ./wwwroot
RUN mkdir -p /keys && chown -R app:app /keys
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "AiDocumentManager.Api.dll"]
