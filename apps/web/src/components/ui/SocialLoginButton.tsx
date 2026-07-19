import type { ReactNode } from 'react';
import { motion, type HTMLMotionProps } from 'framer-motion';
import { cn } from '../../lib/cn';
import { tapScale } from '../../design-system/motion';

export type SocialProvider = 'google' | 'github' | 'microsoft';

export type SocialLoginButtonProps = HTMLMotionProps<'button'> & {
  provider: SocialProvider;
};

const providerConfig: Record<SocialProvider, { label: string; icon: ReactNode }> = {
  google: {
    label: 'Continue with Google',
    icon: (
      <svg width="18" height="18" viewBox="0 0 24 24" aria-hidden="true">
        <path fill="#EA4335" d="M12 11.2v3.6h5.1c-.2 1.2-1.6 3.5-5.1 3.5-3.1 0-5.6-2.6-5.6-5.8S8.9 6.7 12 6.7c1.8 0 3 .8 3.7 1.4l2.5-2.4C16.9 4.3 14.6 3.3 12 3.3 6.9 3.3 2.7 7.5 2.7 12.5S6.9 21.7 12 21.7c6.9 0 8.5-4.8 8.5-7.3 0-.5 0-.9-.1-1.2H12z" />
      </svg>
    ),
  },
  github: {
    label: 'Continue with GitHub',
    icon: (
      <svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
        <path d="M12 2C6.48 2 2 6.58 2 12.26c0 4.52 2.87 8.35 6.84 9.7.5.1.68-.22.68-.48 0-.24-.01-.87-.01-1.7-2.78.62-3.37-1.36-3.37-1.36-.45-1.18-1.1-1.5-1.1-1.5-.9-.64.07-.63.07-.63 1 .07 1.53 1.05 1.53 1.05.89 1.56 2.34 1.11 2.91.85.09-.67.35-1.11.63-1.37-2.22-.26-4.56-1.14-4.56-5.07 0-1.12.39-2.03 1.03-2.75-.1-.26-.45-1.32.1-2.74 0 0 .84-.27 2.75 1.05A9.2 9.2 0 0112 6.84c.85.004 1.71.12 2.51.35 1.91-1.32 2.75-1.05 2.75-1.05.55 1.42.2 2.48.1 2.74.64.72 1.03 1.63 1.03 2.75 0 3.94-2.34 4.81-4.57 5.07.36.32.68.94.68 1.9 0 1.37-.01 2.47-.01 2.8 0 .27.18.59.69.48A10.03 10.03 0 0022 12.26C22 6.58 17.52 2 12 2z" />
      </svg>
    ),
  },
  microsoft: {
    label: 'Continue with Microsoft',
    icon: (
      <svg width="18" height="18" viewBox="0 0 24 24" aria-hidden="true">
        <path fill="#F25022" d="M3 3h9v9H3z" />
        <path fill="#7FBA00" d="M12 3h9v9h-9z" />
        <path fill="#00A4EF" d="M3 12h9v9H3z" />
        <path fill="#FFB900" d="M12 12h9v9h-9z" />
      </svg>
    ),
  },
};

export function SocialLoginButton({ provider, className, disabled, ...props }: SocialLoginButtonProps) {
  const config = providerConfig[provider];

  return (
    <motion.button
      type="button"
      whileHover={disabled ? undefined : { scale: 1.01 }}
      whileTap={disabled ? undefined : tapScale}
      className={cn(
        'flex w-full items-center justify-center gap-3 rounded-[var(--radius-button)] border border-border bg-bg-primary/60 px-4 py-2.5 text-sm font-medium text-text-secondary transition-colors',
        'hover:border-border-strong hover:bg-bg-secondary/80 hover:text-text-primary',
        'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-light/50',
        'disabled:cursor-not-allowed disabled:opacity-50',
        className,
      )}
      disabled={disabled}
      aria-label={config.label}
      {...props}
    >
      {config.icon}
      <span>{config.label}</span>
    </motion.button>
  );
}
