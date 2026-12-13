import { Link, useRouter } from "@tanstack/react-router";
import { useServerFn } from "@tanstack/react-start";
import { LifeBuoy, LogOut } from "lucide-react";
import { useState } from "react";
import { Button } from "#/components/ui/button";
import type { Profile } from "#/lib/api/types";
import { logout } from "#/server/auth";
import ThemeToggle from "./ThemeToggle";

export function AppHeader({ user }: { user: Profile }) {
	const router = useRouter();
	const logoutFn = useServerFn(logout);
	const [signingOut, setSigningOut] = useState(false);

	async function handleLogout() {
		setSigningOut(true);
		await logoutFn();
		// Re-run route guards: the _authed layout now sends us to /login.
		await router.invalidate();
	}

	return (
		<header className="sticky top-0 z-50 border-b border-[var(--line)] bg-[var(--header-bg)] px-4 backdrop-blur-lg">
			<nav className="page-wrap flex items-center gap-4 py-3">
				<Link
					to="/tickets"
					className="flex items-center gap-2 font-semibold text-[var(--sea-ink)] no-underline"
				>
					<LifeBuoy className="size-5 text-[var(--lagoon-deep)]" />
					ServiceDesk
				</Link>

				<div className="flex items-center gap-4 text-sm font-semibold">
					<Link
						to="/tickets"
						className="nav-link"
						activeProps={{ className: "nav-link is-active" }}
					>
						Tickets
					</Link>
				</div>

				<div className="ml-auto flex items-center gap-2">
					<div className="hidden text-right text-sm leading-tight sm:block">
						<div className="font-medium text-[var(--sea-ink)]">
							{user.firstName} {user.lastName}
						</div>
						<div className="text-xs text-[var(--sea-ink-soft)]">
							{user.role} · {user.department}
						</div>
					</div>
					<ThemeToggle />
					<Button
						variant="ghost"
						size="sm"
						onClick={handleLogout}
						disabled={signingOut}
					>
						<LogOut />
						{signingOut ? "Signing out…" : "Sign out"}
					</Button>
				</div>
			</nav>
		</header>
	);
}
