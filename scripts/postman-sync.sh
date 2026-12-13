#!/usr/bin/env bash
# Sync the ServiceDesk API to the "ServiceDesk" Postman workspace (and the frontend's API types).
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

echo "→ Regenerating frontend API types (frontend/src/lib/api/schema.d.ts)"
(cd frontend && pnpm -s gen:api)

echo "→ Linting spec"
postman spec lint "$SPEC"

echo "→ Regenerating collection from spec"
# Rebuild from scratch so requests for removed endpoints disappear too: `spec sync` and
# `generate --force` only add/overwrite. The cloud collection ID lives in
# .postman/resources.yaml (keyed by this folder path), so deleting the folder keeps the link.
rm -rf "$COLLECTION"
postman spec generate collection "$SPEC" -n "ServiceDesk API" --folder-strategy Tags

# Postman-only additions that an OpenAPI spec can't express. Auth itself comes from the spec:
# [Authorize] endpoints are generated with bearer auth using {{bearerToken}}.
#
# The CLI's `collection request update --scripts` can't select requests whose names contain "/"
# (generated names are the paths, e.g. "/api/Auth/login"), so the scripts block is appended to
# the request YAML directly. JSON strings are valid YAML, so the code is embedded with JSON.stringify.
attach_script() { # <request.yaml> <event: afterResponse|beforeRequest> <script.js>
	local request="$COLLECTION/$1"
	[[ -f "$request" ]] || { echo "✗ $request not found (endpoint renamed?)" >&2; exit 1; }
	node -e '
		const fs = require("fs");
		const [file, type, script] = process.argv.slice(1);
		let yaml = fs.readFileSync(file, "utf8");
		if (/^scripts:/m.test(yaml)) throw new Error(`${file} already has scripts`);
		const code = JSON.stringify(fs.readFileSync(script, "utf8"));
		yaml = yaml.replace(/\n?$/, "\n") +
			`scripts:\n  - type: ${type}\n    code: ${code}\n    language: text/javascript\n`;
		fs.writeFileSync(file, yaml);
	' "$request" "$2" "$3"
	echo "  $1 ← $3 ($2)"
}

echo "→ Attaching scripts"
attach_script "Auth/-api-Auth-login.request.yaml" afterResponse scripts/postman/login.test.js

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
