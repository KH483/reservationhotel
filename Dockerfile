# ─── Stage 1 : Build ───────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copier le fichier projet et restaurer les dépendances (layer cache)
COPY reservationhotel.csproj ./
RUN dotnet restore reservationhotel.csproj

# Copier le reste du code source
COPY . .

# Build en Release
RUN dotnet build reservationhotel.csproj -c Release -o /app/build

# Publier
RUN dotnet publish reservationhotel.csproj -c Release -o /app/publish --no-restore

# ─── Stage 2 : Runtime ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Créer un utilisateur non-root pour la sécurité
RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser

# Copier les artefacts publiés
COPY --from=build /app/publish .

# Changer le propriétaire
RUN chown -R appuser:appgroup /app

USER appuser

# Exposer le port HTTP
EXPOSE 8080

# Variables d'environnement ASP.NET Core
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "reservationhotel.dll"]
