#!/usr/bin/env bash
# Маршрут autorent.space в общем Caddy (polycare-caddy-1). Выполняет владелец сервера от root:
#   sudo bash caddy_autorent_route.sh            # добавить маршрут
#   sudo bash caddy_autorent_route.sh rollback   # убрать только этот маршрут
# Что делает: резервная копия Caddyfile -> проверка новой конфигурации (caddy validate) ->
# подключение Caddy к сети autorent_proxy (контейнер не пересоздаётся) -> дописывание блока
# в тот же файл (in place: файл примонтирован в контейнер) -> caddy reload (graceful).
# Другие домены, контейнеры и сети не затрагиваются.
set -euo pipefail
CADDY=polycare-caddy-1
FILE=/opt/polycare/current/deploy/Caddyfile
NET=autorent_proxy
BEGIN='# >>> autorent.space (AutoRent, Диденко А.Д.)'
END='# <<< autorent.space'
BLOCK="
$BEGIN
autorent.space {
	encode zstd gzip
	reverse_proxy autorent-app:8080
}

www.autorent.space {
	redir https://autorent.space{uri} 308
}
$END"

validate(){  # проверка кандидата внутри контейнера Caddy, рабочая конфигурация не меняется
  docker exec -i "$CADDY" sh -c 'cat > /tmp/Caddyfile.autorent && caddy validate --config /tmp/Caddyfile.autorent --adapter caddyfile; rc=$?; rm -f /tmp/Caddyfile.autorent; exit $rc'
}
reload(){ docker exec "$CADDY" caddy reload --config /etc/caddy/Caddyfile --adapter caddyfile; }

BACKUP="$FILE.bak-autorent-$(date +%Y%m%d-%H%M%S)"
cp -p "$FILE" "$BACKUP"; echo "резервная копия: $BACKUP"

if [ "${1:-add}" = rollback ]; then
  NEW=$(sed "/^# >>> autorent.space/,/^# <<< autorent.space/d" "$FILE")
  printf '%s\n' "$NEW" | validate
  printf '%s\n' "$NEW" > "$FILE"          # тот же inode
  reload
  docker network disconnect "$NET" "$CADDY" 2>/dev/null || true
  echo "маршрут autorent.space убран"; exit 0
fi

grep -q '^# >>> autorent.space' "$FILE" && { echo "маршрут уже добавлен"; exit 0; }
docker network inspect "$NET" >/dev/null   # сеть создаётся деплоем AutoRent
{ cat "$FILE"; printf '%s\n' "$BLOCK"; } | validate
docker network inspect "$NET" -f '{{range .Containers}}{{.Name}} {{end}}' | grep -qw "$CADDY" \
  || docker network connect "$NET" "$CADDY"
printf '%s\n' "$BLOCK" >> "$FILE"
if ! reload; then
  cat "$BACKUP" > "$FILE"; reload || true
  docker network disconnect "$NET" "$CADDY" || true
  echo "ОШИБКА reload — Caddyfile восстановлен из копии"; exit 1
fi
sleep 5
docker exec "$CADDY" wget -qO- http://autorent-app:8080/health || echo "прокси не видит autorent-app:8080"; echo
docker logs --since 1m "$CADDY" 2>&1 | grep -i 'autorent' | tail -n 5 || true
echo "готово: https://autorent.space (сертификат Caddy получит автоматически)"
