import type { Metadata } from "next";
import Link from "next/link";

import { RegisterForm } from "@/features/auth/register-form";

export const metadata: Metadata = {
  title: "Kayıt ol · YGKobim",
};

export default function RegisterPage() {
  return (
    <main className="flex flex-1 flex-col items-center justify-center gap-4 px-6 py-16">
      <RegisterForm />
      <p className="text-sm text-muted-foreground">
        Zaten hesabın var mı?{" "}
        <Link href="/login" className="font-medium text-primary hover:underline">
          Giriş yap
        </Link>
      </p>
    </main>
  );
}
