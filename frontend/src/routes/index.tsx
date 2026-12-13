import { createFileRoute, redirect } from "@tanstack/react-router";

// The app starts at the tickets list; /_authed sends signed-out users to /login.
export const Route = createFileRoute("/")({
	beforeLoad: () => {
		throw redirect({ to: "/tickets" });
	},
});
