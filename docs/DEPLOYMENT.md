# Private delivery and recovery (#11)

Use a trusted local Linux Docker engine with Compose v2, Bash, curl, jq,
Python 3 and GNU coreutils. Use synthetic tickets only. Keep the host private
and never forward the port. The MVP lacks read authorization. Production
ignores DemoRole and rejects assignment/status writes (#4). Development
roles simulate staff for local testing only. No credentials are needed.

## Independent setup

A second student should start in a clean checkout at the reviewed revision.
Record UTC time, tester, OS, git rev-parse HEAD, docker version, docker compose
version, first attempt including failures, corrections and actual output in
the PR. Keep terminal logs free of secrets. From the repo root run

```bash
export REVISION=$(git rev-parse HEAD)
export HELPDESK_IMAGE=helpdesk:$REVISION
docker compose -p desk11 up -d --build --wait
curl -fsS http://127.0.0.1:18080/health
URL=http://127.0.0.1:18080/tickets
ID=$(curl -fsS -H 'Content-Type: application/json' -d '{"title":"Lab WiFi","description":"Synthetic","category":"Network"}' "$URL" | jq -er .id)
docker compose -p desk11 down
docker compose -p desk11 up -d --no-build --wait
curl -fsS "$URL/$ID" | jq -e --arg id "$ID" '.id==$id and .status=="Open"'
docker compose -p desk11 logs web
```

Expect health ok and the same open ticket after recreation. Check /Dashboard
and /Tickets in the browser. Health alone only checks HTTP. The named volume
desk11_tickets persists /data/helpdesk.db. To reset a disposable lab only,
run `docker compose -p desk11 down -v` (deletes all lab tickets) and repeat
the seed steps. Use a different project name if desk11 already holds data.

## Release and rollback

CI uploads TRX and recovery logs under Actions. Only after successful checks
does it publish helpdesk-<SHA> for the tested commit (PR merge SHA or main
push SHA). Download and unzip that artifact, run
`sha256sum -c helpdesk.sha256 && docker load -i helpdesk.tar.gz`, export
HELPDESK_IMAGE=helpdesk:<SHA> with the actual SHA, then use the same
Compose project with up -d --no-build --wait. Retain both known-good and
candidate artifacts and checksums before CI retention expires.

For the disposable rehearsal run
`bash ops/recovery.sh helpdesk:<candidate> helpdesk:<previous>`.
CI rebuilds the base source with the current packaging recipe. It exercises
the nullable AssigneeId upgrade on the previous app, verifies candidate
reads, a denied staff write, persistence and a controlled checksum failure.
The damaged copy must fail verification. The intact backup must pass.
The previous image is then started on a separate restored volume.
This is an isolated failure exercise, not an actual CI outage.

For a local upgrade, block writes, record known ticket IDs and the old SHA,
and stop the old service before copying the complete volume, including any
SQLite sidecars. Run from the same shell with HELPDESK_IMAGE set to the
known-good image. Keep backups outside the checkout.

```bash
set -e
old=$HELPDESK_IMAGE
backup=$(mktemp -d)
echo "$backup"
docker compose -p desk11 stop web
docker volume inspect desk11_tickets >/dev/null
docker run --rm -v desk11_tickets:/data:ro --entrypoint tar "$old" -C /data -cf - . > "$backup/db.tar"
(cd "$backup" && sha256sum db.tar > db.sha256)
```

Deploy the candidate as above. If smoke checks fail, stop it, preserve
its volume for diagnosis and restore into a fresh volume. Never assume an
older binary can read a newer schema. This loses writes since the snapshot.

```bash
docker compose -p desk11 down
(cd "$backup" && sha256sum -c db.sha256)
fresh=$(docker volume create)
docker run --rm -i -v "$fresh:/data" --entrypoint tar "$old" -C /data -xf - < "$backup/db.tar"
docker run -d -p 127.0.0.1:18080:8080 -v "$fresh:/data" "$old"
```

Record the returned container ID and volume name. Wait for healthy status,
repeat the GET checks against the recorded IDs and verify dashboard counts
before resuming. Keep the recovered container separate until the team maps
Compose to the restored volume. Do not restart the failed volume.

Prepared with Codex assistance. CI logs, a real second-student setup record
and peer review must be attached separately before closing #11.
