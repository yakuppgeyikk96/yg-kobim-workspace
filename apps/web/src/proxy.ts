import { NextRequest, NextResponse } from "next/server";
import { getCurrentUser } from "./features/auth/auth.server";

const SESSION_COOKIE = "ygk_session";

export async function proxy(request: NextRequest) {
  const { pathname } = request.nextUrl;
  const isAuthPage = pathname === "/login" || pathname === "/register";

  const user = await getCurrentUser();

  if (!user) {
    const response = isAuthPage
      ? NextResponse.next()
      : NextResponse.redirect(new URL("/login", request.nextUrl));
    response.cookies.delete(SESSION_COOKIE);
    return response;
  }

  if (isAuthPage) {
    return NextResponse.redirect(new URL("/", request.nextUrl));
  }

  return NextResponse.next();
}

export const config = {
  matcher: [
    "/dashboard/:path*",
    { source: "/login", has: [{ type: "cookie", key: "ygk_session" }] },
    { source: "/register", has: [{ type: "cookie", key: "ygk_session" }] },
  ],
};
