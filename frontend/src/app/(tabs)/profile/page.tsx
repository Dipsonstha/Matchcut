"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import {
  Bell,
  Clock,
  Globe,
  Info,
  LogOut,
  MonitorPlay,
  ShieldCheck,
  Sparkles,
  Star,
  UsersRound,
  Zap,
} from "lucide-react";

import { ConfirmDialog } from "@/components/matchcut/confirm-dialog";
import { PremiumBadge } from "@/components/matchcut/premium-badge";
import {
  SettingsGroup,
  SettingsNavRow,
  SettingsSectionLabel,
  SettingsToggleRow,
  SettingsValueRow,
} from "@/components/matchcut/settings-row";
import { Avatar } from "@/components/ui/avatar";
import { getStreamingService } from "@/lib/mock/streaming-services";
import { useSettingsStore } from "@/store/settings-store";
import { useToastStore } from "@/store/toast-store";
import { useUserStore } from "@/store/user-store";

export default function ProfilePage() {
  const router = useRouter();
  const name = useUserStore((state) => state.name);
  const subscribedServices = useUserStore((state) => state.subscribedServices);
  const favoriteMovieIds = useUserStore((state) => state.favoriteMovieIds);
  const resetOnboarding = useUserStore((state) => state.resetOnboarding);

  const pushNotifications = useSettingsStore(
    (state) => state.pushNotifications,
  );
  const leavingSoonAlerts = useSettingsStore(
    (state) => state.leavingSoonAlerts,
  );
  const groupPickInvites = useSettingsStore((state) => state.groupPickInvites);
  const reduceMotion = useSettingsStore((state) => state.reduceMotion);
  const autoAdvance = useSettingsStore((state) => state.autoAdvance);
  const familyFiltersEnabled = useSettingsStore(
    (state) => state.familyFiltersEnabled,
  );
  const toggleSetting = useSettingsStore((state) => state.toggle);

  const showToast = useToastStore((state) => state.show);

  const [logoutConfirmOpen, setLogoutConfirmOpen] = useState(false);

  const serviceNames = subscribedServices.map(
    (id) => getStreamingService(id).name,
  );
  const servicesSubtitle =
    serviceNames.length === 0
      ? "None connected"
      : serviceNames.length <= 2
        ? serviceNames.join(", ")
        : `${serviceNames.slice(0, 2).join(", ")} & ${serviceNames.length - 2} more`;

  function handleLogout() {
    resetOnboarding();
    router.push("/");
  }

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-1 flex-col gap-7 px-5 pt-4 pb-8 lg:px-8">
      <div className="flex items-center gap-4">
        <Avatar name={name} size={56} className="shrink-0 text-2xl" />
        <div className="min-w-0 flex-1">
          <p className="text-foreground truncate text-xl font-semibold">
            {name}
          </p>
          <p className="text-text-secondary text-sm">
            {serviceNames.length}{" "}
            {serviceNames.length === 1 ? "service" : "services"} connected
          </p>
        </div>
      </div>

      <section className="flex flex-col gap-2">
        <SettingsSectionLabel>Account</SettingsSectionLabel>
        <SettingsGroup>
          <SettingsNavRow
            icon={MonitorPlay}
            label="Streaming Services"
            subtitle={servicesSubtitle}
            onClick={() => router.push("/onboarding/services")}
          />
          <SettingsNavRow
            icon={Star}
            label="Taste Profile"
            subtitle={`${favoriteMovieIds.length} movies rated`}
            onClick={() => router.push("/onboarding/favorites")}
          />
        </SettingsGroup>
      </section>

      <section className="flex flex-col gap-2">
        <SettingsSectionLabel>Filters</SettingsSectionLabel>
        <SettingsGroup>
          <SettingsToggleRow
            icon={ShieldCheck}
            label="Family Filters"
            checked={familyFiltersEnabled}
            onCheckedChange={() => toggleSetting("familyFiltersEnabled")}
            disabled
            disabledCaption="Set up household first"
            trailing={<PremiumBadge />}
          />
          <SettingsNavRow
            icon={Globe}
            label="Language Preferences"
            subtitle="English"
            onClick={() => showToast("More languages coming soon")}
          />
        </SettingsGroup>
      </section>

      <section className="flex flex-col gap-2">
        <SettingsSectionLabel>Notifications</SettingsSectionLabel>
        <SettingsGroup>
          <SettingsToggleRow
            icon={Bell}
            label="Push Notifications"
            checked={pushNotifications}
            onCheckedChange={() => toggleSetting("pushNotifications")}
          />
          <SettingsToggleRow
            icon={Clock}
            label="Leaving Soon Alerts"
            checked={leavingSoonAlerts}
            onCheckedChange={() => toggleSetting("leavingSoonAlerts")}
          />
          <SettingsToggleRow
            icon={UsersRound}
            label="Group Pick Invites"
            checked={groupPickInvites}
            onCheckedChange={() => toggleSetting("groupPickInvites")}
          />
        </SettingsGroup>
      </section>

      <section className="flex flex-col gap-2">
        <SettingsSectionLabel>Accessibility</SettingsSectionLabel>
        <SettingsGroup>
          <SettingsToggleRow
            icon={Sparkles}
            label="Reduce Motion"
            checked={reduceMotion}
            onCheckedChange={() => toggleSetting("reduceMotion")}
          />
          <SettingsToggleRow
            icon={Zap}
            label="Auto-advance on Home"
            checked={autoAdvance}
            onCheckedChange={() => toggleSetting("autoAdvance")}
          />
        </SettingsGroup>
      </section>

      <section className="flex flex-col gap-2">
        <SettingsSectionLabel>About</SettingsSectionLabel>
        <SettingsGroup>
          <SettingsValueRow icon={Info} label="Version" value="0.1.0" />
        </SettingsGroup>
      </section>

      <button
        type="button"
        onClick={() => setLogoutConfirmOpen(true)}
        className="text-signal-red mt-3 flex items-center justify-center gap-2 py-3 text-[15px] font-medium"
      >
        <LogOut className="size-4" aria-hidden="true" />
        Log out
      </button>

      <ConfirmDialog
        open={logoutConfirmOpen}
        onOpenChange={setLogoutConfirmOpen}
        title="Log out of MatchCut?"
        description="You'll need to redo onboarding to sign back in."
        confirmLabel="Log out"
        destructive
        onConfirm={handleLogout}
      />
    </div>
  );
}
