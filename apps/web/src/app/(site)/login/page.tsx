import type { Metadata } from "next";
import Link from "next/link";

import { LoginForm } from "@/features/auth/login-form";

export const metadata: Metadata = {
  title: "Giriş yap · YGKobim",
};

export default function LoginPage() {
  return (
    <main className="flex flex-1 flex-col items-center justify-center gap-4 px-6 py-16">
      <LoginForm />
      <p className="text-sm text-muted-foreground">
        Hesabın yok mu?{" "}
        <Link href="/register" className="font-medium text-primary hover:underline">
          Kayıt ol
        </Link>
      </p>
    </main>
  );
}
