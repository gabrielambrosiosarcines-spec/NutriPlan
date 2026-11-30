import { useEffect, useRef, useState } from 'react'
import type { FormEvent, ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { ProfileAvatar } from '../components/profile/ProfileAvatar'
import editIcon from '../assets/figma/profile-edit.svg'
import profileUserIcon from '../assets/figma/profile-user.svg'
import { useAuth } from '../context/useAuth'
import { changePassword, getApiErrorMessage } from '../services/auth'
import {
  deleteProfilePhoto,
  getProfile,
  notifyProfileUpdated,
  updateProfile,
  uploadProfilePhoto,
} from '../services/profile'
import type { ApiProfile } from '../types'

const MAX_PROFILE_PHOTO_BYTES = 5 * 1024 * 1024
const ACCEPTED_PROFILE_PHOTO_TYPES = ['image/jpeg', 'image/png', 'image/webp']
const MIN_DAILY_BUDGET = 0.01
const MAX_DAILY_BUDGET = 99999999.99
const MIN_PASSWORD_LENGTH = 8

export function ProfilePage() {
  const { session } = useAuth()
  const [profile, setProfile] = useState<ApiProfile | null>(null)
  const [isEditing, setIsEditing] = useState(false)
  const [isBudgetEditing, setIsBudgetEditing] = useState(false)
  const [name, setName] = useState('')
  const [budget, setBudget] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [errorMessage, setErrorMessage] = useState('')
  const [successMessage, setSuccessMessage] = useState('')
  const [photoPreviewUrl, setPhotoPreviewUrl] = useState<string | null>(null)
  const [selectedPhoto, setSelectedPhoto] = useState<File | null>(null)
  const [photoErrorMessage, setPhotoErrorMessage] = useState('')
  const [photoSuccessMessage, setPhotoSuccessMessage] = useState('')
  const [isPhotoSaving, setIsPhotoSaving] = useState(false)
  const [currentPassword, setCurrentPassword] = useState('')
  const [newPassword, setNewPassword] = useState('')
  const [passwordConfirmation, setPasswordConfirmation] = useState('')
  const [isChangingPassword, setIsChangingPassword] = useState(false)
  const [passwordErrorMessage, setPasswordErrorMessage] = useState('')
  const [passwordSuccessMessage, setPasswordSuccessMessage] = useState('')
  const photoInputRef = useRef<HTMLInputElement>(null)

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
        setBudget(currentProfile.presupuestoDiario?.toString() ?? '')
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

  useEffect(() => {
    return () => {
      if (photoPreviewUrl) {
        URL.revokeObjectURL(photoPreviewUrl)
      }
    }
  }, [photoPreviewUrl])

  function cancelEditing() {
    if (profile) {
      setName(profile.nombre)
    }
    setErrorMessage('')
    setSuccessMessage('')
    setIsEditing(false)
  }

  function cancelBudgetEditing() {
    setBudget(profile?.presupuestoDiario?.toString() ?? '')
    setErrorMessage('')
    setSuccessMessage('')
    setIsBudgetEditing(false)
  }

  function handlePhotoSelected(file: File | undefined) {
    setPhotoErrorMessage('')
    setPhotoSuccessMessage('')

    if (!file) {
      return
    }

    if (!ACCEPTED_PROFILE_PHOTO_TYPES.includes(file.type)) {
      setSelectedPhoto(null)
      setPhotoPreviewUrl(null)
      setPhotoErrorMessage('Formato no permitido. Usa JPG, PNG o WebP.')
      return
    }

    if (file.size > MAX_PROFILE_PHOTO_BYTES) {
      setSelectedPhoto(null)
      setPhotoPreviewUrl(null)
      setPhotoErrorMessage('La imagen no puede superar los 5 MB.')
      return
    }

    setSelectedPhoto(file)
    setPhotoPreviewUrl(URL.createObjectURL(file))
  }

  async function handleSavePhoto() {
    if (!selectedPhoto) {
      return
    }

    setIsPhotoSaving(true)
    setPhotoErrorMessage('')
    setPhotoSuccessMessage('')

    try {
      const updatedProfile = await uploadProfilePhoto(selectedPhoto)
      setProfile(updatedProfile)
      setSelectedPhoto(null)
      setPhotoPreviewUrl(null)
      notifyProfileUpdated(updatedProfile)
      setPhotoSuccessMessage('Tu foto de perfil se guardó correctamente.')
    } catch (error) {
      setPhotoErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos guardar tu foto. Inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsPhotoSaving(false)
    }
  }

  function cancelPhotoSelection() {
    setSelectedPhoto(null)
    setPhotoPreviewUrl(null)
    setPhotoErrorMessage('')
    setPhotoSuccessMessage('')
    if (photoInputRef.current) {
      photoInputRef.current.value = ''
    }
  }

  async function handleDeletePhoto() {
    setIsPhotoSaving(true)
    setPhotoErrorMessage('')
    setPhotoSuccessMessage('')

    try {
      const updatedProfile = await deleteProfilePhoto()
      setProfile(updatedProfile)
      cancelPhotoSelection()
      notifyProfileUpdated(updatedProfile)
      setPhotoSuccessMessage('Tu foto de perfil se eliminó correctamente.')
    } catch (error) {
      setPhotoErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos eliminar tu foto. Inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsPhotoSaving(false)
    }
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    if (name.trim().length < 2) {
      setErrorMessage('El nombre debe tener al menos 2 caracteres.')
      return
    }

    if (profile?.presupuestoDiario === null || profile?.presupuestoDiario === undefined) {
      setErrorMessage('Configura primero un presupuesto diario.')
      return
    }

    setIsSaving(true)
    setErrorMessage('')
    setSuccessMessage('')

    try {
      const updatedProfile = await updateProfile({
        nombre: name.trim(),
        presupuestoDiario: profile.presupuestoDiario,
      })
      setProfile(updatedProfile)
      setName(updatedProfile.nombre)
      setBudget(updatedProfile.presupuestoDiario?.toString() ?? '')
      setIsEditing(false)
      notifyProfileUpdated(updatedProfile)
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

  async function handleBudgetSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const parsedBudget = Number(budget)

    if (!Number.isFinite(parsedBudget) || parsedBudget < MIN_DAILY_BUDGET) {
      setErrorMessage('El presupuesto diario debe ser mayor a 0.')
      return
    }

    if (parsedBudget > MAX_DAILY_BUDGET) {
      setErrorMessage('El presupuesto diario no puede superar 99999999.99.')
      return
    }

    setIsSaving(true)
    setErrorMessage('')
    setSuccessMessage('')

    try {
      const updatedProfile = await updateProfile({
        nombre: profile?.nombre ?? name.trim(),
        presupuestoDiario: parsedBudget,
      })
      setProfile(updatedProfile)
      setName(updatedProfile.nombre)
      setBudget(updatedProfile.presupuestoDiario?.toString() ?? '')
      setIsBudgetEditing(false)
      notifyProfileUpdated(updatedProfile)
      setSuccessMessage('Tu presupuesto diario se actualizó correctamente.')
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos actualizar tu presupuesto. Inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsSaving(false)
    }
  }

  async function handlePasswordSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setPasswordErrorMessage('')
    setPasswordSuccessMessage('')

    if (!currentPassword) {
      setPasswordErrorMessage('Ingresa tu contraseña actual.')
      return
    }

    if (newPassword.length < MIN_PASSWORD_LENGTH) {
      setPasswordErrorMessage('La nueva contraseña debe tener al menos 8 caracteres.')
      return
    }

    if (
      !/[A-Z]/.test(newPassword) ||
      !/[a-z]/.test(newPassword) ||
      !/\d/.test(newPassword)
    ) {
      setPasswordErrorMessage(
        'La nueva contraseña debe incluir una mayúscula, una minúscula y un número.',
      )
      return
    }

    if (newPassword !== passwordConfirmation) {
      setPasswordErrorMessage('Las contraseñas nuevas no coinciden.')
      return
    }

    setIsChangingPassword(true)

    try {
      await changePassword({
        contrasenaActual: currentPassword,
        nuevaContrasena: newPassword,
        confirmacionNuevaContrasena: passwordConfirmation,
      })
      setCurrentPassword('')
      setNewPassword('')
      setPasswordConfirmation('')
      setPasswordSuccessMessage('Tu contraseña se actualizó correctamente.')
    } catch (error) {
      setPasswordErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos cambiar tu contraseña. Revisa los datos e inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsChangingPassword(false)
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
    <section className="min-h-screen bg-nutriplan-surface px-4 pb-10 pt-6 sm:px-8 sm:pt-8 lg:px-10 lg:pb-12 lg:pt-10">
      <div className="mx-auto max-w-6xl">
        <div className="flex items-center gap-3">
          <img alt="" className="size-7" src={profileUserIcon} />
          <div>
            <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
              Cuenta
            </p>
            <h1 className="mt-1 text-3xl font-bold leading-tight text-nutriplan-heading lg:text-4xl">
              Mi perfil
            </h1>
          </div>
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

        <div className="mt-7 grid gap-5 lg:grid-cols-2">
          <section className="rounded-2xl border border-nutriplan-border bg-white p-5 shadow-[0_6px_20px_rgba(0,80,55,0.05)] sm:p-6 lg:col-span-2">
            <div className="flex flex-wrap items-start justify-between gap-4">
              <div>
                <h2 className="text-xl font-bold text-nutriplan-heading">Datos personales</h2>
                <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
                  Gestiona tu nombre, correo y foto de perfil.
                </p>
              </div>
              {!isEditing && (
                <button
                  className="inline-flex min-h-11 items-center gap-2 rounded-xl bg-nutriplan-selected px-4 text-sm font-bold text-nutriplan-primary"
                  onClick={() => setIsEditing(true)}
                  type="button"
                >
                  <img alt="" className="size-5" src={editIcon} />
                  Editar nombre
                </button>
              )}
            </div>

            <div className="mt-6 grid gap-6 lg:grid-cols-[220px_minmax(0,1fr)]">
              <div className="flex flex-col items-center rounded-xl bg-nutriplan-primary p-5 text-center text-white">
                <ProfileAvatar
                  className="border-2 border-white/30 text-2xl"
                  previewUrl={photoPreviewUrl}
                  profile={profile}
                  sizeClassName="size-24"
                />
                <p className="mt-3 text-sm font-semibold">{profile.nombre}</p>
                <div className="mt-4 flex flex-wrap justify-center gap-2">
                  <label className="inline-flex min-h-10 cursor-pointer items-center rounded-xl bg-white/10 px-3 text-sm font-semibold text-white hover:bg-white/20">
                    <span>{selectedPhoto ? 'Cambiar selección' : 'Seleccionar foto'}</span>
                    <input
                      accept="image/jpeg,image/png,image/webp"
                      className="sr-only"
                      onChange={(event) => {
                        handlePhotoSelected(event.target.files?.[0])
                        event.currentTarget.value = ''
                      }}
                      ref={photoInputRef}
                      type="file"
                    />
                  </label>
                  {selectedPhoto && (
                    <>
                      <button
                        className="min-h-10 rounded-xl bg-nutriplan-selected px-3 text-sm font-bold text-nutriplan-primary disabled:cursor-wait disabled:opacity-60"
                        disabled={isPhotoSaving}
                        onClick={() => void handleSavePhoto()}
                        type="button"
                      >
                        {isPhotoSaving ? 'Guardando…' : 'Guardar foto'}
                      </button>
                      <button
                        className="min-h-10 rounded-xl bg-white/10 px-3 text-sm font-semibold text-white hover:bg-white/20 disabled:cursor-wait disabled:opacity-60"
                        disabled={isPhotoSaving}
                        onClick={cancelPhotoSelection}
                        type="button"
                      >
                        Cancelar
                      </button>
                    </>
                  )}
                  {!selectedPhoto && profile.tieneFotoPerfil && (
                    <button
                      className="min-h-10 rounded-xl bg-white/10 px-3 text-sm font-semibold text-white hover:bg-white/20 disabled:cursor-wait disabled:opacity-60"
                      disabled={isPhotoSaving}
                      onClick={() => void handleDeletePhoto()}
                      type="button"
                    >
                      {isPhotoSaving ? 'Eliminando…' : 'Eliminar foto'}
                    </button>
                  )}
                </div>
                <p className="mt-3 text-xs leading-5 text-white/65">
                  JPG, PNG o WebP · máximo 5 MB
                </p>
                {photoErrorMessage && (
                  <p className="mt-3 text-sm leading-5 text-[#ffd1d1]">{photoErrorMessage}</p>
                )}
                {photoSuccessMessage && (
                  <p className="mt-3 text-sm leading-5 text-[#d7f5b8]">{photoSuccessMessage}</p>
                )}
              </div>

              <div>
                {isEditing ? (
                  <form className="space-y-5" onSubmit={handleSubmit}>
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
                    <div>
                      <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
                        Correo electrónico
                      </span>
                      <p className="flex min-h-12 items-center rounded-xl border border-nutriplan-border bg-[#f8fbf7] px-4 text-sm text-nutriplan-muted">
                        {session?.user.email ?? '—'}
                      </p>
                    </div>
                    <div className="flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
                      <button
                        className="min-h-12 rounded-xl border border-nutriplan-border px-5 font-semibold text-nutriplan-heading"
                        onClick={cancelEditing}
                        type="button"
                      >
                        Cancelar
                      </button>
                      <button className="auth-primary-button sm:w-auto sm:px-6" disabled={isSaving} type="submit">
                        {isSaving ? 'Guardando…' : 'Guardar nombre'}
                      </button>
                    </div>
                  </form>
                ) : (
                  <dl className="divide-y divide-[#e6ece5] rounded-xl border border-nutriplan-border">
                    <ProfileDataRow label="Nombre" value={profile.nombre} />
                    <ProfileDataRow label="Correo electrónico" value={session?.user.email ?? '—'} />
                  </dl>
                )}
              </div>
            </div>
          </section>

          <section className="rounded-2xl border border-nutriplan-border bg-white p-5 shadow-[0_6px_20px_rgba(0,80,55,0.05)] sm:p-6">
            <h2 className="text-xl font-bold text-nutriplan-heading">Seguridad</h2>
            <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
              Actualiza tu contraseña usando tus credenciales actuales.
            </p>
            {passwordErrorMessage && (
              <p className="mt-4 rounded-xl border border-[#e7b6b6] bg-[#fff4f4] px-4 py-3 text-sm leading-5 text-[#a32929]">
                {passwordErrorMessage}
              </p>
            )}
            {passwordSuccessMessage && (
              <p className="mt-4 rounded-xl border border-[#b7d99b] bg-[#f1fae8] px-4 py-3 text-sm leading-5 text-[#25632b]">
                {passwordSuccessMessage}
              </p>
            )}
            <form className="mt-5 space-y-4" onSubmit={handlePasswordSubmit}>
              <label className="block">
                <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
                  Contraseña actual
                </span>
                <input
                  autoComplete="current-password"
                  className="auth-input"
                  onChange={(event) => setCurrentPassword(event.target.value)}
                  required
                  type="password"
                  value={currentPassword}
                />
              </label>
              <label className="block">
                <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
                  Nueva contraseña
                </span>
                <input
                  autoComplete="new-password"
                  className="auth-input"
                  minLength={MIN_PASSWORD_LENGTH}
                  onChange={(event) => setNewPassword(event.target.value)}
                  required
                  type="password"
                  value={newPassword}
                />
              </label>
              <label className="block">
                <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
                  Confirmar nueva contraseña
                </span>
                <input
                  autoComplete="new-password"
                  className="auth-input"
                  minLength={MIN_PASSWORD_LENGTH}
                  onChange={(event) => setPasswordConfirmation(event.target.value)}
                  required
                  type="password"
                  value={passwordConfirmation}
                />
              </label>
              <p className="text-xs leading-5 text-nutriplan-muted">
                Usa al menos 8 caracteres, una mayúscula, una minúscula y un número.
              </p>
              <button className="auth-primary-button" disabled={isChangingPassword} type="submit">
                {isChangingPassword ? 'Actualizando…' : 'Cambiar contraseña'}
              </button>
            </form>
          </section>

          <section className="rounded-2xl border border-nutriplan-border bg-white p-5 shadow-[0_6px_20px_rgba(0,80,55,0.05)] sm:p-6">
            <div className="flex flex-wrap items-start justify-between gap-4">
              <div>
                <h2 className="text-xl font-bold text-nutriplan-heading">Presupuesto</h2>
                <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
                  Define el límite diario para tus recomendaciones.
                </p>
              </div>
              {!isBudgetEditing && (
                <button
                  className="inline-flex min-h-11 items-center gap-2 rounded-xl bg-nutriplan-selected px-4 text-sm font-bold text-nutriplan-primary"
                  onClick={() => setIsBudgetEditing(true)}
                  type="button"
                >
                  <img alt="" className="size-5" src={editIcon} />
                  Editar
                </button>
              )}
            </div>
            {isBudgetEditing ? (
              <form className="mt-5 space-y-4" onSubmit={handleBudgetSubmit}>
                <label className="block max-w-md">
                  <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
                    Presupuesto diario
                  </span>
                  <div className="flex overflow-hidden rounded-xl border border-nutriplan-border bg-white focus-within:border-nutriplan-secondary focus-within:ring-2 focus-within:ring-[#388d00]/15">
                    <span className="flex min-h-12 shrink-0 items-center border-r border-nutriplan-border bg-[#f3f8f1] px-4 text-sm font-bold text-nutriplan-primary">
                      S/
                    </span>
                    <input
                      aria-label="Presupuesto diario"
                      className="auth-input min-w-0 flex-1 rounded-none border-0 px-4 focus:border-transparent focus:shadow-none"
                      max={MAX_DAILY_BUDGET}
                      min={MIN_DAILY_BUDGET}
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
                    onClick={cancelBudgetEditing}
                    type="button"
                  >
                    Cancelar
                  </button>
                  <button className="auth-primary-button sm:w-auto sm:px-6" disabled={isSaving} type="submit">
                    {isSaving ? 'Guardando…' : 'Guardar presupuesto'}
                  </button>
                </div>
              </form>
            ) : (
              <dl className="mt-5 rounded-xl border border-nutriplan-border">
                <ProfileDataRow
                  label="Presupuesto diario"
                  value={
                    profile.presupuestoDiario === null
                      ? 'Pendiente'
                      : `S/ ${profile.presupuestoDiario.toFixed(2)}`
                  }
                />
              </dl>
            )}
          </section>

          <section className="rounded-2xl border border-nutriplan-border bg-white p-5 shadow-[0_6px_20px_rgba(0,80,55,0.05)] sm:p-6">
            <h2 className="text-xl font-bold text-nutriplan-heading">Mis preferencias</h2>
            <p className="mt-2 max-w-lg text-sm leading-6 text-nutriplan-muted">
              Revisa tus preferencias alimentarias y los alimentos que deseas evitar.
            </p>
            <Link
              className="auth-primary-button mt-6 max-w-sm"
              to="/preferencias"
            >
              Revisar mis preferencias
            </Link>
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
