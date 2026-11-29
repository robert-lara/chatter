FROM node:24-alpine AS web
WORKDIR /web
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
WORKDIR /src
COPY backend/ ./
RUN dotnet publish src/Chatter.Api/Chatter.Api.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=api /out ./
COPY --from=web /web/dist/chatter-ui/browser ./wwwroot
ENV ASPNETCORE_URLS=http://+:8080 \
    DataProtection__KeysPath=/keys
RUN mkdir /keys && chown $APP_UID /keys
USER $APP_UID
EXPOSE 8080
VOLUME /keys
ENTRYPOINT ["dotnet", "Chatter.Api.dll"]
