// State returned by a form action and kept by useActionState.
// Client-side (Zod) and server-side (ApiError) validation errors are both
// normalized into fieldErrors, so a form renders them the same way.
export type FormState<TValues extends Record<string, unknown>> = {
  // Last submitted values. React resets uncontrolled inputs after an action,
  // so inputs read these back via defaultValue to keep what the user typed.
  values: TValues;
  // Field name -> messages; keys match the API's camelCase field names.
  fieldErrors: Partial<Record<keyof TValues & string, string[]>>;
  // Error not tied to a single field (e.g. invalid credentials, rate limit).
  formError?: string;
};
