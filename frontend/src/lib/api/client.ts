import createClient from "openapi-fetch";
import type { paths } from "./schema";

/**
 * Base URL of the ServiceDesk API, as seen from the frontend *server*.
 * The browser never calls the API directly: server functions do, with the user's JWT.
 * In Docker this is http://api:8080 (set in docker-compose.yml).
 */
const API_URL = process.env.API_URL ?? "http://localhost:5036";

/**
 * fetch that explains network failures. Node's own error is just "fetch failed", with the
 * real reason (ECONNREFUSED, a self-signed certificate after a redirect to https, …) hidden in `cause`.
 */
async function apiFetch(request: Request) {
	try {
		return await fetch(request);
	} catch (error) {
		const cause = error instanceof Error ? error.cause : undefined;
		const reason =
			(cause as { code?: string; message?: string } | undefined)?.code ??
			(cause as { message?: string } | undefined)?.message ??
			String(error);
		console.error(
			`[api] ${request.method} ${request.url} failed: ${reason} (API_URL=${API_URL})`,
		);
		throw new Error(`The ServiceDesk API is unreachable (${reason}).`, {
			cause: error,
		});
	}
}

/** Typed client for the ServiceDesk API. Server-side only (used inside server functions). */
export function createApiClient(token?: string) {
	return createClient<paths>({
		baseUrl: API_URL,
		fetch: apiFetch,
		headers: token ? { Authorization: `Bearer ${token}` } : undefined,
	});
}
