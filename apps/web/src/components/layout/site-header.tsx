import Link from "next/link";
import { Suspense } from "react";

import { HeaderAuth } from "@/features/auth/header-auth";

// Top-level navigation of the public site. Placeholder routes until the pages exist.
const navItems = [{ href: "/businesses", label: "İşletmeler" }];

export function SiteHeader() {
  return (
    <header className="sticky top-0 z-40 border-b bg-background/80 backdrop-blur">
      <div className="mx-auto flex h-14 w-full max-w-6xl items-center gap-6 px-6">
        <Link href="/" className="text-lg font-semibold tracking-tight">
          YGKobim
        </Link>

        <nav className="flex items-center gap-4 text-sm text-muted-foreground">
          {navItems.map((item) => (
            <Link key={item.href} href={item.href} className="transition-colors hover:text-foreground">
              {item.label}
            </Link>
          ))}
        </nav>

        {/* Request-time part: the rest of the header stays prerendered. */}
        <div className="ml-auto flex items-center gap-2">
          <Suspense fallback={<div className="size-8 animate-pulse rounded-full bg-muted" />}>
            <HeaderAuth />
          </Suspense>
        </div>
      </div>
    </header>
  );
}
