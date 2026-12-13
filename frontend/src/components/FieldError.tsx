/** First validation message of a TanStack Form field, if any. */
export function FieldError({
	id,
	errors,
}: {
	id?: string;
	errors: ({ message?: string } | string | undefined)[];
}) {
	const first = errors.find(Boolean);
	const message = typeof first === "string" ? first : first?.message;
	return message ? (
		<p id={id} className="text-sm text-destructive">
			{message}
		</p>
	) : null;
}
