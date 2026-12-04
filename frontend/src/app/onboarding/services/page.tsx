"use client";

import { useRouter } from "next/navigation";
import { motion } from "framer-motion";

import { NavBar } from "@/components/matchcut/nav-bar";
import { ProgressIndicator } from "@/components/matchcut/progress-indicator";
import { ServiceTile } from "@/components/matchcut/service-tile";
import { Button } from "@/components/ui/button";
import { STREAMING_SERVICES } from "@/lib/mock/streaming-services";
import { useUserStore } from "@/store/user-store";

export default function OnboardingServicesPage() {
  const router = useRouter();
  const hasOnboarded = useUserStore((state) => state.hasOnboarded);
  const subscribedServices = useUserStore((state) => state.subscribedServices);
  const toggleService = useUserStore((state) => state.toggleService);

  const hasSelection = subscribedServices.length > 0;

  function handleContinue() {
    if (hasOnboarded) {
      router.push("/profile");
    } else {
      router.push("/onboarding/favorites");
    }
  }

  return (
    <div className="flex flex-1 flex-col overflow-hidden">
      {hasOnboarded ? (
        <NavBar
          onBack={() => router.push("/profile")}
          backLabel="Back to profile"
        />
      ) : null}

      <div className="mx-auto flex w-full max-w-3xl flex-col gap-6 px-5 pt-5 lg:px-8">
        {hasOnboarded ? null : (
          <ProgressIndicator totalSteps={2} currentStep={1} />
        )}
        <div className="flex flex-col gap-2">
          <h1 className="text-foreground text-2xl font-semibold">
            What do you already subscribe to?
          </h1>
          <p className="text-text-secondary text-[15px]">
            We&rsquo;ll only show you what you can actually watch.
          </p>
        </div>
      </div>

      <div className="flex-1 overflow-y-auto px-5 py-6 lg:px-8">
        <div className="mx-auto grid w-full max-w-3xl grid-cols-3 gap-3 sm:grid-cols-4">
          {STREAMING_SERVICES.map((service, index) => (
            <motion.div
              key={service.id}
              initial={{ opacity: 0, y: 8 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{
                duration: 0.25,
                delay: Math.min(index * 0.02, 0.3),
              }}
            >
              <ServiceTile
                service={service}
                selected={subscribedServices.includes(service.id)}
                onToggle={() => toggleService(service.id)}
              />
            </motion.div>
          ))}
        </div>
      </div>

      <div className="border-border-subtle pb-safe border-t px-5 pt-4 pb-5">
        <div className="mx-auto w-full max-w-3xl lg:px-3">
          <Button
            className="w-full sm:w-auto sm:min-w-64"
            disabled={!hasSelection}
            onClick={handleContinue}
          >
            {hasOnboarded ? "Save" : "Continue"}
          </Button>
        </div>
      </div>
    </div>
  );
}
