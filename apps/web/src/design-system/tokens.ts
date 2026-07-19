/** Design tokens — single source of truth for JS-driven styles (charts, canvas, etc.) */
export const colors = {
  bg: {
    primary: '#050816',
    secondary: '#0B1120',
    tertiary: '#111827',
  },
  accent: {
    blue: '#3B82F6',
    blueDark: '#2563EB',
    blueLight: '#60A5FA',
    purple: '#7C3AED',
    purpleLight: '#8B5CF6',
  },
  text: {
    primary: '#FFFFFF',
    secondary: '#D1D5DB',
    muted: '#9CA3AF',
    subtle: '#6B7280',
  },
  border: 'rgba(255,255,255,0.08)',
} as const;

export const radius = {
  sm: '0.75rem',
  md: '1rem',
  lg: '1.25rem',
  xl: '1.5rem',
  '2xl': '1.75rem',
  card: '1.5rem',
} as const;

export const shadows = {
  card: '0 24px 48px -12px rgba(0, 0, 0, 0.45)',
  glow: '0 0 40px -8px rgba(59, 130, 246, 0.45)',
  glowPurple: '0 0 40px -8px rgba(124, 58, 237, 0.35)',
} as const;
