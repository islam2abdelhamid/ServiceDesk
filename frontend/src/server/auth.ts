import { createServerFn } from "@tanstack/react-start";
import { z } from "zod";
import { createApiClient } from "#/lib/api/client";
import {
	clearSessionToken,
	getSessionToken,
	setSessionToken,
	throwApiError,
} from "./session";

export const loginSchema = z.object({
	email: z.email("Enter a valid email address"),
	password: z.string().min(1, "Enter your password"),
});

export type LoginResult = { ok: true } | { ok: false; error: string };

/** Logs in against the API and stores the JWT in an httpOnly cookie. */
export const login = createServerFn({ method: "POST" })
	.validator(loginSchema)
	.handler(async ({ data }): Promise<LoginResult> => {
		const { data: session, response } = await createApiClient().POST(
			"/api/Auth/login",
			{ body: data },
		);

		if (!session) {
			if (response.status === 400 || response.status === 401) {
				return { ok: false, error: "Invalid email or password." };
			}
			throwApiError(response);
		}

		setSessionToken(session.accessToken, session.expiresAt);
		return { ok: true };
	});

export const logout = createServerFn({ method: "POST" }).handler(async () => {
	clearSessionToken();
});

/** The signed-in user's profile, or null when there's no valid session. */
export const getCurrentUser = createServerFn({ method: "GET" }).handler(
	async () => {
		const token = getSessionToken();
		if (!token) return null;

		const { data: profile, response } =
			await createApiClient(token).GET("/api/Auth/profile");

		if (!profile) {
			// Expired/invalid token, or the user no longer exists.
			if (response.status === 401 || response.status === 404) {
				clearSessionToken();
				return null;
			}
			throwApiError(response);
		}

		return profile;
	},
);
