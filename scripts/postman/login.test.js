// Post-response script for POST /api/Auth/login.
// Attached by scripts/postman-sync.sh after the collection is regenerated; edit it here, not in Postman.
//
// Saves the JWT to the active environment as `bearerToken`. Requests that need auth
// (generated from [Authorize] endpoints) send `Authorization: Bearer {{bearerToken}}`.

pm.test("Login succeeded", () => {
	pm.response.to.have.status(200);
});

if (pm.response.code === 200) {
	const body = pm.response.json();

	pm.test("Response has an access token", () => {
		pm.expect(body.accessToken, "accessToken").to.be.a("string").and.not.empty;
	});

	if (body.accessToken) {
		pm.environment.set("bearerToken", body.accessToken);
		pm.environment.set("bearerTokenExpiresAt", body.expiresAt);
		console.log(`bearerToken saved (expires ${body.expiresAt})`);
	}
} else {
	pm.environment.unset("bearerToken");
	pm.environment.unset("bearerTokenExpiresAt");
}
