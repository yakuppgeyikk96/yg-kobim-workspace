import { apiFetch, type ApiFetchOptions } from "./fetch";

// Browser -> API calls use relative /api URLs: same origin as the page,
// proxied to .NET by the Next rewrite (dev) or reverse proxy (prod).
// The browser attaches and stores the session cookie by itself.
export function clientFetch<T>(path: string, options: ApiFetchOptions = {}): Promise<T> {
  return apiFetch<T>(path, options);
}
