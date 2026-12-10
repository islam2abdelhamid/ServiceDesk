#!/usr/bin/env bash
# Sync the ServiceDesk API to the "ServiceDesk" Postman workspace.
#
#   1. Export the OpenAPI spec from the running API  -> postman/specs/servicedesk-api.json
#   2. Regenerate the "ServiceDesk API" collection from that spec
#   3. Push spec, collection and environments to Postman (create/update only, no deletes)
#
# Requirements: the API must be running (docker compose up -d, or dotnet run), and the
# Postman CLI must be logged in (postman login).
#
# Usage: scripts/postman-sync.sh            # API at http://localhost:5036
#        API_URL=http://localhost:5000 scripts/postman-sync.sh
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

API_URL="${API_URL:-http://localhost:5036}"
SPEC="postman/specs/servicedesk-api.json"
COLLECTION="postman/collections/ServiceDesk API"

echo "→ Exporting OpenAPI spec from $API_URL"
curl -sf "$API_URL/swagger/v1/swagger.json" -o /dev/null \
	|| { echo "✗ API not reachable at $API_URL. Start it first (docker compose up -d)." >&2; exit 1; }

curl -sf "$API_URL/swagger/v1/swagger.json" | node -e '
	let s = "";
	process.stdin.on("data", (d) => (s += d)).on("end", () => {
		const spec = JSON.parse(s);
		spec.servers = [{ url: "http://localhost:5036", description: "Local" }];
		process.stdout.write(JSON.stringify(spec, null, 2) + "\n");
	});
' > "$SPEC"

echo "→ Linting spec"
postman spec lint "$SPEC"

echo "→ Regenerating collection from spec"
# Rebuild from scratch so requests for removed endpoints disappear too: `spec sync` and
# `generate --force` only add/overwrite. The cloud collection ID lives in
# .postman/resources.yaml (keyed by this folder path), so deleting the folder keeps the link.
rm -rf "$COLLECTION"
postman spec generate collection "$SPEC" -n "ServiceDesk API" --folder-strategy Tags

echo "→ Changes vs Postman cloud"
postman workspace diff

echo "→ Pushing to Postman"
# Retry once: spec updates sometimes return a transient HTTP 403 just after a change.
push_ok() {
	local out
	out="$(postman workspace push -y 2>&1)" || { echo "$out"; return 1; }
	echo "$out"
	! grep -qE 'Errors: [1-9]' <<<"$out"
}
if ! push_ok; then
	echo "→ Retrying push"
	sleep 3
	push_ok || { echo "✗ Push failed" >&2; exit 1; }
fi

echo "✓ Synced. Commit postman/ and .postman/ to keep the repo in step."
