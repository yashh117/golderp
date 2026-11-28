# ── Build ────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY GoldAppV2_CLEAN/GoldAppV2.csproj GoldAppV2_CLEAN/
RUN dotnet restore GoldAppV2_CLEAN/GoldAppV2.csproj
COPY GoldAppV2_CLEAN/ GoldAppV2_CLEAN/
RUN dotnet publish GoldAppV2_CLEAN/GoldAppV2.csproj -c Release -o /app --no-restore

# ── Run ──────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build /app .
# Demo mode: in-memory sample data, no SQL Server required.
ENV DemoMode=true
# Render supplies $PORT; Program.cs binds to it. 8080 is the local default.
ENV PORT=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GoldAppV2.dll"]
