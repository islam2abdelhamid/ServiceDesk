import {
	createFileRoute,
	Link,
	notFound,
	useRouter,
} from "@tanstack/react-router";
import { useServerFn } from "@tanstack/react-start";
import { ArrowLeft } from "lucide-react";
import { TicketForm } from "#/components/tickets/TicketForm";
import { Alert, AlertDescription, AlertTitle } from "#/components/ui/alert";
import { Button } from "#/components/ui/button";
import { errorMessage } from "#/lib/errors";
import { canEditTicket } from "#/lib/permissions";
import { formatTicketId } from "#/lib/tickets";
import { getTicket, updateTicket } from "#/server/tickets";

// "$ticketId_" keeps this page out of the detail page's layout: /tickets/42/edit renders on its own.
export const Route = createFileRoute("/_authed/tickets/$ticketId_/edit")({
	loader: ({ params }) => {
		const id = Number(params.ticketId);
		if (!Number.isInteger(id) || id <= 0) throw notFound();
		return getTicket({ data: { id } });
	},
	head: ({ loaderData }) => ({
		meta: [
			{
				title: loaderData
					? `Edit ${formatTicketId(loaderData.id)} · ServiceDesk`
					: "Edit ticket · ServiceDesk",
			},
		],
	}),
	component: EditTicketPage,
	notFoundComponent: () => (
		<Message title="Ticket not found">
			It may have been deleted, or the link is wrong.
		</Message>
	),
	errorComponent: ({ error }) => (
		<Message title="Couldn't load this ticket">{errorMessage(error)}</Message>
	),
});

function EditTicketPage() {
	const ticket = Route.useLoaderData();
	const { user } = Route.useRouteContext();
	const router = useRouter();
	const updateTicketFn = useServerFn(updateTicket);
	const ticketId = String(ticket.id);

	if (!canEditTicket(user, ticket)) {
		return (
			<Message title="You can't edit this ticket">
				Only the requester, or an administrator, can change it.
			</Message>
		);
	}

	return (
		<div className="mx-auto max-w-2xl space-y-4">
			<BackLink ticketId={ticketId} />
			<TicketForm
				title={`Edit ${formatTicketId(ticket.id)}`}
				description="Update the title or the description. Everything else stays as it is."
				defaultValues={{ title: ticket.title, description: ticket.description }}
				submitLabel="Save changes"
				submittingLabel="Saving…"
				failureMessage="Couldn't save the ticket. Try again in a moment."
				cancel={
					<Button variant="outline" asChild>
						<Link to="/tickets/$ticketId" params={{ ticketId }}>
							Cancel
						</Link>
					</Button>
				}
				onSubmit={(values) =>
					updateTicketFn({ data: { id: ticket.id, ...values } })
				}
				onSuccess={async () => {
					// Reload the detail page and the list so they show the new values.
					await router.invalidate();
					await router.navigate({
						to: "/tickets/$ticketId",
						params: { ticketId },
					});
				}}
			/>
		</div>
	);
}

function BackLink({ ticketId }: { ticketId?: string }) {
	return ticketId ? (
		<Link
			to="/tickets/$ticketId"
			params={{ ticketId }}
			className="inline-flex items-center gap-1 text-sm text-muted-foreground hover:text-foreground"
		>
			<ArrowLeft className="size-4" /> Back to ticket
		</Link>
	) : (
		<Link
			to="/tickets"
			className="inline-flex items-center gap-1 text-sm text-muted-foreground hover:text-foreground"
		>
			<ArrowLeft className="size-4" /> All tickets
		</Link>
	);
}

function Message({
	title,
	children,
}: {
	title: string;
	children: React.ReactNode;
}) {
	return (
		<div className="mx-auto max-w-2xl space-y-4">
			<BackLink />
			<Alert>
				<AlertTitle>{title}</AlertTitle>
				<AlertDescription>{children}</AlertDescription>
			</Alert>
		</div>
	);
}
