import { useForm } from "@tanstack/react-form";
import { createFileRoute, redirect, useRouter } from "@tanstack/react-router";
import { useServerFn } from "@tanstack/react-start";
import { LifeBuoy } from "lucide-react";
import { useState } from "react";
import { z } from "zod";
import { FieldError } from "#/components/FieldError";
import { Alert, AlertDescription } from "#/components/ui/alert";
import { Button } from "#/components/ui/button";
import {
	Card,
	CardContent,
	CardDescription,
	CardHeader,
	CardTitle,
} from "#/components/ui/card";
import { Input } from "#/components/ui/input";
import { Label } from "#/components/ui/label";
import { getCurrentUser, login, loginSchema } from "#/server/auth";

export const Route = createFileRoute("/login")({
	validateSearch: z.object({
		// Where to go after signing in. Only same-site paths, never a full URL (open redirect).
		redirect: z
			.string()
			.refine((path) => path.startsWith("/") && !path.startsWith("//"))
			.optional()
			.catch(undefined),
	}),
	beforeLoad: async ({ search }) => {
		if (await getCurrentUser()) {
			throw redirect({ href: search.redirect ?? "/tickets" });
		}
	},
	head: () => ({ meta: [{ title: "Sign in · ServiceDesk" }] }),
	component: LoginPage,
});

function LoginPage() {
	const { redirect: redirectTo } = Route.useSearch();
	const router = useRouter();
	const loginFn = useServerFn(login);
	const [error, setError] = useState<string | null>(null);

	const form = useForm({
		defaultValues: { email: "", password: "" },
		validators: { onSubmit: loginSchema },
		onSubmit: async ({ value }) => {
			setError(null);
			try {
				const result = await loginFn({ data: value });
				if (!result.ok) {
					setError(result.error);
					return;
				}
				await router.invalidate();
				await router.navigate({ href: redirectTo ?? "/tickets" });
			} catch (err) {
				console.error("Sign-in failed", err);
				setError("Couldn't sign you in right now. Try again in a moment.");
			}
		},
	});

	return (
		<main className="flex min-h-screen items-center justify-center px-4">
			<Card className="w-full max-w-sm">
				<CardHeader>
					<div className="mb-2 flex items-center gap-2 font-semibold">
						<LifeBuoy className="size-5 text-[var(--lagoon-deep)]" />
						ServiceDesk
					</div>
					<CardTitle>Sign in</CardTitle>
					<CardDescription>Use your work email and password.</CardDescription>
				</CardHeader>
				<CardContent>
					<form
						noValidate
						className="space-y-4"
						onSubmit={(e) => {
							e.preventDefault();
							form.handleSubmit();
						}}
					>
						{error && (
							<Alert variant="destructive">
								<AlertDescription>{error}</AlertDescription>
							</Alert>
						)}

						<form.Field name="email">
							{(field) => (
								<div className="space-y-1.5">
									<Label htmlFor={field.name}>Email</Label>
									<Input
										id={field.name}
										type="email"
										autoComplete="username"
										autoFocus
										value={field.state.value}
										onChange={(e) => field.handleChange(e.target.value)}
										onBlur={field.handleBlur}
										aria-invalid={field.state.meta.errors.length > 0}
									/>
									<FieldError errors={field.state.meta.errors} />
								</div>
							)}
						</form.Field>

						<form.Field name="password">
							{(field) => (
								<div className="space-y-1.5">
									<Label htmlFor={field.name}>Password</Label>
									<Input
										id={field.name}
										type="password"
										autoComplete="current-password"
										value={field.state.value}
										onChange={(e) => field.handleChange(e.target.value)}
										onBlur={field.handleBlur}
										aria-invalid={field.state.meta.errors.length > 0}
									/>
									<FieldError errors={field.state.meta.errors} />
								</div>
							)}
						</form.Field>

						<form.Subscribe selector={(state) => state.isSubmitting}>
							{(isSubmitting) => (
								<Button
									type="submit"
									className="w-full"
									disabled={isSubmitting}
								>
									{isSubmitting ? "Signing in…" : "Sign in"}
								</Button>
							)}
						</form.Subscribe>
					</form>
				</CardContent>
			</Card>
		</main>
	);
}
