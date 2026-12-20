"use client";

import { useRouter } from "next/navigation";
import { useActionState } from "react";
import { z } from "zod";

import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Field, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { ApiError } from "@/lib/api/api-error";
import { getErrorMessage } from "@/lib/api/api-error-messages";
import type { FormState } from "@/lib/forms/form-state";

import { login } from "./auth.client";
import { type LoginInput, loginSchema } from "./login-schema";

const initialState: FormState<LoginInput> = {
  values: { email: "", password: "" },
  fieldErrors: {},
};

export function LoginForm() {
  const router = useRouter();

  // Runs in the browser: login() is a client fetch, so the API's
  // Set-Cookie lands directly in the browser.
  async function loginAction(
    _previous: FormState<LoginInput>,
    formData: FormData,
  ): Promise<FormState<LoginInput>> {
    const values: LoginInput = {
      email: String(formData.get("email") ?? ""),
      password: String(formData.get("password") ?? ""),
    };

    const parsed = loginSchema.safeParse(values);
    if (!parsed.success) {
      return { values, fieldErrors: z.flattenError(parsed.error).fieldErrors };
    }

    try {
      await login(parsed.data);
    } catch (error) {
      return {
        // Keep the email, clear the password after a failed attempt.
        values: { ...values, password: "" },
        fieldErrors: error instanceof ApiError ? error.fieldErrors : {},
        formError: getErrorMessage(error),
      };
    }

    // refresh() makes server components re-read the new session cookie.
    router.push("/");
    router.refresh();
    return { values, fieldErrors: {} };
  }

  const [state, formAction, pending] = useActionState(loginAction, initialState);

  return (
    <Card className="w-full max-w-sm">
      <CardHeader>
        <CardTitle>Giriş yap</CardTitle>
        <CardDescription>Hesabına e-posta ve şifrenle giriş yap.</CardDescription>
      </CardHeader>
      <CardContent>
        <form action={formAction} noValidate>
          <FieldGroup>
            {state.formError && (
              <p role="alert" className="text-sm text-destructive">
                {state.formError}
              </p>
            )}

            <Field data-invalid={!!state.fieldErrors.email}>
              <FieldLabel htmlFor="email">E-posta</FieldLabel>
              <Input
                id="email"
                name="email"
                type="email"
                autoComplete="email"
                defaultValue={state.values.email}
                aria-invalid={!!state.fieldErrors.email}
                disabled={pending}
              />
              <FieldError errors={state.fieldErrors.email?.map((message) => ({ message }))} />
            </Field>

            <Field data-invalid={!!state.fieldErrors.password}>
              <FieldLabel htmlFor="password">Şifre</FieldLabel>
              <Input
                id="password"
                name="password"
                type="password"
                autoComplete="current-password"
                defaultValue={state.values.password}
                aria-invalid={!!state.fieldErrors.password}
                disabled={pending}
              />
              <FieldError errors={state.fieldErrors.password?.map((message) => ({ message }))} />
            </Field>

            <Button type="submit" disabled={pending}>
              {pending ? "Giriş yapılıyor..." : "Giriş yap"}
            </Button>
          </FieldGroup>
        </form>
      </CardContent>
    </Card>
  );
}
