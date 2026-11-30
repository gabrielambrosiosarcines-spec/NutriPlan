import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import {
  consumeGoogleAuthCallback,
  getApiErrorMessage,
  startGoogleLogin,
} from '../services/auth'
import { useAuth } from '../context/useAuth'
import { AuthPageShell } from './auth/AuthPageShell'

export function RegisterPage() {
  const { loginWithResponse, register } = useAuth()
  const navigate = useNavigate()
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [passwordConfirmation, setPasswordConfirmation] = useState('')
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
      startGoogleLogin('/registro')
    } catch (error) {
      setIsSubmitting(false)
      setErrorMessage(
        error instanceof Error
          ? error.message
          : 'No pudimos continuar con Google.',
      )
    }
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setErrorMessage('')

    if (name.trim().length < 2) {
      setErrorMessage('Ingresa un nombre de al menos 2 caracteres.')
      return
    }

    if (password.length < 8) {
      setErrorMessage('La contraseña debe tener al menos 8 caracteres.')
      return
    }

    if (!/[A-Z]/.test(password) || !/[a-z]/.test(password) || !/\d/.test(password)) {
      setErrorMessage(
        'La contraseña debe incluir una mayúscula, una minúscula y un número.',
      )
      return
    }

    if (password !== passwordConfirmation) {
      setErrorMessage('Las contraseñas no coinciden.')
      return
    }

    setIsSubmitting(true)

    try {
      await register({
        email: email.trim(),
        name: name.trim(),
        password,
      })
      navigate('/configuracion-inicial', {
        replace: true,
      })
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos crear tu cuenta. Revisa los datos e inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <AuthPageShell
      description="Empieza a organizar tus comidas con un plan pensado para ti."
    >
      <div className="mx-auto w-full max-w-[560px]">
        <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
          Primer paso
        </p>
        <h1 className="mt-3 text-3xl font-bold tracking-tight text-nutriplan-heading sm:text-4xl">
          Crea tu cuenta
        </h1>
        <p className="mt-3 text-base leading-7 text-nutriplan-muted">
          Cuéntanos un poco sobre ti para comenzar.
        </p>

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
              Nombre
            </span>
            <input
              autoComplete="name"
              className="auth-input min-h-[52px]"
              minLength={2}
              onChange={(event) => setName(event.target.value)}
              placeholder="Tu nombre"
              required
              type="text"
              value={name}
            />
          </label>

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
              autoComplete="new-password"
              className="auth-input min-h-[52px]"
              minLength={8}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="Mínimo 8 caracteres"
              required
              type="password"
              value={password}
            />
          </label>

          <label className="block">
            <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
              Confirmar contraseña
            </span>
            <input
              autoComplete="new-password"
              className="auth-input min-h-[52px]"
              onChange={(event) => setPasswordConfirmation(event.target.value)}
              placeholder="Repite tu contraseña"
              required
              type="password"
              value={passwordConfirmation}
            />
          </label>

          <button
            className="auth-primary-button min-h-[52px]"
            disabled={isSubmitting}
            type="submit"
          >
            {isSubmitting ? 'Creando cuenta…' : 'Crear cuenta'}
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
          ¿Ya tienes una cuenta?{' '}
          <Link className="font-bold text-nutriplan-secondary hover:underline" to="/login">
            Inicia sesión
          </Link>
        </p>
      </div>
    </AuthPageShell>
  )
}
