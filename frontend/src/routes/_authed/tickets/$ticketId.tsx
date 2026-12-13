import { createFileRoute, Link, notFound } from "@tanstack/react-router";
import { ArrowLeft, Pencil } from "lucide-react";
import { TicketStatusBadge } from "#/components/tickets/TicketStatusBadge";
import { Alert, AlertDescription, AlertTitle } from "#/components/ui/alert";
import { Button } from "#/components/ui/button";
import {
	Card,
	CardContent,
	CardDescription,
	CardHeader,
	CardTitle,
} from "#/components/ui/card";
import { errorMessage } from "#/lib/errors";
import { canEditTicket } from "#/lib/permissions";
import { formatDateTime, formatTicketId } from "#/lib/tickets";
import { getTicket } from "#/server/tickets";

export const Route = createFileRoute("/_authed/tickets/$ticketId")({
	loader: ({ params }) => {
		const id = Number(params.ticketId);
		if (!Number.isInteger(id) || id <= 0) throw notFound();
		return getTicket({ data: { id } });
	},
	head: ({ loaderData }) => ({
		meta: [
			{
				title: loaderData
					? `${formatTicketId(loaderData.id)} ${loaderData.title} · ServiceDesk`
					: "Ticket · ServiceDesk",
			},
		],
	}),
	component: TicketPage,
	notFoundComponent: () => (
		<Message title="Ticket not found">
			It may have been deleted, or the link is wrong.
		</Message>
	),
	errorComponent: ({ error }) => (
		<Message title="Couldn't load this ticket">{errorMessage(error)}</Message>
	),
});

function TicketPage() {
	const ticket = Route.useLoaderData();
	const { user } = Route.useRouteContext();

	return (
		<div className="space-y-4">
			<BackLink />
			<Card>
				<CardHeader>
					<CardDescription className="font-mono">
						{formatTicketId(ticket.id)}
					</CardDescription>
					<div className="flex flex-wrap items-center gap-3">
						<CardTitle className="text-xl">{ticket.title}</CardTitle>
						<TicketStatusBadge status={ticket.status} />
						{canEditTicket(user, ticket) && (
							<Button variant="outline" size="sm" className="ml-auto" asChild>
								<Link
									to="/tickets/$ticketId/edit"
									params={{ ticketId: String(ticket.id) }}
								>
									<Pencil /> Edit
								</Link>
							</Button>
						)}
					</div>
				</CardHeader>
				<CardContent className="space-y-6">
					<p className="whitespace-pre-wrap">{ticket.description}</p>
					<dl className="grid gap-4 text-sm sm:grid-cols-3">
						<Detail label="Requester">{ticket.requesterName}</Detail>
						<Detail label="Department">{ticket.departmentName}</Detail>
						<Detail label="Created">{formatDateTime(ticket.createdAt)}</Detail>
					</dl>
				</CardContent>
			</Card>
		</div>
	);
}

function Detail({
	label,
	children,
}: {
	label: string;
	children: React.ReactNode;
}) {
	return (
		<div>
			<dt className="text-muted-foreground">{label}</dt>
			<dd className="font-medium">{children}</dd>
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

function Message({
	title,
	children,
}: {
	title: string;
	children: React.ReactNode;
}) {
	return (
		<div className="space-y-4">
			<BackLink />
			<Alert>
				<AlertTitle>{title}</AlertTitle>
				<AlertDescription>{children}</AlertDescription>
			</Alert>
		</div>
	);
}
