import type { HTMLAttributes, ReactNode } from 'react';
import { cn } from '../../lib/cn';

type CardVariant = 'glass' | 'solid' | 'outline';

export type CardProps = HTMLAttributes<HTMLDivElement> & {
  variant?: CardVariant;
  padding?: 'none' | 'sm' | 'md' | 'lg';
};

const variantClasses: Record<CardVariant, string> = {
  glass: 'ds-glass',
  solid: 'bg-bg-tertiary border border-border shadow-[var(--shadow-card)]',
  outline: 'border border-border bg-bg-secondary/50',
};

const paddingClasses = {
  none: '',
  sm: 'p-4',
  md: 'p-6',
  lg: 'p-8',
};

export function Card({
  variant = 'glass',
  padding = 'md',
  className,
  children,
  ...props
}: CardProps) {
  return (
    <div
      className={cn(
        'rounded-[var(--radius-card)]',
        variantClasses[variant],
        paddingClasses[padding],
        className,
      )}
      {...props}
    >
      {children}
    </div>
  );
}

export function CardHeader({ children, className }: { children: ReactNode; className?: string }) {
  return <div className={cn('mb-6 space-y-2', className)}>{children}</div>;
}

export function CardTitle({ children, className }: { children: ReactNode; className?: string }) {
  return (
    <h2 className={cn('font-display text-2xl font-bold tracking-tight text-text-primary', className)}>
      {children}
    </h2>
  );
}

export function CardDescription({ children, className }: { children: ReactNode; className?: string }) {
  return <p className={cn('text-sm text-text-muted', className)}>{children}</p>;
}
