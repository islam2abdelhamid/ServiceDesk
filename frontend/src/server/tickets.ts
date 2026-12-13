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

/** Mirrors CreateTicketDto's rules ([Required], [MaxLength]) so most errors are caught before the request. */
export const TICKET_TITLE_MAX = 200;
export const TICKET_DESCRIPTION_MAX = 500;

export const createTicketSchema = z.object({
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

export type CreateTicketInput = z.infer<typeof createTicketSchema>;

export type CreateTicketResult =
	| { ok: true; id: number }
	| {
			ok: false;
			error?: string;
			fieldErrors?: Partial<Record<keyof CreateTicketInput, string>>;
	  };

export const createTicket = createServerFn({ method: "POST" })
	.validator(createTicketSchema)
	.handler(async ({ data }): Promise<CreateTicketResult> => {
		const {
			data: ticket,
			error,
			response,
		} = await getAuthedApiClient().POST("/api/Tickets", { body: data });

		if (ticket) return { ok: true, id: ticket.id };

		if (response.status === 400) {
			return { ok: false, ...validationErrors(error) };
		}
		if (response.status === 403) {
			return {
				ok: false,
				error: "You don't have permission to create tickets.",
			};
		}
		throwApiError(response);
	});

/**
 * Maps an ASP.NET validation response ({ errors: { Title: ["…"] } }) to form field errors.
 * Anything that isn't a field error becomes a general message.
 */
function validationErrors(body: unknown): {
	error?: string;
	fieldErrors?: Partial<Record<keyof CreateTicketInput, string>>;
} {
	const errors =
		body && typeof body === "object" && "errors" in body
			? (body.errors as Record<string, string[]> | undefined)
			: undefined;

	const fieldErrors: Partial<Record<keyof CreateTicketInput, string>> = {};
	for (const [key, messages] of Object.entries(errors ?? {})) {
		const field = key.toLowerCase();
		if ((field === "title" || field === "description") && messages[0]) {
			fieldErrors[field] = messages[0];
		}
	}

	return Object.keys(fieldErrors).length > 0
		? { fieldErrors }
		: {
				error:
					"The ticket couldn't be created. Check the fields and try again.",
			};
}
