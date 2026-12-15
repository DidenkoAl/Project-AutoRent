#!/usr/bin/env bash
# Откат деплоя AutoRent (только ресурсы проекта autorent). Запуск с компьютера разработчика:
#   ssh -i ~/.ssh/id_ed25519_deploy sharpdeploy@85.198.96.88 'bash -s' < deploy/server_rollback.sh            # на предыдущую версию
#   ssh -i ~/.ssh/id_ed25519_deploy sharpdeploy@85.198.96.88 'bash -s -- remove' < deploy/server_rollback.sh  # убрать сайт полностью
# Перед полным удалением маршрут autorent.space в общем Caddy должен быть убран
# (deploy/caddy_autorent_route.sh rollback, от root) — иначе сеть autorent_proxy занята прокси.
set -euo pipefail
BASE="$HOME/autorent"
MODE="${1:-previous}"

if [ "$MODE" = previous ]; then
  [ -f "$BASE/PREVIOUS" ] || { echo "Предыдущей версии нет — это первый деплой. Для удаления: remove"; exit 1; }
  PREV=$(cat "$BASE/PREVIOUS"); TAG=$(cat "$BASE/PREVIOUS_TAG")
  AUTORENT_TAG=$TAG docker compose -p autorent -f "$PREV/compose.yaml" up -d --no-build
  echo "$PREV" > "$BASE/CURRENT"; echo "$TAG" > "$BASE/CURRENT_TAG"
  echo "Откат на autorent-web:$TAG выполнен (база данных в томе autorent_data сохранена)"
elif [ "$MODE" = remove ]; then
  CUR=$(cat "$BASE/CURRENT")
  AUTORENT_TAG=$(cat "$BASE/CURRENT_TAG") docker compose -p autorent -f "$CUR/compose.yaml" down   # контейнер и сеть autorent_proxy
  docker volume rm autorent_data                                     # база данных сайта
  docker images -q autorent-web | sort -u | xargs -r docker image rm  # образы autorent-web:*
  rm -rf "$BASE"                                                     # релизы и .env
  echo "AutoRent удалён с сервера"
else
  echo "Неизвестный режим: $MODE (previous | remove)"; exit 1
fi
docker ps -a --filter name=autorent --format '{{.Names}} {{.Status}}'
