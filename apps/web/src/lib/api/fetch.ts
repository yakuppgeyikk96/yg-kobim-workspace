import { ApiError } from "./api-error";

export type ApiFetchOptions = Omit<RequestInit, "body"> & {
  // Plain object; serialized to JSON.
  body?: unknown;
};

// Shared fetch wrapper used by both the server and the browser API clients.
// The caller supplies the full URL and any extra headers (e.g. Cookie on the server).
// Throws ApiError for non-2xx responses; returns undefined for empty bodies (204).
export async function apiFetch<T>(url: string, options: ApiFetchOptions = {}): Promise<T> {
  const { body, headers, ...init } = options;

  const requestHeaders = new Headers(headers);
  requestHeaders.set("Accept", "application/json");
  if (body !== undefined) {
    requestHeaders.set("Content-Type", "application/json");
  }

  const response = await fetch(url, {
    ...init,
    headers: requestHeaders,
    body: body === undefined ? undefined : JSON.stringify(body),
  });

  if (!response.ok) {
    throw await ApiError.fromResponse(response);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}
