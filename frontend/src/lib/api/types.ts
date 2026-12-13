// Friendly names for the API's schemas. Regenerate schema.d.ts with `pnpm gen:api`
// (it reads ../postman/specs/servicedesk-api.json, which scripts/postman-sync.sh refreshes).
import type { components } from "./schema";

type Schemas = components["schemas"];

export type Profile = Schemas["ProfileResponse"];
export type TicketStatus = Schemas["TicketStatus"];
export type TicketListItem = Schemas["TicketListItemResponse"];
export type TicketPage = Schemas["TicketListItemResponsePagedResult"];
export type TicketDetails = Schemas["TicketItemResponse"];

export const TICKET_STATUSES = [
	"Open",
	"InProgress",
	"Resolved",
	"Closed",
	"Cancelled",
] as const satisfies readonly TicketStatus[];
