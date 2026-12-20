import { CalendarPlus } from "lucide-react";

import { Button } from "@/components/ui/button";

const variants = ["default", "secondary", "outline", "ghost", "destructive", "link"] as const;
const sizes = ["xs", "sm", "default", "lg"] as const;

export default function Home() {
  return (
    <main className="mx-auto flex w-full max-w-3xl flex-1 flex-col gap-10 px-6 py-16">
      <header className="flex flex-col gap-2">
        <h1 className="text-3xl font-semibold tracking-tight">YGKobim</h1>
        <p className="text-muted-foreground">
          İşletmeni kaydet, rezervasyonlarını tek yerden yönet.
        </p>
      </header>

      <section className="flex flex-col gap-3">
        <h2 className="text-sm font-medium text-muted-foreground">Varyantlar</h2>
        <div className="flex flex-wrap gap-2">
          {variants.map((variant) => (
            <Button key={variant} variant={variant}>
              {variant}
            </Button>
          ))}
        </div>
      </section>

      <section className="flex flex-col gap-3">
        <h2 className="text-sm font-medium text-muted-foreground">Boyutlar</h2>
        <div className="flex flex-wrap items-center gap-2">
          {sizes.map((size) => (
            <Button key={size} size={size}>
              {size}
            </Button>
          ))}
        </div>
      </section>

      <section className="flex flex-col gap-3">
        <h2 className="text-sm font-medium text-muted-foreground">İkonlu ve pasif</h2>
        <div className="flex flex-wrap gap-2">
          <Button>
            <CalendarPlus data-icon="inline-start" />
            Rezervasyon al
          </Button>
          <Button variant="outline" disabled>
            Pasif
          </Button>
        </div>
      </section>
    </main>
  );
}
