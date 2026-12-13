/** Message for an error caught by a route's errorComponent (typed `unknown`). */
export function errorMessage(error: unknown) {
	return error instanceof Error ? error.message : "Something went wrong.";
}
