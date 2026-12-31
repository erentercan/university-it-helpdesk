#!/usr/bin/env bash
# Only ever touches fresh, disposable Docker volumes on a local test host.
set -euo pipefail
candidate=${1:?candidate image}
previous=${2:?previous image}
tmp=$(mktemp -d)
vol=$(docker volume create)
restored=
cid=
cleanup() {
  if [[ -n "$cid" ]]; then docker logs "$cid"; docker rm -f "$cid"; fi
  docker volume rm "$vol"
  if [[ -n "$restored" ]]; then docker volume rm "$restored"; fi
  rm -rf "$tmp"
}
trap cleanup EXIT
start() {
  cid=$(docker run -d -v "$2:/data" -p 127.0.0.1::8080 "$1")
  url=http://$(docker port "$cid" 8080/tcp)
  for i in {1..45}; do
    if [[ $(docker inspect -f '{{.State.Health.Status}}' "$cid") == healthy ]]; then
      echo "Healthy $1 on $url"
      curl -fsS "$url/health" | jq -e '.status=="ok"'
      return
    fi
    sleep 1
  done
  return 1
}
stop() {
  docker stop "$cid"
  docker logs "$cid"
  docker rm "$cid"
  cid=
}
seed() {
  curl -fsS -H 'Content-Type: application/json' -d '{"title":"Synthetic WiFi","category":"Network","description":"Lab only"}' "$url/tickets" | jq -er '.id'
}
verify() {
  curl -fsS "$url/tickets/$1" | jq -e --arg id "$1" '.id==$id and .status=="Open" and .title=="Synthetic WiFi" and .assigneeId==null'
}
# Recreate the pre-assignment schema and one synthetic row.
python3 - "$tmp/legacy.db" <<'PY'
import sqlite3, sys
with sqlite3.connect(sys.argv[1]) as db:
    db.execute("""CREATE TABLE Tickets(Id TEXT PRIMARY KEY, Title TEXT NOT NULL,
        Description TEXT NOT NULL, Category TEXT NOT NULL, Status TEXT NOT NULL,
        CreatedAtUtc TEXT NOT NULL, RequesterId TEXT NULL)""")
    db.execute("""INSERT INTO Tickets VALUES('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
        'Synthetic WiFi','Lab only','Network','Open','2026-01-01T00:00:00.0000000+00:00',NULL)""")
PY
docker run --rm -i -v "$vol:/data" --entrypoint sh "$candidate" -c 'cat > /data/helpdesk.db' < "$tmp/legacy.db"
legacy=aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa
start "$previous" "$vol"
verify "$legacy"
before=$(seed)
stop
docker run --rm -v "$vol:/data:ro" --entrypoint tar "$previous" -C /data -cf - . > "$tmp/backup.tar"
(cd "$tmp"; sha256sum backup.tar > backup.sha256)
start "$candidate" "$vol"
verify "$legacy"
verify "$before"
after=$(seed)
verify "$after"
code=$(curl -sS -o /dev/null -w '%{http_code}' -X PUT -H 'Content-Type: application/json' -d '{"value":"tech-01"}' "$url/tickets/$before/assignment")
echo "Production assignment HTTP $code"
[[ "$code" == 403 ]]
verify "$before"
stop
start "$candidate" "$vol"
verify "$after"
stop
echo 'Controlled failure exercise: reject a corrupted archive before restore'
(cd "$tmp"
 cp backup.tar damaged.tar
 printf x >> damaged.tar
 sed 's/backup.tar/damaged.tar/' backup.sha256 > damaged.sha256
 if sha256sum -c damaged.sha256; then exit 1; fi
 sha256sum -c backup.sha256)
restored=$(docker volume create)
docker run --rm -i -v "$restored:/data" --entrypoint tar "$previous" -C /data -xf - < "$tmp/backup.tar"
start "$previous" "$restored"
verify "$legacy"
verify "$before"
[[ $(curl -sS -o /dev/null -w '%{http_code}' "$url/tickets/$after") == 404 ]]
stop
echo "Rollback passed: kept $legacy and $before, excluded $after"
