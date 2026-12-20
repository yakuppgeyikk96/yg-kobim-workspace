import { SiteHeader } from "@/components/layout/site-header";

// Layout for the public site (home, login, register, ...). The dashboard has its own.
// Returns a fragment so pages stay direct children of the root flex column
// and can use flex-1 to fill the remaining height.
export default function SiteLayout({ children }: LayoutProps<"/">) {
  return (
    <>
      <SiteHeader />
      {children}
    </>
  );
}
