"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { Bookmark, CircleUserRound, Home, UsersRound } from "lucide-react";

import { cn } from "@/lib/utils";

const TABS = [
  { href: "/home", label: "Home", icon: Home, emphasized: false },
  { href: "/watchlist", label: "Watchlist", icon: Bookmark, emphasized: false },
  { href: "/group", label: "Group", icon: UsersRound, emphasized: true },
  {
    href: "/profile",
    label: "Profile",
    icon: CircleUserRound,
    emphasized: false,
  },
] as const;

export function TabBar() {
  const pathname = usePathname();

  return (
    <nav
      className="pb-safe border-border-subtle bg-background flex shrink-0 border-t md:hidden"
      aria-label="Primary"
    >
      {TABS.map(({ href, label, icon: Icon, emphasized }) => {
        const active = pathname === href || pathname?.startsWith(`${href}/`);

        return (
          <Link
            key={href}
            href={href}
            aria-current={active ? "page" : undefined}
            className="flex min-h-11 flex-1 flex-col items-center justify-center gap-1 py-2"
          >
            <span
              className={cn(
                "flex items-center justify-center rounded-full transition-colors",
                emphasized
                  ? "bg-brand-violet text-text-on-brand -mt-2 size-11"
                  : "size-6",
                !emphasized &&
                  (active ? "text-brand-violet" : "text-text-secondary"),
              )}
            >
              <Icon
                className="size-5"
                strokeWidth={1.5}
                fill={active && !emphasized ? "currentColor" : "none"}
                aria-hidden="true"
              />
            </span>
            <span
              className={cn(
                "text-[10px]",
                !emphasized && active
                  ? "text-brand-violet font-medium"
                  : "text-text-secondary",
              )}
            >
              {label}
            </span>
          </Link>
        );
      })}
    </nav>
  );
}
