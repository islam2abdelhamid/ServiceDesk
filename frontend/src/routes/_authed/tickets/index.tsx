import { createFileRoute, Link, useNavigate } from "@tanstack/react-router";
import { ChevronLeft, ChevronRight, Plus, Search } from "lucide-react";
import { TicketStatusBadge } from "#/components/tickets/TicketStatusBadge";
import { Alert, AlertDescription, AlertTitle } from "#/components/ui/alert";
import { Button } from "#/components/ui/button";
import { Input } from "#/components/ui/input";
import {
	Select,
	SelectContent,
	SelectItem,
	SelectTrigger,
	SelectValue,
} from "#/components/ui/select";
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from "#/components/ui/table";
import { TICKET_STATUSES, type TicketStatus } from "#/lib/api/types";
import { errorMessage } from "#/lib/errors";
import { hasPermission, Permission } from "#/lib/permissions";
import {
	formatDateTime,
	formatTicketId,
	TICKET_STATUS_LABELS,
} from "#/lib/tickets";
import { getTickets, ticketsSearchSchema } from "#/server/tickets";

const ALL_STATUSES = "all";

export const Route = createFileRoute("/_authed/tickets/")({
	validateSearch: ticketsSearchSchema,
	loaderDeps: ({ search }) => search,
	loader: ({ deps }) => getTickets({ data: deps }),
	head: () => ({ meta: [{ title: "Tickets · ServiceDesk" }] }),
	component: TicketsPage,
	errorComponent: ({ error }) => (
		<Alert variant="destructive">
			<AlertTitle>Couldn't load tickets</AlertTitle>
			<AlertDescription>{errorMessage(error)}</AlertDescription>
		</Alert>
	),
});

function TicketsPage() {
	const result = Route.useLoaderData();
	const search = Route.useSearch();
	const navigate = useNavigate({ from: Route.fullPath });
	const { user } = Route.useRouteContext();

	return (
		<div className="space-y-6">
			<div className="flex items-end justify-between gap-4">
				<div>
					<h1 className="text-2xl font-semibold tracking-tight">Tickets</h1>
					<p className="text-sm text-muted-foreground">
						{result.totalCount} {result.totalCount === 1 ? "ticket" : "tickets"}
					</p>
				</div>
				{hasPermission(user, Permission.CreateTicket) && (
					<Button asChild>
						<Link to="/tickets/new">
							<Plus /> New ticket
						</Link>
					</Button>
				)}
			</div>

			<div className="flex flex-wrap gap-2">
				<form
					className="relative min-w-64 flex-1"
					onSubmit={(e) => {
						e.preventDefault();
						const value = new FormData(e.currentTarget).get("search");
						navigate({
							search: (prev) => ({
								...prev,
								search:
									typeof value === "string" && value.trim()
										? value.trim()
										: undefined,
								page: 1,
							}),
						});
					}}
				>
					<Search className="pointer-events-none absolute top-1/2 left-2.5 size-4 -translate-y-1/2 text-muted-foreground" />
					<Input
						key={search.search ?? ""}
						name="search"
						defaultValue={search.search ?? ""}
						placeholder="Search by title… (press Enter)"
						className="pl-8"
					/>
				</form>

				<Select
					value={search.status ?? ALL_STATUSES}
					onValueChange={(value) =>
						navigate({
							search: (prev) => ({
								...prev,
								status:
									value === ALL_STATUSES ? undefined : (value as TicketStatus),
								page: 1,
							}),
						})
					}
				>
					<SelectTrigger className="w-44">
						<SelectValue />
					</SelectTrigger>
					<SelectContent>
						<SelectItem value={ALL_STATUSES}>All statuses</SelectItem>
						{TICKET_STATUSES.map((status) => (
							<SelectItem key={status} value={status}>
								{TICKET_STATUS_LABELS[status]}
							</SelectItem>
						))}
					</SelectContent>
				</Select>
			</div>

			<div className="rounded-md border">
				<Table>
					<TableHeader>
						<TableRow>
							<TableHead className="w-32">Ticket</TableHead>
							<TableHead>Title</TableHead>
							<TableHead className="w-32">Status</TableHead>
							<TableHead>Requester</TableHead>
							<TableHead className="w-44">Created</TableHead>
						</TableRow>
					</TableHeader>
					<TableBody>
						{result.items.length === 0 ? (
							<TableRow>
								<TableCell
									colSpan={5}
									className="h-24 text-center text-muted-foreground"
								>
									No tickets match these filters.
								</TableCell>
							</TableRow>
						) : (
							result.items.map((ticket) => (
								<TableRow key={ticket.id}>
									<TableCell className="font-mono text-xs text-muted-foreground">
										{formatTicketId(ticket.id)}
									</TableCell>
									<TableCell className="font-medium">
										<Link
											to="/tickets/$ticketId"
											params={{ ticketId: String(ticket.id) }}
											className="hover:underline"
										>
											{ticket.title}
										</Link>
									</TableCell>
									<TableCell>
										<TicketStatusBadge status={ticket.status} />
									</TableCell>
									<TableCell>{ticket.requesterName}</TableCell>
									<TableCell className="text-muted-foreground">
										{formatDateTime(ticket.createdAt)}
									</TableCell>
								</TableRow>
							))
						)}
					</TableBody>
				</Table>
			</div>

			{result.totalPages > 1 && (
				<div className="flex items-center justify-between text-sm">
					<span className="text-muted-foreground">
						Page {result.page} of {result.totalPages}
					</span>
					<div className="flex gap-2">
						<Button
							variant="outline"
							size="sm"
							asChild
							disabled={!result.hasPreviousPage}
						>
							<Link
								to="."
								search={(prev) => ({ ...prev, page: result.page - 1 })}
								disabled={!result.hasPreviousPage}
							>
								<ChevronLeft /> Previous
							</Link>
						</Button>
						<Button
							variant="outline"
							size="sm"
							asChild
							disabled={!result.hasNextPage}
						>
							<Link
								to="."
								search={(prev) => ({ ...prev, page: result.page + 1 })}
								disabled={!result.hasNextPage}
							>
								Next <ChevronRight />
							</Link>
						</Button>
					</div>
				</div>
			)}
		</div>
	);
}
