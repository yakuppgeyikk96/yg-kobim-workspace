"use client";

import {
  ArrowLeft,
  CalendarDays,
  Clock,
  LayoutDashboard,
  type LucideIcon,
  Scissors,
  Settings,
} from "lucide-react";
import Link from "next/link";
import { usePathname } from "next/navigation";

import {
  Sidebar,
  SidebarContent,
  SidebarFooter,
  SidebarGroup,
  SidebarGroupContent,
  SidebarHeader,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarRail,
} from "@/components/ui/sidebar";

type NavItem = { href: string; label: string; icon: LucideIcon };

// Placeholder routes (except the overview) until the pages exist.
const navItems: NavItem[] = [
  { href: "/dashboard", label: "Genel bakış", icon: LayoutDashboard },
  { href: "/dashboard/reservations", label: "Rezervasyonlar", icon: CalendarDays },
  { href: "/dashboard/services", label: "Hizmetler", icon: Scissors },
  { href: "/dashboard/hours", label: "Çalışma saatleri", icon: Clock },
  { href: "/dashboard/settings", label: "İşletme ayarları", icon: Settings },
];

// The overview matches only itself; other items also match their sub-pages.
function isActive(pathname: string, href: string) {
  return href === "/dashboard" ? pathname === href : pathname.startsWith(href);
}

export function AppSidebar() {
  const pathname = usePathname();

  return (
    // "icon": collapses to an icon strip (labels shown as tooltips).
    <Sidebar collapsible="icon">
      <SidebarHeader>
        <SidebarMenu>
          <SidebarMenuItem>
            <SidebarMenuButton size="lg" render={<Link href="/dashboard" />}>
              <span className="flex size-8 shrink-0 items-center justify-center rounded-lg bg-primary text-sm font-semibold text-primary-foreground">
                Y
              </span>
              <span className="font-semibold tracking-tight">YGKobim</span>
            </SidebarMenuButton>
          </SidebarMenuItem>
        </SidebarMenu>
      </SidebarHeader>

      <SidebarContent>
        <SidebarGroup>
          <SidebarGroupContent>
            <SidebarMenu>
              {navItems.map((item) => (
                <SidebarMenuItem key={item.href}>
                  <SidebarMenuButton
                    render={<Link href={item.href} />}
                    isActive={isActive(pathname, item.href)}
                    tooltip={item.label}
                  >
                    <item.icon />
                    <span>{item.label}</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              ))}
            </SidebarMenu>
          </SidebarGroupContent>
        </SidebarGroup>
      </SidebarContent>

      <SidebarFooter>
        <SidebarMenu>
          <SidebarMenuItem>
            <SidebarMenuButton render={<Link href="/" />} tooltip="Siteye dön">
              <ArrowLeft />
              <span>Siteye dön</span>
            </SidebarMenuButton>
          </SidebarMenuItem>
        </SidebarMenu>
      </SidebarFooter>

      {/* Thin edge strip that toggles the sidebar on click. */}
      <SidebarRail />
    </Sidebar>
  );
}
