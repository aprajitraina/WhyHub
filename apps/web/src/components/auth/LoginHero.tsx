import { motion } from 'framer-motion';
import { Badge } from '../ui/Badge';
import { FeatureCard } from '../ui/FeatureCard';
import { GradientHeading } from '../ui/GradientHeading';
import { StatisticCard } from '../ui/StatisticCard';
import { FolderLockIcon, LinkChainIcon, ShieldCheckIcon, UsersIcon, WhyHubLogo } from '../ui/icons';
import { fadeUp, staggerContainer } from '../../design-system/motion';

const features = [
  {
    icon: <UsersIcon />,
    title: 'Collaborative Spaces',
    description: 'Organize teams with role-based access, invites, and shared workspaces.',
  },
  {
    icon: <FolderLockIcon />,
    title: 'Encrypted Files',
    description: 'Store and version files with envelope encryption and MinIO-backed storage.',
  },
  {
    icon: <LinkChainIcon />,
    title: 'Audit Anchoring',
    description: 'Critical actions are hashed, signed, and verifiable on the blockchain.',
  },
  {
    icon: <ShieldCheckIcon />,
    title: 'Enterprise Security',
    description: 'JWT sessions, bcrypt passwords, and verifiable audit trails by design.',
  },
] as const;

const stats = [
  { value: 'E2E', label: 'Encrypted storage' },
  { value: 'Real-time', label: 'SignalR chat' },
  { value: 'On-chain', label: 'Audit verification' },
] as const;

const technologies = [
  '.NET',
  'PostgreSQL',
  'Redis',
  'SignalR',
  'Docker',
  'MinIO',
  'Rust',
  'React',
] as const;

export function LoginHero() {
  return (
    <motion.div variants={staggerContainer} initial="hidden" animate="visible" className="mx-auto w-full max-w-xl lg:max-w-none">
      <motion.div variants={fadeUp} className="mb-8 flex items-center gap-3">
        <WhyHubLogo className="h-10 w-10" />
        <div>
          <p className="font-display text-lg font-bold text-text-primary">WhyHub</p>
          <p className="text-xs text-text-subtle">Secure collaboration platform</p>
        </div>
      </motion.div>

      <motion.div variants={fadeUp} className="space-y-4">
        <GradientHeading as="h1">
          Own your workspace.
          <br />
          Verify every action.
        </GradientHeading>
        <p className="max-w-lg text-base leading-relaxed text-text-muted sm:text-lg">
          WhyHub combines real-time collaboration — chat, notes, tasks, and files — with cryptographic audit
          anchoring so teams can work together with confidence and accountability.
        </p>
      </motion.div>

      <motion.div variants={fadeUp} className="mt-8 grid gap-3 sm:grid-cols-3">
        {stats.map((stat) => (
          <StatisticCard key={stat.label} value={stat.value} label={stat.label} />
        ))}
      </motion.div>

      <motion.div variants={staggerContainer} className="mt-10 grid gap-3 sm:grid-cols-2">
        {features.map((feature) => (
          <FeatureCard
            key={feature.title}
            icon={feature.icon}
            title={feature.title}
            description={feature.description}
          />
        ))}
      </motion.div>

      <motion.div variants={fadeUp} className="mt-10">
        <p className="mb-3 text-xs font-medium uppercase tracking-wider text-text-subtle">Built with</p>
        <div className="flex flex-wrap gap-2">
          {technologies.map((tech) => (
            <Badge key={tech} variant="outline">
              {tech}
            </Badge>
          ))}
        </div>
      </motion.div>
    </motion.div>
  );
}
