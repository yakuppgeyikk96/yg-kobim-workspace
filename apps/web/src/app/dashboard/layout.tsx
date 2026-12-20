import { Suspense } from "react";

import { requireUser } from "@/features/auth/auth.server";

// The proxy only does a quick pre-check; this is the real gate for every
// /dashboard page. Children render only after the session is confirmed.
async function AuthGuard({ children }: { children: React.ReactNode }) {
  await requireUser();
  return children;
}

export default function DashboardLayout({ children }: LayoutProps<"/dashboard">) {
  return (
    // Reading the session is request-time, so it must sit inside Suspense
    // (Cache Components).
    <Suspense fallback={<p className="p-6 text-sm text-muted-foreground">Yükleniyor...</p>}>
      <AuthGuard>{children}</AuthGuard>
    </Suspense>
  );
}
