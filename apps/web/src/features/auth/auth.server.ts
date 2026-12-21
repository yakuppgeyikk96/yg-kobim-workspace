import "server-only";

import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { cache } from "react";

import type { User } from "@/features/users/user";
import { ApiError } from "@/lib/api/api-error";
import { SESSION_COOKIE, serverFetch } from "@/lib/api/server";

export const requireUser = async (): Promise<User> => {
  const user = await getCurrentUser();

  if (!user) {
    redirect("/login");
  }

  return user;
};

// Returns the signed-in user, or null when there is no valid session.
// Wrapped in cache() so layout and page share one /me call per request.
export const getCurrentUser = cache(async (): Promise<User | null> => {
  if (!(await cookies()).has(SESSION_COOKIE)) {
    return null;
  }

  try {
    return await serverFetch<User>("/api/v1/auth/me");
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) {
      return null;
    }
    throw error;
  }
});
