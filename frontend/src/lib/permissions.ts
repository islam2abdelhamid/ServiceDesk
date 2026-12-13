import type { Profile } from "#/lib/api/types";

/** Permission codes from the API (backend Common/PermissionCodes.cs). */
export const Permission = {
	CreateTicket: "CreateTicket",
	ViewTicket: "ViewTicket",
	ListTickets: "ListTickets",
	UpdateTicket: "UpdateTicket",
	DeleteTicket: "DeleteTicket",
} as const;

export type PermissionCode = (typeof Permission)[keyof typeof Permission];

/**
 * For showing or hiding UI only. The API checks permissions on every request,
 * so this is never the actual security boundary.
 */
export function hasPermission(user: Profile, permission: PermissionCode) {
	return user.permissions.includes(permission);
}
