"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { Bookmark, CircleUserRound, Home, UsersRound } from "lucide-react";

import { cn } from "@/lib/utils";

const NAV_ITEMS = [
  { href: "/home", label: "Home", icon: Home },
  { href: "/watchlist", label: "Watchlist", icon: Bookmark },
  { href: "/group", label: "Group Pick", icon: UsersRound },
  { href: "/profile", label: "Profile", icon: CircleUserRound },
] as const;

/**
 * Persistent left rail for tablet/desktop viewports - replaces the bottom
 * TabBar once there's enough width for a real navigation column instead of a
 * mobile-app-style tab strip. Hidden below md; TabBar is hidden at md+.
 */
export function SideNav() {
  const pathname = usePathname();

  return (
    <nav
      className="border-border-subtle bg-surface-1/40 hidden w-60 shrink-0 flex-col gap-1 border-r px-3 py-6 md:flex"
      aria-label="Primary"
    >
      <div className="text-foreground px-3 pb-6 text-lg font-bold tracking-tight">
        MatchCut
      </div>
      {NAV_ITEMS.map(({ href, label, icon: Icon }) => {
        const active = pathname === href || pathname?.startsWith(`${href}/`);
        return (
          <Link
            key={href}
            href={href}
            aria-current={active ? "page" : undefined}
            className={cn(
              "flex items-center gap-3 rounded-lg px-3 py-2.5 text-[15px] font-medium transition-colors",
              active
                ? "bg-surface-2 text-foreground"
                : "text-text-secondary hover:bg-surface-1 hover:text-foreground",
            )}
          >
            <Icon
              className="size-5 shrink-0"
              strokeWidth={1.5}
              fill={active ? "currentColor" : "none"}
              aria-hidden="true"
            />
            {label}
          </Link>
        );
      })}
    </nav>
  );
}
