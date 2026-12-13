import { useForm } from "@tanstack/react-form";
import { useState } from "react";
import { FieldError } from "#/components/FieldError";
import { Alert, AlertDescription } from "#/components/ui/alert";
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
import { cn } from "#/lib/utils";
import {
	TICKET_DESCRIPTION_MAX,
	TICKET_TITLE_MAX,
	type TicketFormResult,
	type TicketFormValues,
	ticketFormSchema,
} from "#/server/tickets";

type TicketFormProps = {
	title: string;
	description: string;
	defaultValues: TicketFormValues;
	submitLabel: string;
	submittingLabel: string;
	/** Shown when the request itself fails (network, server error). */
	failureMessage: string;
	/** The Cancel button, e.g. a Button wrapping a Link back to where the form was opened. */
	cancel: React.ReactNode;
	onSubmit: (values: TicketFormValues) => Promise<TicketFormResult>;
	/** Runs after the server accepted the values. */
	onSuccess: (id: number) => Promise<void>;
};

/** The title + description form behind "New ticket" and "Edit ticket". */
export function TicketForm({
	title,
	description,
	defaultValues,
	submitLabel,
	submittingLabel,
	failureMessage,
	cancel,
	onSubmit,
	onSuccess,
}: TicketFormProps) {
	const [error, setError] = useState<string | null>(null);

	const form = useForm({
		defaultValues,
		validators: { onSubmit: ticketFormSchema },
		onSubmit: async ({ value, formApi }) => {
			setError(null);
			try {
				const result = await onSubmit(value);

				if (result.ok) {
					await onSuccess(result.id);
					return;
				}

				// Errors the API reported for specific fields go next to those fields.
				for (const [field, message] of Object.entries(
					result.fieldErrors ?? {},
				)) {
					formApi.setFieldMeta(field as keyof TicketFormValues, (meta) => ({
						...meta,
						errorMap: { ...meta.errorMap, onServer: message },
					}));
				}
				if (result.error) setError(result.error);
			} catch (err) {
				console.error(`${submitLabel} failed`, err);
				setError(failureMessage);
			}
		},
	});

	return (
		<Card>
			<form
				noValidate
				onSubmit={(e) => {
					e.preventDefault();
					form.handleSubmit();
				}}
			>
				<CardHeader>
					<CardTitle>{title}</CardTitle>
					<CardDescription>{description}</CardDescription>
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
									<CharCount value={field.state.value} max={TICKET_TITLE_MAX} />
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
					{cancel}
					<form.Subscribe selector={(state) => state.isSubmitting}>
						{(isSubmitting) => (
							<Button type="submit" disabled={isSubmitting}>
								{isSubmitting ? submittingLabel : submitLabel}
							</Button>
						)}
					</form.Subscribe>
				</CardFooter>
			</form>
		</Card>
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
