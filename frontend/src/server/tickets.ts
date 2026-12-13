import { notFound } from "@tanstack/react-router";
import { createServerFn } from "@tanstack/react-start";
import { z } from "zod";
import { TICKET_STATUSES } from "#/lib/api/types";
import { getAuthedApiClient, throwApiError } from "./session";

/** Search params of the tickets list. Bad values fall back to defaults instead of erroring. */
export const ticketsSearchSchema = z.object({
	page: z.number().int().min(1).default(1).catch(1),
	pageSize: z.number().int().min(1).max(100).default(20).catch(20),
	status: z.enum(TICKET_STATUSES).optional().catch(undefined),
	search: z.string().trim().min(1).optional().catch(undefined),
});

export type TicketsSearch = z.infer<typeof ticketsSearchSchema>;

export const getTickets = createServerFn({ method: "GET" })
	.validator(ticketsSearchSchema)
	.handler(async ({ data }) => {
		const { data: page, response } = await getAuthedApiClient().GET(
			"/api/Tickets",
			{
				params: {
					query: {
						Page: data.page,
						PageSize: data.pageSize,
						Status: data.status,
						Search: data.search,
					},
				},
			},
		);

		if (!page) throwApiError(response);
		return page;
	});

export const getTicket = createServerFn({ method: "GET" })
	.validator(z.object({ id: z.number().int().positive() }))
	.handler(async ({ data }) => {
		const { data: ticket, response } = await getAuthedApiClient().GET(
			"/api/Tickets/{id}",
			{ params: { path: { id: data.id } } },
		);

		if (!ticket) {
			if (response.status === 404) throw notFound();
			throwApiError(response);
		}
		return ticket;
	});

/**
 * Mirrors the rules of CreateTicketDto and UpdateTicketDto ([Required]/not blank, [MaxLength])
 * so most errors are caught before the request. The create and edit forms both use it.
 */
export const TICKET_TITLE_MAX = 200;
export const TICKET_DESCRIPTION_MAX = 500;

export const ticketFormSchema = z.object({
	title: z
		.string()
		.trim()
		.min(1, "Enter a title")
		.max(
			TICKET_TITLE_MAX,
			`Keep the title under ${TICKET_TITLE_MAX} characters`,
		),
	description: z
		.string()
		.trim()
		.min(1, "Describe the problem")
		.max(
			TICKET_DESCRIPTION_MAX,
			`Keep the description under ${TICKET_DESCRIPTION_MAX} characters`,
		),
});

export type TicketFormValues = z.infer<typeof ticketFormSchema>;

export type TicketFieldErrors = Partial<Record<keyof TicketFormValues, string>>;

/** What the create and update server functions return to the form. */
export type TicketFormResult =
	| { ok: true; id: number }
	| { ok: false; error?: string; fieldErrors?: TicketFieldErrors };

export const createTicket = createServerFn({ method: "POST" })
	.validator(ticketFormSchema)
	.handler(async ({ data }): Promise<TicketFormResult> => {
		const {
			data: ticket,
			error,
			response,
		} = await getAuthedApiClient().POST("/api/Tickets", { body: data });

		if (ticket) return { ok: true, id: ticket.id };

		if (response.status === 400) {
			return {
				ok: false,
				...validationErrors(
					error,
					"The ticket couldn't be created. Check the fields and try again.",
				),
			};
		}
		if (response.status === 403) {
			return {
				ok: false,
				error: "You don't have permission to create tickets.",
			};
		}
		throwApiError(response);
	});

export const updateTicket = createServerFn({ method: "POST" })
	.validator(ticketFormSchema.extend({ id: z.number().int().positive() }))
	.handler(async ({ data: { id, ...body } }): Promise<TicketFormResult> => {
		const {
			data: ticket,
			error,
			response,
		} = await getAuthedApiClient().PATCH("/api/Tickets/{id}", {
			params: { path: { id } },
			body,
		});

		if (ticket) return { ok: true, id: ticket.id };

		if (response.status === 400) {
			return {
				ok: false,
				...validationErrors(
					error,
					"The ticket couldn't be saved. Check the fields and try again.",
				),
			};
		}
		if (response.status === 403) {
			return {
				ok: false,
				error: "You don't have permission to edit tickets.",
			};
		}
		// The API answers 404 for tickets you can't edit as well as missing ones.
		if (response.status === 404) {
			return {
				ok: false,
				error: "This ticket no longer exists, or you can't edit it.",
			};
		}
		throwApiError(response);
	});

/**
 * Maps an ASP.NET validation response ({ errors: { Title: ["…"] } }) to form field errors.
 * Anything that isn't a field error becomes a general message.
 */
function validationErrors(
	body: unknown,
	fallback: string,
): { error?: string; fieldErrors?: TicketFieldErrors } {
	const errors =
		body && typeof body === "object" && "errors" in body
			? (body.errors as Record<string, string[]> | undefined)
			: undefined;

	const fieldErrors: TicketFieldErrors = {};
	for (const [key, messages] of Object.entries(errors ?? {})) {
		const field = key.toLowerCase();
		if ((field === "title" || field === "description") && messages[0]) {
			fieldErrors[field] = messages[0];
		}
	}

	return Object.keys(fieldErrors).length > 0
		? { fieldErrors }
		: { error: fallback };
}
