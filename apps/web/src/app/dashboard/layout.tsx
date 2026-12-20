import { Suspense } from "react";

import { AppSidebar } from "@/components/layout/app-sidebar";
import { DashboardHeader } from "@/components/layout/dashboard-header";
import { SidebarInset, SidebarProvider } from "@/components/ui/sidebar";
import { TooltipProvider } from "@/components/ui/tooltip";
import { requireUser } from "@/features/auth/auth.server";

// The proxy only does a quick pre-check; this is the real gate for every
// /dashboard page. Children render only after the session is confirmed.
async function AuthGuard({ children }: { children: React.ReactNode }) {
  await requireUser();
  return children;
}

export default function DashboardLayout({ children }: LayoutProps<"/dashboard">) {
  return (
    <TooltipProvider>
      <SidebarProvider>
        {/* Shell (sidebar + header) has no user data, so it is prerendered. */}
        <AppSidebar />
        <SidebarInset>
          <DashboardHeader />
          <div className="flex flex-1 flex-col p-6">
            {/* Reading the session is request-time: only the content waits for it. */}
            <Suspense fallback={<p className="text-sm text-muted-foreground">Yükleniyor...</p>}>
              <AuthGuard>{children}</AuthGuard>
            </Suspense>
          </div>
        </SidebarInset>
      </SidebarProvider>
    </TooltipProvider>
  );
}
