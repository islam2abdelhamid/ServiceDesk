import { createFileRoute, Link, useRouter } from "@tanstack/react-router";
import { useServerFn } from "@tanstack/react-start";
import { ArrowLeft } from "lucide-react";
import { TicketForm } from "#/components/tickets/TicketForm";
import { Alert, AlertDescription, AlertTitle } from "#/components/ui/alert";
import { Button } from "#/components/ui/button";
import { hasPermission, Permission } from "#/lib/permissions";
import { createTicket } from "#/server/tickets";

export const Route = createFileRoute("/_authed/tickets/new")({
	head: () => ({ meta: [{ title: "New ticket · ServiceDesk" }] }),
	component: NewTicketPage,
});

function NewTicketPage() {
	const { user } = Route.useRouteContext();
	const router = useRouter();
	const createTicketFn = useServerFn(createTicket);

	if (!hasPermission(user, Permission.CreateTicket)) {
		return (
			<div className="mx-auto max-w-2xl space-y-4">
				<BackLink />
				<Alert>
					<AlertTitle>You can't create tickets</AlertTitle>
					<AlertDescription>
						Your role doesn't include this. Ask an administrator if you need it.
					</AlertDescription>
				</Alert>
			</div>
		);
	}

	return (
		<div className="mx-auto max-w-2xl space-y-4">
			<BackLink />
			<TicketForm
				title="New ticket"
				description="Tell us what you need. The support team will pick it up from here."
				defaultValues={{ title: "", description: "" }}
				submitLabel="Create ticket"
				submittingLabel="Creating…"
				failureMessage="Couldn't create the ticket. Try again in a moment."
				cancel={
					<Button variant="outline" asChild>
						<Link to="/tickets">Cancel</Link>
					</Button>
				}
				onSubmit={(values) => createTicketFn({ data: values })}
				onSuccess={async (id) => {
					// The list is cached by the router; make it reload so the new ticket shows up.
					await router.invalidate();
					await router.navigate({
						to: "/tickets/$ticketId",
						params: { ticketId: String(id) },
					});
				}}
			/>
		</div>
	);
}

function BackLink() {
	return (
		<Link
			to="/tickets"
			className="inline-flex items-center gap-1 text-sm text-muted-foreground hover:text-foreground"
		>
			<ArrowLeft className="size-4" /> All tickets
		</Link>
	);
}
