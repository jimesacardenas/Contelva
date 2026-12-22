# Build context: repository root.
FROM node:24-bookworm-slim AS node

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# The ABP CLI needs Node.js to copy the login page libraries into wwwroot/libs.
COPY --from=node /usr/local/bin/node /usr/local/bin/
COPY --from=node /usr/local/lib/node_modules /usr/local/lib/node_modules
COPY --from=node /opt /opt
RUN ln -s /usr/local/lib/node_modules/npm/bin/npm-cli.js /usr/local/bin/npm \
    && ln -s /usr/local/lib/node_modules/npm/bin/npx-cli.js /usr/local/bin/npx \
    && ln -s /opt/yarn-*/bin/yarn /usr/local/bin/yarn \
    && dotnet tool install Volo.Abp.Cli --version 10.6.1 --tool-path /tools

COPY NuGet.Config common.props ./
COPY Contelva/Contelva.csproj Contelva/
RUN --mount=type=cache,target=/root/.nuget/packages dotnet restore Contelva

COPY Contelva/package.json Contelva/yarn.lock Contelva/abp.resourcemapping.js Contelva/
RUN cd Contelva && /tools/abp install-libs && test -d wwwroot/libs/jquery

COPY Contelva Contelva
RUN --mount=type=cache,target=/root/.nuget/packages dotnet publish Contelva -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p Logs /keys && chown "$APP_UID" Logs /keys
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Contelva.dll"]
