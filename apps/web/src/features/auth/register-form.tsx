"use client";

import { useRouter } from "next/navigation";
import { useActionState } from "react";
import { z } from "zod";

import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Field, FieldDescription, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { ApiError } from "@/lib/api/api-error";
import { getErrorMessage } from "@/lib/api/api-error-messages";
import type { FormState } from "@/lib/forms/form-state";

import { register } from "./auth.client";
import { type RegisterInput, registerSchema } from "./register-schema";

const initialState: FormState<RegisterInput> = {
  values: { firstName: "", lastName: "", email: "", password: "" },
  fieldErrors: {},
};

export function RegisterForm() {
  const router = useRouter();

  // Runs in the browser: register() is a client fetch, so the API's
  // Set-Cookie lands directly in the browser (the user is signed in right away).
  async function registerAction(
    _previous: FormState<RegisterInput>,
    formData: FormData,
  ): Promise<FormState<RegisterInput>> {
    const values: RegisterInput = {
      firstName: String(formData.get("firstName") ?? ""),
      lastName: String(formData.get("lastName") ?? ""),
      email: String(formData.get("email") ?? ""),
      password: String(formData.get("password") ?? ""),
    };

    const parsed = registerSchema.safeParse(values);
    if (!parsed.success) {
      return { values, fieldErrors: z.flattenError(parsed.error).fieldErrors };
    }

    try {
      await register(parsed.data);
    } catch (error) {
      // A taken email belongs to the email field, not the whole form.
      if (error instanceof ApiError && error.code === "auth.email_already_exists") {
        return { values, fieldErrors: { email: [getErrorMessage(error)] } };
      }

      return {
        values,
        fieldErrors: error instanceof ApiError ? error.fieldErrors : {},
        formError: getErrorMessage(error),
      };
    }

    // refresh() makes server components re-read the new session cookie.
    router.push("/");
    router.refresh();
    return { values, fieldErrors: {} };
  }

  const [state, formAction, pending] = useActionState(registerAction, initialState);

  return (
    <Card className="w-full max-w-sm">
      <CardHeader>
        <CardTitle>Kayıt ol</CardTitle>
        <CardDescription>Birkaç bilgiyle hemen hesabını oluştur.</CardDescription>
      </CardHeader>
      <CardContent>
        <form action={formAction} noValidate>
          <FieldGroup>
            {state.formError && (
              <p role="alert" className="text-sm text-destructive">
                {state.formError}
              </p>
            )}

            <div className="grid grid-cols-2 gap-4">
              <Field data-invalid={!!state.fieldErrors.firstName}>
                <FieldLabel htmlFor="firstName">Ad</FieldLabel>
                <Input
                  id="firstName"
                  name="firstName"
                  autoComplete="given-name"
                  defaultValue={state.values.firstName}
                  aria-invalid={!!state.fieldErrors.firstName}
                  disabled={pending}
                />
                <FieldError
                  errors={state.fieldErrors.firstName?.map((message) => ({ message }))}
                />
              </Field>

              <Field data-invalid={!!state.fieldErrors.lastName}>
                <FieldLabel htmlFor="lastName">Soyad</FieldLabel>
                <Input
                  id="lastName"
                  name="lastName"
                  autoComplete="family-name"
                  defaultValue={state.values.lastName}
                  aria-invalid={!!state.fieldErrors.lastName}
                  disabled={pending}
                />
                <FieldError
                  errors={state.fieldErrors.lastName?.map((message) => ({ message }))}
                />
              </Field>
            </div>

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
                autoComplete="new-password"
                defaultValue={state.values.password}
                aria-invalid={!!state.fieldErrors.password}
                disabled={pending}
              />
              <FieldDescription>En az 8 karakter.</FieldDescription>
              <FieldError errors={state.fieldErrors.password?.map((message) => ({ message }))} />
            </Field>

            <Button type="submit" disabled={pending}>
              {pending ? "Hesap oluşturuluyor..." : "Kayıt ol"}
            </Button>
          </FieldGroup>
        </form>
      </CardContent>
    </Card>
  );
}
