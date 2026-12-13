import { createFileRoute, Outlet, redirect } from "@tanstack/react-router";
import { AppHeader } from "#/components/AppHeader";
import { getCurrentUser } from "#/server/auth";

/** Layout for every signed-in page. Child routes get `user` from the route context. */
export const Route = createFileRoute("/_authed")({
	beforeLoad: async ({ location }) => {
		const user = await getCurrentUser();
		if (!user) {
			throw redirect({ to: "/login", search: { redirect: location.href } });
		}
		return { user };
	},
	component: AuthedLayout,
});

function AuthedLayout() {
	const { user } = Route.useRouteContext();

	return (
		<>
			<AppHeader user={user} />
			<main className="page-wrap px-4 py-8">
				<Outlet />
			</main>
		</>
	);
}
