import { ApiError } from "./api-error";

// User-facing messages for the API's error codes (Error.Code in the backend).
const messagesByCode: Record<string, string> = {
  "auth.invalid_credentials": "E-posta veya şifre hatalı.",
  "auth.email_already_exists": "Bu e-posta adresiyle kayıtlı bir hesap zaten var.",
  "users.not_found": "Kullanıcı bulunamadı.",
  validation_failed: "Lütfen formdaki hataları düzeltin.",
};

// Fallbacks for responses without a known code.
const messagesByStatus: Record<number, string> = {
  401: "Oturumunuz sona erdi. Lütfen tekrar giriş yapın.",
  403: "Bu işlem için yetkiniz yok.",
  404: "Aradığınız kayıt bulunamadı.",
  429: "Çok fazla deneme yaptınız. Lütfen biraz sonra tekrar deneyin.",
};

// Turns anything thrown by an API call into a message to show the user.
export function getErrorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    return (
      (error.code && messagesByCode[error.code]) ||
      messagesByStatus[error.status] ||
      (error.status >= 500
        ? "Sunucuda bir hata oluştu. Lütfen daha sonra tekrar deneyin."
        : "İşlem gerçekleştirilemedi.")
    );
  }

  // fetch rejects (TypeError) when the server can't be reached at all.
  return "Sunucuya ulaşılamadı. Bağlantınızı kontrol edip tekrar deneyin.";
}
