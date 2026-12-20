// Error thrown for any non-2xx API response.
// The API returns RFC 9457 ProblemDetails, extended with a "code" field
// (e.g. "auth.invalid_credentials") and, for validation failures,
// an "errors" map of camelCase field name -> messages.
export class ApiError extends Error {
  readonly status: number;
  readonly code: string | undefined;
  readonly fieldErrors: Record<string, string[]>;

  constructor(
    status: number,
    message: string,
    code?: string,
    fieldErrors: Record<string, string[]> = {},
  ) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.code = code;
    this.fieldErrors = fieldErrors;
  }

  static async fromResponse(response: Response): Promise<ApiError> {
    const body: unknown = await response.json().catch(() => null);
    const problem = isRecord(body) ? body : {};

    return new ApiError(
      response.status,
      typeof problem.title === "string" ? problem.title : response.statusText,
      typeof problem.code === "string" ? problem.code : undefined,
      isRecord(problem.errors) ? (problem.errors as Record<string, string[]>) : {},
    );
  }
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null;
}
