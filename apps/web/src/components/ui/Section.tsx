import type { HTMLAttributes, ReactNode } from 'react';
import { cn } from '../../lib/cn';

export type SectionProps = HTMLAttributes<HTMLElement> & {
  title?: string;
  description?: string;
  action?: ReactNode;
};

export function Section({ title, description, action, className, children, ...props }: SectionProps) {
  return (
    <section className={cn('space-y-6', className)} {...props}>
      {(title || description || action) && (
        <div className="flex flex-wrap items-end justify-between gap-4">
          <div className="space-y-1">
            {title ? <h2 className="font-display text-xl font-semibold text-text-primary">{title}</h2> : null}
            {description ? <p className="text-sm text-text-muted">{description}</p> : null}
          </div>
          {action}
        </div>
      )}
      {children}
    </section>
  );
}
