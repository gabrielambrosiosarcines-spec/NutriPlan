import { useEffect, useState } from 'react'
import type { ReactNode } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import backIcon from '../assets/figma/back.svg'
import decorationImage from '../assets/figma/preferences-decoration.png'
import { getApiErrorMessage } from '../services/auth'
import {
  addExcludedFood,
  addUserFoodPreference,
  addUserPreference,
  getExcludedFoods,
  getFoodPreferenceOptions,
  getFoods,
  getPreferenceOptions,
  getUserFoodPreferences,
  getUserPreferences,
  removeExcludedFood,
  removeUserFoodPreference,
  removeUserPreference,
} from '../services/preferences'
import { getProfile, updateProfile } from '../services/profile'
import type {
  ApiExcludedFood,
  ApiFood,
  ApiFoodPreference,
  ApiPreference,
} from '../types'

type PreferencesPageProps = {
  initialSetup?: boolean
}

export function PreferencesPage({
  initialSetup = false,
}: PreferencesPageProps) {
  const navigate = useNavigate()
  const [availablePreferences, setAvailablePreferences] = useState<ApiPreference[]>([])
  const [selectedPreferences, setSelectedPreferences] = useState<number[]>([])
  const [initialPreferences, setInitialPreferences] = useState<number[]>([])
  const [availableFoodPreferences, setAvailableFoodPreferences] = useState<
    ApiFoodPreference[]
  >([])
  const [selectedFoodPreferences, setSelectedFoodPreferences] = useState<number[]>([])
  const [initialFoodPreferences, setInitialFoodPreferences] = useState<number[]>([])
  const [availableFoods, setAvailableFoods] = useState<ApiFood[]>([])
  const [excludedFoods, setExcludedFoods] = useState<ApiExcludedFood[]>([])
  const [initialExcludedFoods, setInitialExcludedFoods] = useState<number[]>([])
  const [profileName, setProfileName] = useState('')
  const [budget, setBudget] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [errorMessage, setErrorMessage] = useState('')
  const [successMessage, setSuccessMessage] = useState('')
  const [selectedFoodToExclude, setSelectedFoodToExclude] = useState('')

  useEffect(() => {
    let isMounted = true

    async function loadPreferences() {
      setIsLoading(true)
      setErrorMessage('')

      try {
        const [
          preferenceOptions,
          userPreferences,
          foodPreferenceOptions,
          userFoodPreferences,
          foods,
          userExcludedFoods,
          profile,
        ] = await Promise.all([
          getPreferenceOptions(),
          getUserPreferences(),
          getFoodPreferenceOptions(),
          getUserFoodPreferences(),
          getFoods(),
          getExcludedFoods(),
          getProfile(),
        ])

        if (!isMounted) {
          return
        }

        const preferenceIds = userPreferences.map((item) => item.id)
        const foodPreferenceIds = userFoodPreferences.map((item) => item.id)
        const excludedFoodIds = userExcludedFoods.map((item) => item.id)

        setAvailablePreferences(preferenceOptions)
        setSelectedPreferences(preferenceIds)
        setInitialPreferences(preferenceIds)
        setAvailableFoodPreferences(foodPreferenceOptions)
        setSelectedFoodPreferences(foodPreferenceIds)
        setInitialFoodPreferences(foodPreferenceIds)
        setAvailableFoods(foods)
        setExcludedFoods(userExcludedFoods)
        setInitialExcludedFoods(excludedFoodIds)
        setProfileName(profile.nombre)
        setBudget(String(profile.presupuestoDiario))
      } catch (error) {
        if (isMounted) {
          setErrorMessage(
            getApiErrorMessage(
              error,
              'No pudimos cargar tus preferencias. Inténtalo nuevamente.',
            ),
          )
        }
      } finally {
        if (isMounted) {
          setIsLoading(false)
        }
      }
    }

    void loadPreferences()

    return () => {
      isMounted = false
    }
  }, [])

  function toggleId(
    id: number,
    setter: (update: (current: number[]) => number[]) => void,
  ) {
    setter((current) =>
      current.includes(id)
        ? current.filter((currentId) => currentId !== id)
        : [...current, id],
    )
    setSuccessMessage('')
  }

  function addFoodToExcluded() {
    const foodId = Number(selectedFoodToExclude)
    const food = availableFoods.find((item) => item.id === foodId)

    if (!food || excludedFoods.some((item) => item.id === food.id)) {
      return
    }

    setExcludedFoods((current) => [...current, food])
    setSelectedFoodToExclude('')
    setSuccessMessage('')
  }

  function removeFoodFromExcluded(foodId: number) {
    setExcludedFoods((current) => current.filter((food) => food.id !== foodId))
    setSuccessMessage('')
  }

  async function saveChanges() {
    const parsedBudget = Number(budget)

    if (!Number.isFinite(parsedBudget) || parsedBudget < 0.01) {
      setErrorMessage('El presupuesto diario debe ser mayor a 0.')
      return
    }

    setIsSaving(true)
    setErrorMessage('')
    setSuccessMessage('')

    try {
      const currentExcludedIds = excludedFoods.map((food) => food.id)
      const operations: Promise<unknown>[] = []

      initialPreferences
        .filter((id) => !selectedPreferences.includes(id))
        .forEach((id) => operations.push(removeUserPreference(id)))
      selectedPreferences
        .filter((id) => !initialPreferences.includes(id))
        .forEach((id) => operations.push(addUserPreference(id)))

      initialFoodPreferences
        .filter((id) => !selectedFoodPreferences.includes(id))
        .forEach((id) => operations.push(removeUserFoodPreference(id)))
      selectedFoodPreferences
        .filter((id) => !initialFoodPreferences.includes(id))
        .forEach((id) => operations.push(addUserFoodPreference(id)))

      initialExcludedFoods
        .filter((id) => !currentExcludedIds.includes(id))
        .forEach((id) => operations.push(removeExcludedFood(id)))
      currentExcludedIds
        .filter((id) => !initialExcludedFoods.includes(id))
        .forEach((id) => operations.push(addExcludedFood(id)))

      operations.push(
        updateProfile({
          nombre: profileName,
          presupuestoDiario: parsedBudget,
        }),
      )

      // The profile endpoint requires the current name. It is loaded separately
      // on the profile screen, so only the budget is updated from this view.
      await Promise.all(operations)

      setInitialPreferences([...selectedPreferences])
      setInitialFoodPreferences([...selectedFoodPreferences])
      setInitialExcludedFoods(currentExcludedIds)
      setBudget(parsedBudget.toFixed(2))
      setSuccessMessage('Tus preferencias se guardaron correctamente.')

      if (initialSetup) {
        navigate('/', { replace: true })
      }
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos guardar tus preferencias. Revisa los cambios e inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsSaving(false)
    }
  }

  if (isLoading) {
    return <PreferencesState message="Cargando tus preferencias…" />
  }

  if (errorMessage && availablePreferences.length === 0 && availableFoods.length === 0) {
    return (
      <PreferencesState
        action={
          <button className="auth-primary-button max-w-sm" onClick={() => window.location.reload()} type="button">
            Intentar nuevamente
          </button>
        }
        message={errorMessage}
      />
    )
  }

  return (
    <section className="relative min-h-screen overflow-hidden bg-nutriplan-surface px-5 pb-12 pt-8 sm:px-8 lg:px-12 lg:pt-10">
      <img
        alt=""
        className="pointer-events-none absolute right-8 top-5 hidden h-36 w-52 object-fill opacity-70 sm:block"
        src={decorationImage}
      />

      <div className="relative z-10 mx-auto max-w-6xl">
        <Link
          aria-label="Volver al inicio"
          className="inline-flex size-10 items-center justify-center rounded-full border border-nutriplan-border bg-white"
          to={initialSetup ? '/' : '/'}
        >
          <img alt="" className="size-5" src={backIcon} />
        </Link>

        <div className="mt-6 max-w-3xl">
          <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
            {initialSetup ? 'Configuración inicial' : 'Mis preferencias'}
          </p>
          <h1 className="mt-3 text-3xl font-bold leading-tight text-nutriplan-heading lg:text-4xl">
            {initialSetup
              ? 'Personaliza tu alimentación'
              : 'Tus preferencias, siempre a tu medida'}
          </h1>
          <p className="mt-3 text-base leading-7 text-nutriplan-muted">
            Selecciona únicamente opciones disponibles en NutriPlan. Puedes cambiar
            estas decisiones cuando quieras.
          </p>
        </div>

        <div className="mt-8 h-2 max-w-3xl overflow-hidden rounded-full bg-[#e5e9e5]">
          <div className="h-full w-full rounded-full bg-nutriplan-primary" />
        </div>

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

        <div className="mt-8 grid gap-6 xl:grid-cols-2">
          <PreferenceSection
            description="Estas opciones provienen del catálogo de preferencias alimentarias."
            options={availablePreferences}
            selectedIds={selectedPreferences}
            title="Preferencias y restricciones disponibles"
            onToggle={(id) => toggleId(id, setSelectedPreferences)}
          />

          <PreferenceSection
            description="Elige alimentos que te gustaría encontrar con más frecuencia."
            options={availableFoodPreferences}
            selectedIds={selectedFoodPreferences}
            title="Alimentos que prefieres"
            onToggle={(id) => toggleId(id, setSelectedFoodPreferences)}
          />

          <section className="rounded-2xl border border-nutriplan-border bg-white p-5 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
            <h2 className="text-xl font-bold text-nutriplan-heading">
              Alimentos que deseas evitar
            </h2>
            <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
              Añade alimentos del catálogo para que no se consideren en tus recomendaciones.
            </p>
            <div className="mt-5 flex flex-col gap-3 sm:flex-row">
              <select
                aria-label="Seleccionar alimento a excluir"
                className="auth-input min-w-0 flex-1"
                onChange={(event) => setSelectedFoodToExclude(event.target.value)}
                value={selectedFoodToExclude}
              >
                <option value="">Selecciona un alimento</option>
                {availableFoods
                  .filter((food) => !excludedFoods.some((selected) => selected.id === food.id))
                  .map((food) => (
                    <option key={food.id} value={food.id}>
                      {food.nombre}
                    </option>
                  ))}
              </select>
              <button
                className="min-h-12 rounded-xl bg-nutriplan-primary px-5 font-bold text-white disabled:cursor-not-allowed disabled:opacity-50"
                disabled={!selectedFoodToExclude}
                onClick={addFoodToExcluded}
                type="button"
              >
                Añadir
              </button>
            </div>
            <div className="mt-5 flex min-h-12 flex-wrap gap-2 rounded-xl border border-dashed border-nutriplan-border p-3">
              {excludedFoods.length > 0 ? (
                excludedFoods.map((food) => (
                  <span
                    className="inline-flex min-h-8 items-center gap-2 rounded-full bg-[#f1f3f1] px-3 text-sm font-medium text-nutriplan-heading"
                    key={food.id}
                  >
                    {food.nombre}
                    <button
                      aria-label={`Eliminar ${food.nombre}`}
                      className="text-lg leading-none text-nutriplan-muted hover:text-nutriplan-heading"
                      onClick={() => removeFoodFromExcluded(food.id)}
                      type="button"
                    >
                      ×
                    </button>
                  </span>
                ))
              ) : (
                <span className="self-center text-sm text-nutriplan-muted">
                  Todavía no has excluido alimentos.
                </span>
              )}
            </div>
          </section>

          <section className="rounded-2xl border border-nutriplan-border bg-white p-5 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
            <h2 className="text-xl font-bold text-nutriplan-heading">
              Presupuesto diario
            </h2>
            <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
              Este valor se utiliza para generar recomendaciones compatibles con tu presupuesto.
            </p>
            <label className="mt-5 block max-w-sm">
              <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
                Presupuesto en soles
              </span>
              <div className="relative">
                <span className="pointer-events-none absolute inset-y-0 left-4 flex items-center text-sm font-semibold text-nutriplan-muted">
                  S/
                </span>
                <input
                  aria-label="Presupuesto diario"
                  className="auth-input pl-11"
                  min="0.01"
                  onChange={(event) => setBudget(event.target.value)}
                  step="0.01"
                  type="number"
                  value={budget}
                />
              </div>
            </label>
          </section>
        </div>

        <div className="mt-8 flex max-w-3xl flex-col-reverse gap-3 sm:flex-row sm:justify-end">
          <Link
            className="flex min-h-12 items-center justify-center rounded-xl border border-nutriplan-border px-6 font-semibold text-nutriplan-heading hover:border-nutriplan-secondary"
            to="/"
          >
            Cancelar
          </Link>
          <button
            className="auth-primary-button sm:w-auto sm:px-8"
            disabled={isSaving}
            onClick={() => void saveChanges()}
            type="button"
          >
            {isSaving
              ? 'Guardando…'
              : initialSetup
                ? 'Guardar y continuar'
                : 'Guardar cambios'}
          </button>
        </div>
      </div>
    </section>
  )
}

type PreferenceSectionProps = {
  description: string
  options: Array<ApiPreference | ApiFoodPreference>
  selectedIds: number[]
  title: string
  onToggle: (id: number) => void
}

function PreferenceSection({
  description,
  options,
  selectedIds,
  title,
  onToggle,
}: PreferenceSectionProps) {
  return (
    <section className="rounded-2xl border border-nutriplan-border bg-white p-5 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
      <h2 className="text-xl font-bold text-nutriplan-heading">{title}</h2>
      <p className="mt-2 text-sm leading-6 text-nutriplan-muted">{description}</p>
      {options.length > 0 ? (
        <div className="mt-5 grid gap-3 sm:grid-cols-2">
          {options.map((option) => {
            const selected = selectedIds.includes(option.id)

            return (
              <button
                aria-pressed={selected}
                className={[
                  'min-h-12 rounded-xl border px-4 text-left transition-colors',
                  selected
                    ? 'border-nutriplan-primary bg-nutriplan-selected-soft'
                    : 'border-nutriplan-border bg-white hover:border-nutriplan-secondary',
                ].join(' ')}
                key={option.id}
                onClick={() => onToggle(option.id)}
                type="button"
              >
                <span className="flex items-center gap-3">
                  <span
                    aria-hidden="true"
                    className={[
                      'grid size-5 shrink-0 place-items-center rounded-md border text-xs font-bold',
                      selected
                        ? 'border-nutriplan-primary bg-nutriplan-primary text-white'
                        : 'border-[#afbbb0] text-transparent',
                    ].join(' ')}
                  >
                    ✓
                  </span>
                  <span className="font-semibold text-nutriplan-heading">
                    {option.nombre}
                  </span>
                </span>
                {'descripcion' in option && option.descripcion && (
                  <span className="mt-2 block pl-8 text-xs leading-5 text-nutriplan-muted">
                    {option.descripcion}
                  </span>
                )}
              </button>
            )
          })}
        </div>
      ) : (
        <p className="mt-5 rounded-xl border border-dashed border-nutriplan-border px-4 py-5 text-sm text-nutriplan-muted">
          No hay opciones disponibles en este momento.
        </p>
      )}
    </section>
  )
}

type PreferencesStateProps = {
  action?: ReactNode
  message: string
}

function PreferencesState({ action, message }: PreferencesStateProps) {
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
