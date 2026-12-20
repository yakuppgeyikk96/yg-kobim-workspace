import { z } from "zod";

// Mirrors YGKobim.Application.Auth.RegisterCommandValidator
// (UserConstraints: email 256, names 100; PasswordRules: 8-128).
export const registerSchema = z.object({
  email: z
    .string()
    .trim()
    .min(1, { error: "E-posta zorunludur." })
    .max(256, { error: "E-posta en fazla 256 karakter olabilir." })
    .pipe(z.email({ error: "Geçerli bir e-posta adresi girin." })),
  password: z
    .string()
    .min(8, { error: "Şifre en az 8 karakter olmalıdır." })
    .max(128, { error: "Şifre en fazla 128 karakter olabilir." }),
  firstName: z
    .string()
    .trim()
    .min(1, { error: "Ad zorunludur." })
    .max(100, { error: "Ad en fazla 100 karakter olabilir." }),
  lastName: z
    .string()
    .trim()
    .min(1, { error: "Soyad zorunludur." })
    .max(100, { error: "Soyad en fazla 100 karakter olabilir." }),
});

export type RegisterInput = z.infer<typeof registerSchema>;
