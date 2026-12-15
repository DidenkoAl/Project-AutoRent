# Развёртывание AutoRent на сервере

Сайт: **https://autorent.space**. Сервер Ubuntu с Docker и общим обратным прокси Caddy.

## Как устроено

1. GitHub Actions собирает приложение (`dotnet publish`), проверяет Docker-образ (`/health`), выкладывает сборку в ветку `deploy`.
   Сборка на сервере не нужна, поэтому SDK не тратит его память.
2. На сервере `server_deploy.sh` клонирует ветку `deploy` в `~/autorent/releases/<дата>`. Затем он собирает лёгкий образ на `aspnet:8.0` и запускает проект Compose `autorent`.
3. Общий Caddy подключён к сети `autorent_proxy` и проксирует `autorent.space` на `autorent-app:8080`. Маршрут добавляет владелец сервера через `caddy_autorent_route.sh`.

| Ресурс | Имя |
|---|---|
| Проект Compose | `autorent` |
| Контейнер | `autorent-web-1` (сетевое имя `autorent-app`) |
| Сеть | `autorent_proxy` |
| Том (SQLite + ключи cookie) | `autorent_data` |
| Образ | `autorent-web:<коммит>` |
| Папка | `~/autorent` (`releases/`, `.env` с паролем администратора, `CURRENT`, `PREVIOUS`) |

Порты наружу не публикуются. Проверка работоспособности: `GET /health` → `{"status":"ok","database":"ok","cars":15}`.

## Команды (с компьютера разработчика)

```bash
# развёртывание или обновление
ssh -i ~/.ssh/id_ed25519_deploy sharpdeploy@85.198.96.88 'bash -s' < deploy/server_deploy.sh
# откат на предыдущую версию
ssh -i ~/.ssh/id_ed25519_deploy sharpdeploy@85.198.96.88 'bash -s' < deploy/server_rollback.sh
# полное удаление сайта (сначала убрать маршрут Caddy)
ssh -i ~/.ssh/id_ed25519_deploy sharpdeploy@85.198.96.88 'bash -s -- remove' < deploy/server_rollback.sh
```

Маршрут в Caddy настраивает владелец сервера, от root:

```bash
sudo bash caddy_autorent_route.sh            # добавить маршрут
sudo bash caddy_autorent_route.sh rollback   # убрать маршрут
```

Caddyfile лежит в релизе polycare (`/opt/polycare/current/deploy/Caddyfile`), поэтому блок `autorent.space` нужно перенести и в исходники polycare. Сеть `autorent_proxy` тоже нужно добавить в сети сервиса caddy как `external`, иначе при пересоздании прокси маршрут пропадёт.
