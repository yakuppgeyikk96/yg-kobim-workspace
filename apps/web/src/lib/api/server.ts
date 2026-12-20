import "server-only";

import { cookies } from "next/headers";

import { apiFetch, type ApiFetchOptions } from "./fetch";

// Server -> API calls go straight to .NET, not through Next's /api rewrite.
const API_URL = process.env.API_URL ?? "http://localhost:5174";

export const SESSION_COOKIE = "ygk_session";

// Calls the API on behalf of the current request.
// There is no browser here, so the session cookie is forwarded explicitly;
// only ygk_session is sent, not every cookie the browser had.
export async function serverFetch<T>(path: string, options: ApiFetchOptions = {}): Promise<T> {
  const session = (await cookies()).get(SESSION_COOKIE);

  const headers = new Headers(options.headers);
  if (session) {
    headers.set("Cookie", `${SESSION_COOKIE}=${session.value}`);
  }

  return apiFetch<T>(`${API_URL}${path}`, { ...options, headers });
}
