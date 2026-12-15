# Сборка и запуск AutoRent в контейнере (собственный сервер с Docker, а также Render, Railway, Fly.io и др.)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY AutoRent.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .

# база данных SQLite и ключи защиты cookie — в папке App_Data (на сервере это том Docker)
RUN mkdir -p /app/App_Data/keys && chown -R $APP_UID:$APP_UID /app/App_Data
ENV ConnectionStrings__AutoRentDb="Data Source=/app/App_Data/autorent.db;Foreign Keys=True" \
    DataProtection__KeysPath=/app/App_Data/keys \
    PORT=8080
VOLUME /app/App_Data

# приложение работает от непривилегированного пользователя образа
USER $APP_UID
EXPOSE 8080

# проверка работоспособности: GET /health должен вернуть 200 (bash есть в образе, curl — нет)
HEALTHCHECK --interval=30s --timeout=5s --start-period=60s --start-interval=3s --retries=3 \
  CMD ["bash", "-c", "exec 3<>/dev/tcp/127.0.0.1/${PORT:-8080} && printf 'GET /health HTTP/1.1\\r\\nHost: localhost\\r\\nConnection: close\\r\\n\\r\\n' >&3 && head -n1 <&3 | grep -q ' 200 '"]

# хостинг может передать порт в переменной PORT (по умолчанию 8080)
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} exec dotnet AutoRent.dll"]
