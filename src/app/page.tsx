"use client";

import { useEffect, useRef, useState } from "react";
import { useRouter } from "next/navigation";
import { motion } from "framer-motion";

import { useReduceMotion } from "@/hooks/use-reduce-motion";
import { useUserStore } from "@/store/user-store";

const MIN_DISPLAY_MS = 1500;
const EXIT_DURATION_MS = 200;

const WIPE_HIDDEN = "polygon(-50% 0%, -50% 0%, -75% 100%, -50% 100%)";
const WIPE_REVEALED = "polygon(-50% 0%, 150% 0%, 125% 100%, -50% 100%)";

export default function SplashPage() {
  const router = useRouter();
  const reduceMotion = useReduceMotion();

  const hasOnboarded = useUserStore((state) => state.hasOnboarded);
  const hasHydrated = useUserStore((state) => state.hasHydrated);

  const [minTimeElapsed, setMinTimeElapsed] = useState(false);
  const [isExiting, setIsExiting] = useState(false);
  const hasStartedExit = useRef(false);

  useEffect(() => {
    const timer = setTimeout(() => setMinTimeElapsed(true), MIN_DISPLAY_MS);
    return () => clearTimeout(timer);
  }, []);

  useEffect(() => {
    if (!minTimeElapsed || !hasHydrated || hasStartedExit.current) return;
    hasStartedExit.current = true;

    setIsExiting(true);
    const destination = hasOnboarded ? "/home" : "/onboarding/services";
    const exitTimer = setTimeout(
      () => router.replace(destination),
      reduceMotion ? 0 : EXIT_DURATION_MS,
    );
    return () => clearTimeout(exitTimer);
  }, [minTimeElapsed, hasHydrated, hasOnboarded, reduceMotion, router]);

  return (
    <motion.div
      className="flex flex-1 flex-col items-center justify-center px-5"
      animate={{ opacity: isExiting ? 0 : 1 }}
      transition={{ duration: reduceMotion ? 0 : EXIT_DURATION_MS / 1000 }}
    >
      <h1 className="sr-only">MatchCut</h1>

      <div className="relative flex flex-col items-center">
        <div
          className="absolute top-1/2 left-1/2 -z-10 size-56 -translate-x-1/2 -translate-y-1/2 rounded-full opacity-60 blur-3xl"
          style={{
            background:
              "radial-gradient(circle, var(--brand-violet) 0%, transparent 70%)",
          }}
          aria-hidden="true"
        />

        <motion.div
          className="bg-brand-violet size-16 rounded-2xl"
          initial={reduceMotion ? { opacity: 0 } : { clipPath: WIPE_HIDDEN }}
          animate={reduceMotion ? { opacity: 1 } : { clipPath: WIPE_REVEALED }}
          transition={{
            duration: reduceMotion ? 0.2 : 0.4,
            ease: "easeOut",
          }}
          aria-hidden="true"
        />

        <motion.p
          className="text-foreground mt-3 text-3xl font-bold tracking-tight"
          initial={{ opacity: 0, y: reduceMotion ? 0 : 8 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{
            duration: 0.25,
            delay: reduceMotion ? 0 : 0.55,
          }}
          aria-hidden="true"
        >
          Match<span className="text-brand-violet">Cut</span>
        </motion.p>

        <motion.p
          className="text-foreground/60 mt-2 text-sm"
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          transition={{
            duration: 0.25,
            delay: reduceMotion ? 0 : 0.65,
          }}
        >
          Stop searching. Start watching.
        </motion.p>
      </div>
    </motion.div>
  );
}
