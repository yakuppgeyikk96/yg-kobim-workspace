import { z } from "zod";

// Mirrors YGKobim.Application.Auth.LoginCommandValidator.
// Login only checks presence: format/length rules belong to register,
// and a wrong value simply ends in "invalid credentials".
export const loginSchema = z.object({
  email: z.string().trim().min(1, { error: "E-posta zorunludur." }),
  password: z
    .string()
    .min(1, { error: "Şifre zorunludur." })
    .max(128, { error: "Şifre en fazla 128 karakter olabilir." }),
});

export type LoginInput = z.infer<typeof loginSchema>;
