import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { getApiErrorMessage } from '../services/auth'
import { useAuth } from '../context/useAuth'
import { AuthPageShell } from './auth/AuthPageShell'

export function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [passwordConfirmation, setPasswordConfirmation] = useState('')
  const [budget, setBudget] = useState('15')
  const [errorMessage, setErrorMessage] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setErrorMessage('')

    const normalizedBudget = Number(budget)

    if (name.trim().length < 2) {
      setErrorMessage('Ingresa un nombre de al menos 2 caracteres.')
      return
    }

    if (password.length < 8) {
      setErrorMessage('La contraseña debe tener al menos 8 caracteres.')
      return
    }

    if (password !== passwordConfirmation) {
      setErrorMessage('Las contraseñas no coinciden.')
      return
    }

    if (!Number.isFinite(normalizedBudget) || normalizedBudget < 0.01) {
      setErrorMessage('El presupuesto diario debe ser mayor a 0.')
      return
    }

    setIsSubmitting(true)

    try {
      await register({
        email: email.trim(),
        name: name.trim(),
        password,
        dailyBudget: normalizedBudget,
      })
      navigate('/login', {
        replace: true,
        state: { message: 'Tu cuenta fue creada. Ahora puedes iniciar sesión.' },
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
      eyebrow="Diseña tu"
      title="rutina saludable"
    >
      <div className="mx-auto w-full max-w-[470px]">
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

        <form className="mt-8 grid gap-5 sm:grid-cols-2" onSubmit={handleSubmit}>
          <label className="block sm:col-span-2">
            <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
              Nombre
            </span>
            <input
              autoComplete="name"
              className="auth-input"
              minLength={2}
              onChange={(event) => setName(event.target.value)}
              placeholder="Tu nombre"
              required
              type="text"
              value={name}
            />
          </label>

          <label className="block sm:col-span-2">
            <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
              Correo electrónico
            </span>
            <input
              autoComplete="email"
              className="auth-input"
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
              className="auth-input"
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
              className="auth-input"
              onChange={(event) => setPasswordConfirmation(event.target.value)}
              placeholder="Repite tu contraseña"
              required
              type="password"
              value={passwordConfirmation}
            />
          </label>

          <label className="block sm:col-span-2">
            <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
              Presupuesto diario
            </span>
            <div className="relative">
              <span className="pointer-events-none absolute inset-y-0 left-4 flex items-center text-sm font-semibold text-nutriplan-muted">
                S/
              </span>
              <input
                className="auth-input pl-11"
                min="0.01"
                onChange={(event) => setBudget(event.target.value)}
                required
                step="0.01"
                type="number"
                value={budget}
              />
            </div>
            <span className="mt-1 block text-xs text-nutriplan-muted">
              Lo podrás actualizar después desde tu perfil.
            </span>
          </label>

          <button
            className="auth-primary-button sm:col-span-2"
            disabled={isSubmitting}
            type="submit"
          >
            {isSubmitting ? 'Creando cuenta…' : 'Crear cuenta'}
          </button>
        </form>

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
