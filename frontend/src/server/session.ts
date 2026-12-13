import { redirect } from "@tanstack/react-router";
import {
	deleteCookie,
	getCookie,
	setCookie,
} from "@tanstack/react-start/server";
import { createApiClient } from "#/lib/api/client";

// Server-only helpers. Import them only from server function handlers.

/** httpOnly cookie that holds the API's JWT. JavaScript in the browser can't read it. */
const SESSION_COOKIE = "sd_session";

export function getSessionToken() {
	return getCookie(SESSION_COOKIE);
}

export function setSessionToken(token: string, expiresAt: string) {
	setCookie(SESSION_COOKIE, token, {
		httpOnly: true,
		sameSite: "lax",
		// Browsers accept Secure cookies on http://localhost, so this also works for the Docker setup.
		secure: process.env.NODE_ENV === "production",
		path: "/",
		expires: new Date(expiresAt),
	});
}

export function clearSessionToken() {
	deleteCookie(SESSION_COOKIE, { path: "/" });
}

/** API client authenticated as the current user, or a redirect to /login if there's no session. */
export function getAuthedApiClient() {
	const token = getSessionToken();
	if (!token) throw redirect({ to: "/login" });
	return createApiClient(token);
}

/**
 * Turns a failed API response into what the router understands:
 * 401 → session is over, back to /login; anything else → an error for the route's errorComponent.
 */
export function throwApiError(response: Response): never {
	if (response.status === 401) {
		clearSessionToken();
		throw redirect({ to: "/login" });
	}
	if (response.status === 403) {
		throw new Error("You don't have permission to do that.");
	}
	throw new Error(`The server returned an error (HTTP ${response.status}).`);
}
