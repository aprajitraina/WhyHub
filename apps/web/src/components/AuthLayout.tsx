import type { FormEvent, ReactNode } from 'react';
import { Link } from 'react-router-dom';
import { motion } from 'framer-motion';
import { AnimatedBackground } from './layout/AnimatedBackground';
import {
  Card,
  CardDescription,
  CardHeader,
  CardTitle,
  FormField,
  FormMessage,
  GlowButton,
} from './ui';
import { WhyHubLogo } from './ui/icons';
import { scaleIn } from '../design-system/motion';

type AuthLayoutProps = {
  title: string;
  subtitle: string;
  children: ReactNode;
  footer?: ReactNode;
};

export function AuthLayout({ title, subtitle, children, footer }: AuthLayoutProps) {
  return (
    <>
      <AnimatedBackground />
      <div className="flex min-h-screen items-center justify-center px-4 py-10">
        <motion.div
          initial="hidden"
          animate="visible"
          variants={scaleIn}
          className="w-full max-w-md"
        >
          <Card variant="glass" padding="lg" className="rounded-[1.5rem]">
            <CardHeader className="text-center">
              <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center">
                <WhyHubLogo className="h-12 w-12" />
              </div>
              <p className="text-xs font-semibold uppercase tracking-[0.2em] text-accent-light">WhyHub</p>
              <CardTitle>{title}</CardTitle>
              <CardDescription>{subtitle}</CardDescription>
            </CardHeader>
            {children}
            {footer ? <div className="mt-6 text-center text-sm text-text-muted">{footer}</div> : null}
          </Card>
        </motion.div>
      </div>
    </>
  );
}

type FieldProps = {
  id: string;
  label: string;
  type?: string;
  value: string;
  onChange: (value: string) => void;
  autoComplete?: string;
  showPasswordToggle?: boolean;
};

/** @deprecated Use FormField from components/ui instead */
export function Field({
  id,
  label,
  type = 'text',
  value,
  onChange,
  autoComplete,
  showPasswordToggle,
}: FieldProps) {
  return (
    <FormField
      id={id}
      label={label}
      type={type}
      value={value}
      onChange={onChange}
      autoComplete={autoComplete}
      showPasswordToggle={showPasswordToggle}
    />
  );
}

/** @deprecated Use GlowButton from components/ui instead */
export function SubmitButton({ children, disabled }: { children: ReactNode; disabled?: boolean }) {
  return (
    <GlowButton disabled={disabled} loading={disabled}>
      {children}
    </GlowButton>
  );
}

export function AuthLink({ to, children }: { to: string; children: ReactNode }) {
  return (
    <Link to={to} className="font-semibold text-accent-light transition-colors hover:text-accent">
      {children}
    </Link>
  );
}

export { FormMessage };

export function useFormSubmit(handler: () => Promise<void>) {
  return async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    await handler();
  };
}
