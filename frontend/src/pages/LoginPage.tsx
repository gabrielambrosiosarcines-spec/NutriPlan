import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import {
  consumeGoogleAuthCallback,
  getApiErrorMessage,
  startGoogleLogin,
} from '../services/auth'
import { useAuth } from '../context/useAuth'
import { AuthPageShell } from './auth/AuthPageShell'

type LoginNotice = {
  message?: string
}

export function LoginPage() {
  const { login, loginWithResponse } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const notice = (location.state as LoginNotice | null)?.message
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [errorMessage, setErrorMessage] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  useEffect(() => {
    const callback = consumeGoogleAuthCallback()

    if (!callback) {
      return
    }

    if ('error' in callback) {
      setErrorMessage(callback.error)
      return
    }

    loginWithResponse(callback.response)
    navigate('/dashboard', { replace: true })
  }, [loginWithResponse, navigate])

  function handleGoogleLogin() {
    setErrorMessage('')
    setIsSubmitting(true)

    try {
      startGoogleLogin('/login')
    } catch (error) {
      setIsSubmitting(false)
      setErrorMessage(
        error instanceof Error
          ? error.message
          : 'No pudimos iniciar sesión con Google.',
      )
    }
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setErrorMessage('')

    if (!email.trim() || !password) {
      setErrorMessage('Ingresa tu correo y contraseña para continuar.')
      return
    }

    setIsSubmitting(true)

    try {
      await login({ email: email.trim(), password })
      navigate('/dashboard', { replace: true })
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos iniciar sesión. Revisa tus datos e inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <AuthPageShell
      description="Menús personalizados, recetas variadas y compras más simples."
    >
      <div className="mx-auto w-full max-w-[560px]">
        <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
          Bienvenido de nuevo
        </p>
        <h1 className="mt-3 text-3xl font-bold tracking-tight text-nutriplan-heading sm:text-4xl">
          Inicia sesión
        </h1>
        <p className="mt-3 text-base leading-7 text-nutriplan-muted">
          Accede a tu planificación y continúa cuidando tu alimentación.
        </p>

        {notice && (
          <div className="mt-6 rounded-xl border border-[#b7d99b] bg-[#f1fae8] px-4 py-3 text-sm text-[#25632b]">
            {notice}
          </div>
        )}

        {errorMessage && (
          <div
            aria-live="polite"
            className="mt-6 rounded-xl border border-[#e7b6b6] bg-[#fff4f4] px-4 py-3 text-sm text-[#a32929]"
          >
            {errorMessage}
          </div>
        )}

        <form className="mt-9 space-y-6" onSubmit={handleSubmit}>
          <label className="block">
            <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
              Correo electrónico
            </span>
            <input
              autoComplete="email"
              className="auth-input min-h-[52px]"
              onChange={(event) => setEmail(event.target.value)}
              placeholder="tu correo@ejemplo.com"
              required
              type="email"
              value={email}
            />
          </label>

          <label className="block">
            <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
              Contraseña
            </span>
            <input
              autoComplete="current-password"
              className="auth-input min-h-[52px]"
              minLength={8}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="Mínimo 8 caracteres"
              required
              type="password"
              value={password}
            />
          </label>

          <button className="auth-primary-button min-h-[52px]" disabled={isSubmitting} type="submit">
            {isSubmitting ? 'Iniciando sesión…' : 'Iniciar sesión'}
          </button>
        </form>

        <div className="my-6 flex items-center gap-3 text-xs font-semibold uppercase tracking-[0.12em] text-nutriplan-muted">
          <span className="h-px flex-1 bg-nutriplan-border" />
          <span>o</span>
          <span className="h-px flex-1 bg-nutriplan-border" />
        </div>

        <button
          className="flex min-h-[52px] w-full items-center justify-center gap-3 rounded-xl border border-nutriplan-border bg-white px-4 text-sm font-bold text-nutriplan-heading transition-colors hover:border-nutriplan-secondary disabled:cursor-wait disabled:opacity-60"
          disabled={isSubmitting}
          onClick={handleGoogleLogin}
          type="button"
        >
          <span className="grid size-6 place-items-center rounded-full border border-[#d7e6d4] text-sm font-bold text-[#4285f4]">
            G
          </span>
          Continuar con Google
        </button>

        <p className="mt-8 text-center text-sm text-nutriplan-muted">
          ¿Aún no tienes una cuenta?{' '}
          <Link className="font-bold text-nutriplan-secondary hover:underline" to="/registro">
            Regístrate
          </Link>
        </p>
      </div>
    </AuthPageShell>
  )
}
