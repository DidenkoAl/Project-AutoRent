#!/usr/bin/env bash
# Развёртывание (и обновление) AutoRent на сервере. Запуск с компьютера разработчика:
#   ssh -i ~/.ssh/id_ed25519_deploy sharpdeploy@85.198.96.88 'bash -s' < deploy/server_deploy.sh
# Скрипт меняет только ресурсы проекта autorent: папку ~/autorent, контейнер autorent-web-1,
# сеть autorent_proxy, том autorent_data и образы autorent-web:*. Порты наружу не публикуются.
set -euo pipefail
REPO=https://github.com/DidenkoAl/Project-AutoRent.git
BASE="$HOME/autorent"
C=autorent-web-1
sec(){ echo; echo "======== $* ========"; }

# состояние всех остальных контейнеров: до и после деплоя должно совпасть
others(){
  docker ps -aq | xargs -r docker inspect -f '{{.Name}} {{.Id}} {{.State.Status}} started={{.State.StartedAt}} restarts={{.RestartCount}} nets={{range $k,$v := .NetworkSettings.Networks}}{{$k}},{{end}}' \
    | grep -v '^/autorent-' | sort || true
}

sec "server"; hostname; uname -m; date -u
mkdir -p "$BASE/releases"
others > "$BASE/others_before.txt"

sec "release (branch deploy, built by GitHub Actions)"
REL="$BASE/releases/$(date +%Y%m%d-%H%M%S)"
git clone -q --depth 1 -b deploy "$REPO" "$REL"
SRC=$(cat "$REL/SOURCE_COMMIT"); TAG=${SRC:0:7}
echo "release dir:   $REL"
echo "source commit: $SRC"
du -sh "$REL/app"

sec "secrets (~/autorent/.env)"
if [ ! -f "$BASE/.env" ]; then
  PASS=$(head -c 12 /dev/urandom | base64 | tr '+/' 'Kz')
  ( umask 077; printf 'Admin__Password=%s\n' "$PASS" > "$BASE/.env" )
  echo "создан .env (права 600); вход в панель: логин admin, пароль $PASS"
else
  echo ".env уже есть, пароль не меняется"
fi
ls -l "$BASE/.env"

sec "build image autorent-web:$TAG"
cd "$REL"
export AUTORENT_TAG=$TAG
docker compose --progress plain -p autorent -f "$REL/compose.yaml" build --pull

sec "start"
[ -f "$BASE/CURRENT" ] && { cp "$BASE/CURRENT" "$BASE/PREVIOUS"; cp "$BASE/CURRENT_TAG" "$BASE/PREVIOUS_TAG"; }
docker compose -p autorent -f "$REL/compose.yaml" up -d --no-build
echo "$REL" > "$BASE/CURRENT"; echo "$TAG" > "$BASE/CURRENT_TAG"

sec "health"
s=none
for _ in $(seq 1 40); do
  s=$(docker inspect -f '{{.State.Health.Status}}' "$C" 2>/dev/null || echo none)
  [ "$s" = healthy ] && break
  sleep 3
done
echo "docker health: $s"
req(){  # запрос изнутри контейнера: путь
  docker exec "$C" bash -c "exec 3<>/dev/tcp/127.0.0.1/8080; printf 'GET $1 HTTP/1.1\r\nHost: autorent.space\r\nX-Forwarded-Proto: https\r\nConnection: close\r\n\r\n' >&3; cat <&3"
}
echo "--- GET /health"; req /health | sed -n '1p;$p' || true
echo; echo "--- GET /";  req / | grep -E '^HTTP/|<title>' || true
echo "--- GET /Cars";      req /Cars | grep -E '^HTTP/' || true
echo "--- как его увидит прокси: http://autorent-app:8080/health из сети autorent_proxy"
docker run --rm --network autorent_proxy --entrypoint bash "autorent-web:$TAG" -c \
  "exec 3<>/dev/tcp/autorent-app/8080; printf 'GET /health HTTP/1.1\r\nHost: autorent.space\r\nConnection: close\r\n\r\n' >&3; head -n1 <&3" \
  || echo "НЕ ДОСТУПЕН по имени autorent-app"

sec "logs (last 30 lines)"
docker logs --tail 30 "$C" 2>&1

sec "resources"
docker compose -p autorent -f "$REL/compose.yaml" ps
docker network ls --filter name=autorent_
docker volume ls --filter name=autorent_
docker images autorent-web
docker stats --no-stream --format 'mem {{.MemUsage}}  cpu {{.CPUPerc}}' "$C"

sec "other containers"
others > "$BASE/others_after.txt"
if diff "$BASE/others_before.txt" "$BASE/others_after.txt"; then
  echo "OK: остальные контейнеры не изменились ($(wc -l < "$BASE/others_after.txt") шт.)"
else
  echo "ВНИМАНИЕ: состояние остальных контейнеров изменилось (см. diff выше)"
fi
docker compose ls

[ "$s" = healthy ] && echo "DEPLOY OK: $TAG" || { echo "DEPLOY FAILED: контейнер не стал healthy"; exit 1; }
