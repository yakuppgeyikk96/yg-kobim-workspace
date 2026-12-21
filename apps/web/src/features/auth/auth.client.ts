import type { User } from "@/features/users/user";
import { clientFetch } from "@/lib/api/client";

import type { LoginInput } from "./login-schema";
import type { RegisterInput } from "./register-schema";

// Auth requests made from the browser, so the session cookie the API sets
// (login/register) or clears (logout) lands directly in the browser.

export function login(body: LoginInput): Promise<User> {
  return clientFetch<User>("/api/v1/auth/login", { method: "POST", body });
}

export function register(body: RegisterInput): Promise<User> {
  return clientFetch<User>("/api/v1/auth/register", { method: "POST", body });
}

export function logout(): Promise<void> {
  return clientFetch<void>("/api/v1/auth/logout", { method: "POST" });
}

export function logoutAll(): Promise<void> {
  return clientFetch<void>("/api/v1/auth/logout-all", { method: "POST" });
}
