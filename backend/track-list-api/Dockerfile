# ── Build stage ──
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
ARG PROJ_PATH="./track-list-api.csproj"
WORKDIR /src

COPY "track-list-api.csproj" .
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet restore $PROJ_PATH --runtime linux-musl-x64

COPY . .
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet build $PROJ_PATH -c $BUILD_CONFIGURATION -o /app/build --no-restore

# ── Publish stage ──
FROM build AS publish
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish $PROJ_PATH \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --runtime linux-musl-x64 \
    --self-contained false \
    /p:UseAppHost=false \
    /p:PublishTrimmed=false

# ── Runtime stage (hardened) ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final

# Security: non-root user
RUN addgroup -S appgroup && adduser -S appuser -G appgroup

WORKDIR /app
COPY --from=publish /app/publish .
RUN chown -R appuser:appgroup /app

# Performance: server GC. Diagnostics are disabled by default for self-host hardening.
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_EnableDiagnostics=0
ENV DOTNET_gcServer=1

EXPOSE 8080

# Drop to the unprivileged user at image level. Doing it here rather than via
# su-exec at runtime means the container never starts as root, so it works under
# `cap_drop: ALL` (dropping privileges at runtime would need CAP_SETUID/SETGID).
USER appuser

ENTRYPOINT ["dotnet", "track-list-api.dll"]
