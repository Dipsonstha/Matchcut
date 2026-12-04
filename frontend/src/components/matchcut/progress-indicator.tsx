import { cn } from "@/lib/utils";

interface ProgressIndicatorProps {
  totalSteps: number;
  currentStep: number;
  className?: string;
}

export function ProgressIndicator({
  totalSteps,
  currentStep,
  className,
}: ProgressIndicatorProps) {
  return (
    <div
      className={cn("flex gap-2", className)}
      role="progressbar"
      aria-valuenow={currentStep}
      aria-valuemin={1}
      aria-valuemax={totalSteps}
      aria-label={`Step ${currentStep} of ${totalSteps}`}
    >
      {Array.from({ length: totalSteps }, (_, index) => (
        <div
          key={index}
          className={cn(
            "rounded-pill h-1 flex-1 transition-colors",
            index < currentStep ? "bg-brand-violet" : "bg-surface-2",
          )}
        />
      ))}
    </div>
  );
}
