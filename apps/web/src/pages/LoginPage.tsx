import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import { LoginHero } from '../components/auth/LoginHero';
import { AnimatedBackground } from '../components/layout/AnimatedBackground';
import { AuthSplitLayout } from '../components/layout/AuthSplitLayout';
import {
  Card,
  CardDescription,
  CardHeader,
  CardTitle,
  Checkbox,
  Divider,
  FormField,
  GlowButton,
  InputError,
  SocialLoginButton,
} from '../components/ui';
import { WhyHubLogo } from '../components/ui/icons';
import { slideInRight } from '../design-system/motion';
import { authApi } from '../lib/api';
import { saveTokens } from '../lib/auth-storage';
import { useFormSubmit } from '../components/AuthLayout';

const SOCIAL_LOGIN_ENABLED = false;

export function LoginPage() {
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [rememberMe, setRememberMe] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const onSubmit = useFormSubmit(async () => {
    setLoading(true);
    setError(null);

    try {
      const tokens = await authApi.login({ email, password });
      saveTokens(
        {
          accessToken: tokens.accessToken,
          refreshToken: tokens.refreshToken,
        },
        rememberMe,
      );
      navigate('/');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Login failed');
    } finally {
      setLoading(false);
    }
  });

  return (
    <>
      <AnimatedBackground />
      <AuthSplitLayout
        hero={<LoginHero />}
        panel={
          <motion.div initial="hidden" animate="visible" variants={slideInRight}>
            <Card variant="glass" padding="lg" className="rounded-[1.5rem]">
              <CardHeader className="text-center">
                <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center">
                  <WhyHubLogo className="h-12 w-12" />
                </div>
                <CardTitle>Welcome back</CardTitle>
                <CardDescription>Sign in to access your WhyHub workspace</CardDescription>
              </CardHeader>

              <form className="space-y-5" onSubmit={onSubmit} noValidate>
                <FormField
                  id="email"
                  label="Email"
                  type="email"
                  value={email}
                  onChange={setEmail}
                  autoComplete="email"
                  required
                />
                <FormField
                  id="password"
                  label="Password"
                  type="password"
                  value={password}
                  onChange={setPassword}
                  autoComplete="current-password"
                  showPasswordToggle
                  required
                />

                <div className="flex items-center justify-between gap-4">
                  <Checkbox
                    label="Remember me"
                    checked={rememberMe}
                    onChange={(event) => setRememberMe(event.target.checked)}
                  />
                  <Link
                    to="/forgot-password"
                    className="text-sm font-medium text-accent-light transition-colors hover:text-accent"
                  >
                    Forgot password?
                  </Link>
                </div>

                <InputError message={error} />

                <GlowButton loading={loading} disabled={loading}>
                  {loading ? 'Signing in…' : 'Sign in'}
                </GlowButton>

                {SOCIAL_LOGIN_ENABLED ? (
                  <div className="space-y-3">
                    <Divider label="or continue with" />
                    <SocialLoginButton provider="google" disabled />
                    <SocialLoginButton provider="github" disabled />
                  </div>
                ) : null}

                <p className="text-center text-sm text-text-muted">
                  Don&apos;t have an account?{' '}
                  <Link
                    to="/register"
                    className="font-semibold text-accent-light transition-colors hover:text-accent"
                  >
                    Create account
                  </Link>
                </p>
              </form>
            </Card>
          </motion.div>
        }
      />
    </>
  );
}
