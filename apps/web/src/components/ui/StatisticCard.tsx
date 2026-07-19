import { motion } from 'framer-motion';
import { cn } from '../../lib/cn';
import { fadeUp } from '../../design-system/motion';

export type StatisticCardProps = {
  value: string;
  label: string;
  className?: string;
};

export function StatisticCard({ value, label, className }: StatisticCardProps) {
  return (
    <motion.div
      variants={fadeUp}
      className={cn(
        'rounded-2xl border border-border bg-bg-primary/50 px-4 py-3 backdrop-blur-sm',
        className,
      )}
    >
      <p className="font-display text-xl font-bold text-text-primary">{value}</p>
      <p className="mt-0.5 text-xs text-text-subtle">{label}</p>
    </motion.div>
  );
}
