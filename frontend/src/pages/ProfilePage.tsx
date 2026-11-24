import { useEffect, useMemo, useState } from 'react'
import type { FormEvent, ReactNode } from 'react'
import { Link } from 'react-router-dom'
import editIcon from '../assets/figma/profile-edit.svg'
import profileUserIcon from '../assets/figma/profile-user.svg'
import { useAuth } from '../context/useAuth'
import { getApiErrorMessage } from '../services/auth'
import { getProfile, updateProfile } from '../services/profile'
import type { ApiProfile } from '../types'

export function ProfilePage() {
  const { session } = useAuth()
  const [profile, setProfile] = useState<ApiProfile | null>(null)
  const [isEditing, setIsEditing] = useState(false)
  const [name, setName] = useState('')
  const [budget, setBudget] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [errorMessage, setErrorMessage] = useState('')
  const [successMessage, setSuccessMessage] = useState('')

  useEffect(() => {
    let isMounted = true

    async function loadProfile() {
      setIsLoading(true)
      setErrorMessage('')

      try {
        const currentProfile = await getProfile()

        if (!isMounted) {
          return
        }

        setProfile(currentProfile)
        setName(currentProfile.nombre)
        setBudget(String(currentProfile.presupuestoDiario))
      } catch (error) {
        if (isMounted) {
          setErrorMessage(
            getApiErrorMessage(
              error,
              'No pudimos cargar tu perfil. Inténtalo nuevamente.',
            ),
          )
        }
      } finally {
        if (isMounted) {
          setIsLoading(false)
        }
      }
    }

    void loadProfile()

    return () => {
      isMounted = false
    }
  }, [])

  const initials = useMemo(() => {
    const parts = (profile?.nombre || session?.user.email || 'N').trim().split(/\s+/)
    return parts
      .slice(0, 2)
      .map((part) => part[0]?.toUpperCase())
      .join('')
  }, [profile?.nombre, session?.user.email])

  function cancelEditing() {
    if (profile) {
      setName(profile.nombre)
      setBudget(String(profile.presupuestoDiario))
    }
    setErrorMessage('')
    setSuccessMessage('')
    setIsEditing(false)
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const parsedBudget = Number(budget)

    if (name.trim().length < 2) {
      setErrorMessage('El nombre debe tener al menos 2 caracteres.')
      return
    }

    if (!Number.isFinite(parsedBudget) || parsedBudget < 0.01) {
      setErrorMessage('El presupuesto diario debe ser mayor a 0.')
      return
    }

    setIsSaving(true)
    setErrorMessage('')
    setSuccessMessage('')

    try {
      const updatedProfile = await updateProfile({
        nombre: name.trim(),
        presupuestoDiario: parsedBudget,
      })
      setProfile(updatedProfile)
      setName(updatedProfile.nombre)
      setBudget(String(updatedProfile.presupuestoDiario))
      setIsEditing(false)
      setSuccessMessage('Tu perfil se actualizó correctamente.')
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos actualizar tu perfil. Inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsSaving(false)
    }
  }

  if (isLoading) {
    return <ProfileState message="Cargando tu perfil…" />
  }

  if (!profile) {
    return (
      <ProfileState
        action={
          <button
            className="auth-primary-button max-w-sm"
            onClick={() => window.location.reload()}
            type="button"
          >
            Intentar nuevamente
          </button>
        }
        message={errorMessage || 'No encontramos la información de tu perfil.'}
      />
    )
  }

  return (
    <section className="min-h-screen bg-nutriplan-surface px-5 pb-12 pt-8 sm:px-8 lg:px-12 lg:pt-10">
      <div className="mx-auto max-w-5xl">
        <div className="flex items-center gap-3">
          <img alt="" className="size-7" src={profileUserIcon} />
          <h1 className="text-3xl font-bold leading-tight text-nutriplan-heading lg:text-4xl">
            Mi perfil
          </h1>
        </div>
        <p className="mt-3 max-w-2xl text-base leading-7 text-nutriplan-muted">
          Administra los datos que NutriPlan utiliza para personalizar tu experiencia.
        </p>

        {errorMessage && (
          <div
            aria-live="polite"
            className="mt-6 max-w-3xl rounded-xl border border-[#e7b6b6] bg-[#fff4f4] px-4 py-3 text-sm text-[#a32929]"
          >
            {errorMessage}
          </div>
        )}
        {successMessage && (
          <div
            aria-live="polite"
            className="mt-6 max-w-3xl rounded-xl border border-[#b7d99b] bg-[#f1fae8] px-4 py-3 text-sm text-[#25632b]"
          >
            {successMessage}
          </div>
        )}

        <div className="mt-8 grid gap-6 lg:grid-cols-[minmax(260px,0.7fr)_minmax(360px,1.3fr)]">
          <section className="rounded-2xl bg-nutriplan-primary p-6 text-white shadow-[0_8px_24px_rgba(0,80,55,0.12)]">
            <div className="grid size-20 place-items-center rounded-full bg-nutriplan-selected text-2xl font-bold text-nutriplan-primary">
              {initials}
            </div>
            <h2 className="mt-6 text-2xl font-bold">{profile.nombre}</h2>
            <p className="mt-2 break-words text-sm leading-6 text-white/75">
              {session?.user.email}
            </p>
            <Link
              className="mt-8 inline-flex min-h-11 items-center rounded-xl bg-white/10 px-4 text-sm font-semibold text-white hover:bg-white/20"
              to="/preferencias"
            >
              Revisar mis preferencias
            </Link>
          </section>

          <section className="rounded-2xl border border-nutriplan-border bg-white p-6 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
            <div className="flex flex-wrap items-start justify-between gap-4">
              <div>
                <h2 className="text-xl font-bold text-nutriplan-heading">
                  Datos personales
                </h2>
                <p className="mt-2 text-sm text-nutriplan-muted">
                  Solo puedes modificar los datos que admite tu perfil.
                </p>
              </div>
              {!isEditing && (
                <button
                  className="inline-flex min-h-11 items-center gap-2 rounded-xl bg-nutriplan-selected px-4 text-sm font-bold text-nutriplan-primary"
                  onClick={() => setIsEditing(true)}
                  type="button"
                >
                  <img alt="" className="size-5" src={editIcon} />
                  Editar
                </button>
              )}
            </div>

            {isEditing ? (
              <form className="mt-7 space-y-5" onSubmit={handleSubmit}>
                <label className="block">
                  <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
                    Nombre
                  </span>
                  <input
                    className="auth-input"
                    minLength={2}
                    onChange={(event) => setName(event.target.value)}
                    required
                    value={name}
                  />
                </label>
                <label className="block">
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
                </label>
                <div className="flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
                  <button
                    className="min-h-12 rounded-xl border border-nutriplan-border px-5 font-semibold text-nutriplan-heading"
                    onClick={cancelEditing}
                    type="button"
                  >
                    Cancelar
                  </button>
                  <button className="auth-primary-button sm:w-auto sm:px-6" disabled={isSaving} type="submit">
                    {isSaving ? 'Guardando…' : 'Guardar cambios'}
                  </button>
                </div>
              </form>
            ) : (
              <dl className="mt-7 divide-y divide-[#e6ece5] rounded-xl border border-nutriplan-border">
                <ProfileDataRow label="Nombre" value={profile.nombre} />
                <ProfileDataRow label="Correo electrónico" value={session?.user.email ?? '—'} />
                <ProfileDataRow
                  label="Presupuesto diario"
                  value={`S/ ${profile.presupuestoDiario.toFixed(2)}`}
                />
              </dl>
            )}
          </section>
        </div>
      </div>
    </section>
  )
}

type ProfileDataRowProps = {
  label: string
  value: string
}

function ProfileDataRow({ label, value }: ProfileDataRowProps) {
  return (
    <div className="flex min-h-14 flex-col justify-center gap-1 px-4 py-3 sm:flex-row sm:items-center sm:justify-between">
      <dt className="text-sm font-semibold text-nutriplan-heading">{label}</dt>
      <dd className="break-all text-sm text-nutriplan-muted sm:text-right">{value}</dd>
    </div>
  )
}

type ProfileStateProps = {
  action?: ReactNode
  message: string
}

function ProfileState({ action, message }: ProfileStateProps) {
  return (
    <section className="grid min-h-screen place-items-center bg-nutriplan-surface px-6 py-12 text-center">
      <div className="max-w-md">
        <div className="mx-auto grid size-14 place-items-center rounded-full bg-nutriplan-selected-soft text-2xl text-nutriplan-primary">
          {action ? '!' : '…'}
        </div>
        <p className="mt-5 text-base leading-7 text-nutriplan-muted">{message}</p>
        {action && <div className="mt-6">{action}</div>}
      </div>
    </section>
  )
}
