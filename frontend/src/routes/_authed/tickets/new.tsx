import { useForm } from "@tanstack/react-form";
import { createFileRoute, Link, useRouter } from "@tanstack/react-router";
import { useServerFn } from "@tanstack/react-start";
import { ArrowLeft } from "lucide-react";
import { useState } from "react";
import { FieldError } from "#/components/FieldError";
import { Alert, AlertDescription, AlertTitle } from "#/components/ui/alert";
import { Button } from "#/components/ui/button";
import {
	Card,
	CardContent,
	CardDescription,
	CardFooter,
	CardHeader,
	CardTitle,
} from "#/components/ui/card";
import { Input } from "#/components/ui/input";
import { Label } from "#/components/ui/label";
import { Textarea } from "#/components/ui/textarea";
import { hasPermission, Permission } from "#/lib/permissions";
import { cn } from "#/lib/utils";
import {
	createTicket,
	createTicketSchema,
	TICKET_DESCRIPTION_MAX,
	TICKET_TITLE_MAX,
} from "#/server/tickets";

export const Route = createFileRoute("/_authed/tickets/new")({
	head: () => ({ meta: [{ title: "New ticket · ServiceDesk" }] }),
	component: NewTicketPage,
});

function NewTicketPage() {
	const { user } = Route.useRouteContext();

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

	return <NewTicketForm />;
}

function NewTicketForm() {
	const router = useRouter();
	const createTicketFn = useServerFn(createTicket);
	const [error, setError] = useState<string | null>(null);

	const form = useForm({
		defaultValues: { title: "", description: "" },
		validators: { onSubmit: createTicketSchema },
		onSubmit: async ({ value, formApi }) => {
			setError(null);
			try {
				const result = await createTicketFn({ data: value });

				if (result.ok) {
					// The list is cached by the router; make it reload so the new ticket shows up.
					await router.invalidate();
					await router.navigate({
						to: "/tickets/$ticketId",
						params: { ticketId: String(result.id) },
					});
					return;
				}

				// Errors the API reported for specific fields go next to those fields.
				for (const [field, message] of Object.entries(
					result.fieldErrors ?? {},
				)) {
					formApi.setFieldMeta(field as "title" | "description", (meta) => ({
						...meta,
						errorMap: { ...meta.errorMap, onServer: message },
					}));
				}
				if (result.error) setError(result.error);
			} catch (err) {
				console.error("Creating the ticket failed", err);
				setError("Couldn't create the ticket. Try again in a moment.");
			}
		},
	});

	return (
		<div className="mx-auto max-w-2xl space-y-4">
			<BackLink />
			<Card>
				<form
					noValidate
					onSubmit={(e) => {
						e.preventDefault();
						form.handleSubmit();
					}}
				>
					<CardHeader>
						<CardTitle>New ticket</CardTitle>
						<CardDescription>
							Tell us what you need. The support team will pick it up from here.
						</CardDescription>
					</CardHeader>

					<CardContent className="space-y-5 py-6">
						{error && (
							<Alert variant="destructive">
								<AlertDescription>{error}</AlertDescription>
							</Alert>
						)}

						<form.Field name="title">
							{(field) => (
								<div className="space-y-1.5">
									<div className="flex items-baseline justify-between">
										<Label htmlFor={field.name}>Title</Label>
										<CharCount
											value={field.state.value}
											max={TICKET_TITLE_MAX}
										/>
									</div>
									<Input
										id={field.name}
										autoFocus
										placeholder="e.g. Can't access the VPN from home"
										value={field.state.value}
										onChange={(e) => field.handleChange(e.target.value)}
										onBlur={field.handleBlur}
										aria-invalid={field.state.meta.errors.length > 0}
										aria-describedby={`${field.name}-error`}
									/>
									<FieldError
										id={`${field.name}-error`}
										errors={field.state.meta.errors}
									/>
								</div>
							)}
						</form.Field>

						<form.Field name="description">
							{(field) => (
								<div className="space-y-1.5">
									<div className="flex items-baseline justify-between">
										<Label htmlFor={field.name}>Description</Label>
										<CharCount
											value={field.state.value}
											max={TICKET_DESCRIPTION_MAX}
										/>
									</div>
									<Textarea
										id={field.name}
										rows={6}
										placeholder="What happened, what you expected, and anything you've already tried."
										value={field.state.value}
										onChange={(e) => field.handleChange(e.target.value)}
										onBlur={field.handleBlur}
										aria-invalid={field.state.meta.errors.length > 0}
										aria-describedby={`${field.name}-error`}
									/>
									<FieldError
										id={`${field.name}-error`}
										errors={field.state.meta.errors}
									/>
								</div>
							)}
						</form.Field>
					</CardContent>

					<CardFooter className="justify-end gap-2">
						<Button variant="outline" asChild>
							<Link to="/tickets">Cancel</Link>
						</Button>
						<form.Subscribe selector={(state) => state.isSubmitting}>
							{(isSubmitting) => (
								<Button type="submit" disabled={isSubmitting}>
									{isSubmitting ? "Creating…" : "Create ticket"}
								</Button>
							)}
						</form.Subscribe>
					</CardFooter>
				</form>
			</Card>
		</div>
	);
}

function CharCount({ value, max }: { value: string; max: number }) {
	const length = value.trim().length;
	return (
		<span
			className={cn(
				"text-xs tabular-nums text-muted-foreground",
				length > max && "text-destructive",
			)}
		>
			{length}/{max}
		</span>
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
