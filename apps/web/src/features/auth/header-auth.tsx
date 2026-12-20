import Link from "next/link";

import { buttonVariants } from "@/components/ui/button";

import { getCurrentUser } from "./auth.server";
import { ProfileMenu } from "./profile-menu";

// Right side of the site header. Reads the session, so it is request-time:
// render it inside <Suspense> to keep the rest of the header prerendered.
export async function HeaderAuth() {
  const user = await getCurrentUser();

  if (user) {
    return <ProfileMenu user={user} />;
  }

  return (
    <>
      <Link href="/login" className={buttonVariants({ variant: "ghost" })}>
        Giriş yap
      </Link>
      <Link href="/register" className={buttonVariants()}>
        Kayıt ol
      </Link>
    </>
  );
}
