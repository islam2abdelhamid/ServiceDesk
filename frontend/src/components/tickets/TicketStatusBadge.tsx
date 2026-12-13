import { Badge } from "#/components/ui/badge";
import type { TicketStatus } from "#/lib/api/types";
import { TICKET_STATUS_LABELS } from "#/lib/tickets";
import { cn } from "#/lib/utils";

const statusStyles: Record<TicketStatus, string> = {
	Open: "border-blue-200 bg-blue-50 text-blue-700 dark:border-blue-900 dark:bg-blue-950 dark:text-blue-300",
	InProgress:
		"border-amber-200 bg-amber-50 text-amber-700 dark:border-amber-900 dark:bg-amber-950 dark:text-amber-300",
	Resolved:
		"border-emerald-200 bg-emerald-50 text-emerald-700 dark:border-emerald-900 dark:bg-emerald-950 dark:text-emerald-300",
	Closed:
		"border-zinc-200 bg-zinc-100 text-zinc-600 dark:border-zinc-800 dark:bg-zinc-900 dark:text-zinc-400",
	Cancelled:
		"border-red-200 bg-red-50 text-red-700 dark:border-red-900 dark:bg-red-950 dark:text-red-300",
};

export function TicketStatusBadge({ status }: { status: TicketStatus }) {
	return (
		<Badge variant="outline" className={cn(statusStyles[status])}>
			{TICKET_STATUS_LABELS[status]}
		</Badge>
	);
}
