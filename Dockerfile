FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY src/HelpDesk.Web/HelpDesk.Web.csproj ./
RUN dotnet restore HelpDesk.Web.csproj
COPY src/HelpDesk.Web/ ./
RUN dotnet publish HelpDesk.Web.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
ARG REVISION=local
LABEL org.opencontainers.image.revision=$REVISION
WORKDIR /app
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* && mkdir /data && chown app:app /data
COPY --from=build /out/ ./
ENV ASPNETCORE_HTTP_PORTS=8080 ASPNETCORE_ENVIRONMENT=Production HelpDesk__DatabasePath=/data/helpdesk.db
USER app
HEALTHCHECK --interval=3s --timeout=2s --retries=10 CMD curl -fsS http://127.0.0.1:8080/health || exit 1
ENTRYPOINT ["dotnet", "HelpDesk.Web.dll"]
