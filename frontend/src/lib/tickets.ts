import type { TicketStatus } from "#/lib/api/types";

/** Ticket number as shown to users: 42 → "SUP-000042". */
export function formatTicketId(id: number) {
	return `SUP-${String(id).padStart(6, "0")}`;
}

export const TICKET_STATUS_LABELS: Record<TicketStatus, string> = {
	Open: "Open",
	InProgress: "In progress",
	Resolved: "Resolved",
	Closed: "Closed",
	Cancelled: "Cancelled",
};

const dateFormatter = new Intl.DateTimeFormat(undefined, {
	dateStyle: "medium",
	timeStyle: "short",
});

export function formatDateTime(iso: string) {
	return dateFormatter.format(new Date(iso));
}
