import type { ReactNode } from 'react';
import { motion } from 'framer-motion';
import { cn } from '../../lib/cn';
import { fadeUp } from '../../design-system/motion';

export type FeatureCardProps = {
  icon: ReactNode;
  title: string;
  description: string;
  className?: string;
};

export function FeatureCard({ icon, title, description, className }: FeatureCardProps) {
  return (
    <motion.div
      variants={fadeUp}
      whileHover={{ y: -2, transition: { duration: 0.2 } }}
      className={cn(
        'group rounded-2xl border border-border bg-bg-secondary/40 p-4 backdrop-blur-sm transition-colors hover:border-border-strong hover:bg-bg-secondary/60',
        className,
      )}
    >
      <div className="mb-3 inline-flex h-10 w-10 items-center justify-center rounded-xl bg-accent/10 text-accent-light ring-1 ring-accent/20 transition-colors group-hover:bg-accent/15">
        {icon}
      </div>
      <h3 className="font-display text-sm font-semibold text-text-primary">{title}</h3>
      <p className="mt-1 text-sm leading-relaxed text-text-muted">{description}</p>
    </motion.div>
  );
}
