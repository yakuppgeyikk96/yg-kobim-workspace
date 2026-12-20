import { Suspense } from "react";

import { Separator } from "@/components/ui/separator";
import { SidebarTrigger } from "@/components/ui/sidebar";
import { HeaderAuth } from "@/features/auth/header-auth";

// Top bar of the dashboard. Static except the profile menu,
// which reads the session and therefore sits inside Suspense.
export function DashboardHeader() {
  return (
    <header className="sticky top-0 z-30 flex h-14 shrink-0 items-center gap-2 border-b bg-background/80 px-4 backdrop-blur">
      <SidebarTrigger className="-ml-1" />
      <Separator orientation="vertical" className="mx-1 h-4 data-vertical:self-center" />
      {/* Page title / breadcrumb: to be added per page. */}

      <div className="ml-auto flex items-center gap-2">
        <Suspense fallback={<div className="size-8 animate-pulse rounded-full bg-muted" />}>
          <HeaderAuth />
        </Suspense>
      </div>
    </header>
  );
}
