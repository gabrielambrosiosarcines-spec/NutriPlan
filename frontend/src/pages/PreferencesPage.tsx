import axios from 'axios'
import { useEffect, useState } from 'react'
import type { Dispatch, ReactNode, SetStateAction } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import backIcon from '../assets/figma/back.svg'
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
import { completeOnboarding, getProfile, updateProfile } from '../services/profile'
import type {
  ApiExcludedFood,
  ApiFood,
  ApiFoodPreference,
  ApiPreference,
} from '../types'

const MIN_DAILY_BUDGET = 0.01
const MAX_DAILY_BUDGET = 99999999.99

type PreferencesPageProps = {
  initialSetup?: boolean
}

type SetupStep = 1 | 2 | 3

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
  const [setupStep, setSetupStep] = useState<SetupStep>(1)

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
        setBudget(profile.presupuestoDiario?.toString() ?? '')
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

  function validateProfileData() {
    const parsedBudget = Number(budget)

    if (profileName.trim().length < 2) {
      setErrorMessage('El nombre debe tener al menos 2 caracteres.')
      return null
    }

    if (!Number.isFinite(parsedBudget) || parsedBudget < MIN_DAILY_BUDGET) {
      setErrorMessage('El presupuesto diario debe ser mayor a 0.')
      return null
    }

    if (parsedBudget > MAX_DAILY_BUDGET) {
      setErrorMessage('El presupuesto diario no puede superar 99999999.99.')
      return null
    }

    return {
      nombre: profileName.trim(),
      presupuestoDiario: parsedBudget,
    }
  }

  async function saveInitialProfileStep() {
    const profileData = validateProfileData()

    if (!profileData) {
      return
    }

    setIsSaving(true)
    setErrorMessage('')
    setSuccessMessage('')

    try {
      await updateProfile(profileData)
      setProfileName(profileData.nombre)
      setBudget(profileData.presupuestoDiario.toFixed(2))
      setSetupStep(2)
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos guardar tus datos personales. Puedes revisar e intentarlo nuevamente.',
        ),
      )
    } finally {
      setIsSaving(false)
    }
  }

  async function saveInitialDietaryStep() {
    setIsSaving(true)
    setErrorMessage('')
    setSuccessMessage('')

    try {
      await executePreferenceOperations(
        createRelationOperations({
          initialIds: initialPreferences,
          currentIds: selectedPreferences,
          add: addUserPreference,
          remove: removeUserPreference,
          setInitialIds: setInitialPreferences,
        }),
      )
      setInitialPreferences([...selectedPreferences])
      setSetupStep(3)
    } catch (error) {
      await refreshSavedCheckpoints()
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos guardar tus preferencias. Puedes revisar e intentarlo nuevamente.',
        ),
      )
    } finally {
      setIsSaving(false)
    }
  }

  async function saveInitialFoodStep() {
    const currentExcludedIds = excludedFoods.map((food) => food.id)

    setIsSaving(true)
    setErrorMessage('')
    setSuccessMessage('')

    try {
      await executePreferenceOperations([
        ...createRelationOperations({
          initialIds: initialFoodPreferences,
          currentIds: selectedFoodPreferences,
          add: addUserFoodPreference,
          remove: removeUserFoodPreference,
          setInitialIds: setInitialFoodPreferences,
        }),
        ...createRelationOperations({
          initialIds: initialExcludedFoods,
          currentIds: currentExcludedIds,
          add: addExcludedFood,
          remove: removeExcludedFood,
          setInitialIds: setInitialExcludedFoods,
        }),
      ])
      await completeOnboarding()
      setInitialFoodPreferences([...selectedFoodPreferences])
      setInitialExcludedFoods(currentExcludedIds)
      navigate('/dashboard', { replace: true })
    } catch (error) {
      await refreshSavedCheckpoints()
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos guardar tus alimentos. Puedes revisar e intentarlo nuevamente.',
        ),
      )
    } finally {
      setIsSaving(false)
    }
  }

  async function saveChanges() {
    const profileData = validateProfileData()

    if (!profileData) {
      return
    }

    const currentExcludedIds = excludedFoods.map((food) => food.id)
    const operations: PreferenceSaveOperation[] = [
      ...createRelationOperations({
        initialIds: initialPreferences,
        currentIds: selectedPreferences,
        add: addUserPreference,
        remove: removeUserPreference,
        setInitialIds: setInitialPreferences,
      }),
      ...createRelationOperations({
        initialIds: initialFoodPreferences,
        currentIds: selectedFoodPreferences,
        add: addUserFoodPreference,
        remove: removeUserFoodPreference,
        setInitialIds: setInitialFoodPreferences,
      }),
      ...createRelationOperations({
        initialIds: initialExcludedFoods,
        currentIds: currentExcludedIds,
        add: addExcludedFood,
        remove: removeExcludedFood,
        setInitialIds: setInitialExcludedFoods,
      }),
      {
        execute: () => updateProfile(profileData),
        markSynchronized: () => undefined,
      },
    ]

    setIsSaving(true)
    setErrorMessage('')
    setSuccessMessage('')

    try {
      await executePreferenceOperations(operations)
      setInitialPreferences([...selectedPreferences])
      setInitialFoodPreferences([...selectedFoodPreferences])
      setInitialExcludedFoods(currentExcludedIds)
      setProfileName(profileData.nombre)
      setBudget(profileData.presupuestoDiario.toFixed(2))
      setSuccessMessage('Tus preferencias se guardaron correctamente.')
    } catch (error) {
      await refreshSavedCheckpoints()
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos guardar todos los cambios. Puedes revisar e intentarlo nuevamente.',
        ),
      )
    } finally {
      setIsSaving(false)
    }
  }

  async function saveCurrentStep() {
    if (!initialSetup) {
      await saveChanges()
      return
    }

    if (setupStep === 1) {
      await saveInitialProfileStep()
    } else if (setupStep === 2) {
      await saveInitialDietaryStep()
    } else {
      await saveInitialFoodStep()
    }
  }

  function goToPreviousSetupStep() {
    setErrorMessage('')
    setSuccessMessage('')
    setSetupStep((current) => (current === 1 ? 1 : (current - 1) as SetupStep))
  }

  async function refreshSavedCheckpoints() {
    try {
      const savedRelations = await getSavedRelationIds()
      setInitialPreferences(savedRelations.preferenceIds)
      setInitialFoodPreferences(savedRelations.foodPreferenceIds)
      setInitialExcludedFoods(savedRelations.excludedFoodIds)
    } catch {
      // Las selecciones locales se conservan si la consulta de recuperación falla.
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

  const isSetupStepOne = initialSetup && setupStep === 1
  const isSetupStepTwo = initialSetup && setupStep === 2
  const isSetupStepThree = initialSetup && setupStep === 3

  return (
    <section
      className={[
        'min-h-screen px-4 pb-10 pt-6 sm:px-8 sm:pt-8 lg:px-10 lg:pb-12 lg:pt-10',
        initialSetup ? 'bg-nutriplan-background' : 'bg-nutriplan-surface',
      ].join(' ')}
    >
      <div
        className={[
          'relative z-10 mx-auto',
          'max-w-6xl',
        ].join(' ')}
      >
        {initialSetup ? (
          setupStep > 1 && (
            <button
              aria-label="Volver al paso anterior"
              className="inline-flex size-10 items-center justify-center rounded-full border border-nutriplan-border bg-white"
              disabled={isSaving}
              onClick={goToPreviousSetupStep}
              type="button"
            >
              <img alt="" className="size-5" src={backIcon} />
            </button>
          )
        ) : (
          <Link
            aria-label="Volver al inicio"
            className="inline-flex size-10 items-center justify-center rounded-full border border-nutriplan-border bg-white"
            to="/"
          >
            <img alt="" className="size-5" src={backIcon} />
          </Link>
        )}

        <div className="mt-5 max-w-4xl">
          <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
            {initialSetup ? 'Configuración inicial' : 'Mis preferencias'}
          </p>
          <h1 className="mt-2 text-3xl font-bold leading-tight text-nutriplan-heading sm:text-4xl lg:text-[42px]">
            {initialSetup
              ? 'Personaliza tu alimentación'
              : 'Tus preferencias, siempre a tu medida'}
          </h1>
          <p className="mt-3 max-w-3xl text-base leading-7 text-nutriplan-muted sm:text-lg">
            {initialSetup
              ? 'Completa estos pasos para que NutriPlan pueda personalizar tu experiencia.'
              : 'Selecciona únicamente opciones disponibles en NutriPlan. Puedes cambiar estas decisiones cuando quieras.'}
          </p>
        </div>

        {initialSetup ? (
          <div
            aria-label={`Paso ${setupStep} de 3`}
            className="mt-7 max-w-5xl rounded-2xl border border-nutriplan-border bg-white p-5 shadow-nutriplan-card sm:p-6"
          >
            <div className="flex items-center justify-between text-base font-semibold text-nutriplan-muted">
              <span>Paso {setupStep} de 3</span>
              <span>
                {setupStep === 1
                  ? 'Datos personales'
                  : setupStep === 2
                    ? 'Preferencias'
                    : 'Alimentos'}
              </span>
            </div>
            <div className="relative mt-5">
              <div className="absolute left-[16.67%] right-[16.67%] top-5 h-1 rounded-full bg-[#e5e9e5]">
                <div
                  className={[
                    'h-full rounded-full bg-nutriplan-secondary transition-[width]',
                    setupStep === 1 ? 'w-0' : setupStep === 2 ? 'w-1/2' : 'w-full',
                  ].join(' ')}
                />
              </div>
              <div className="relative grid grid-cols-3">
                {[
                  ['Datos', 1],
                  ['Preferencias', 2],
                  ['Alimentos', 3],
                ].map(([label, step]) => {
                  const stepNumber = Number(step)
                  const isCompleted = stepNumber <= setupStep

                  return (
                    <div
                      className={[
                        'flex flex-col items-center gap-3 text-center text-sm',
                        isCompleted
                          ? 'font-bold text-nutriplan-primary'
                          : 'text-nutriplan-muted',
                      ].join(' ')}
                      key={label}
                    >
                      <span
                        className={[
                          'grid size-10 place-items-center rounded-full border-2 bg-white text-sm',
                          isCompleted
                            ? 'border-nutriplan-secondary bg-nutriplan-secondary text-white'
                            : 'border-nutriplan-border text-nutriplan-muted',
                        ].join(' ')}
                      >
                        {stepNumber}
                      </span>
                      <span>{label}</span>
                    </div>
                  )
                })}
              </div>
            </div>
          </div>
        ) : (
          <div className="mt-6 h-2 max-w-3xl overflow-hidden rounded-full bg-[#e5e9e5]">
            <div className="h-full w-full rounded-full bg-nutriplan-primary" />
          </div>
        )}

        {errorMessage && (
          <div
            aria-live="polite"
            className="mt-5 max-w-5xl rounded-2xl border border-[#e7b6b6] bg-[#fff4f4] px-5 py-4 text-sm text-[#a32929]"
          >
            {errorMessage}
          </div>
        )}

        {successMessage && (
          <div
            aria-live="polite"
            className="mt-5 max-w-5xl rounded-2xl border border-[#b7d99b] bg-[#f1fae8] px-5 py-4 text-sm text-[#25632b]"
          >
            {successMessage}
          </div>
        )}

        <div
          className={[
            'mt-6 grid w-full gap-5',
            initialSetup ? 'max-w-5xl grid-cols-1' : 'lg:grid-cols-2',
          ].join(' ')}
        >
          {isSetupStepOne && (
            <section className="w-full rounded-2xl border border-nutriplan-border bg-white p-6 shadow-nutriplan-card sm:p-7">
              <h2 className="text-2xl font-bold text-nutriplan-heading sm:text-[26px]">
                Datos personales
              </h2>
              <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
                Estos datos vienen del registro y puedes ajustarlos antes de continuar.
              </p>
              <div className="mt-6">
                <label className="block">
                  <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
                    Nombre
                  </span>
                  <input
                    className="auth-input min-h-[52px]"
                    minLength={2}
                    onChange={(event) => setProfileName(event.target.value)}
                    required
                    type="text"
                    value={profileName}
                  />
                </label>
              </div>
            </section>
          )}

          {(!initialSetup || isSetupStepTwo) && (
            <PreferenceSection
              description="Estas opciones provienen del catálogo de preferencias alimentarias."
              options={availablePreferences}
              selectedIds={selectedPreferences}
              spacious={initialSetup}
              title="Preferencias y restricciones disponibles"
              onToggle={(id) => toggleId(id, setSelectedPreferences)}
            />
          )}

          {(!initialSetup || isSetupStepThree) && (
            <PreferenceSection
              description="Elige alimentos que te gustaría encontrar con más frecuencia."
              options={availableFoodPreferences}
              selectedIds={selectedFoodPreferences}
              spacious={initialSetup}
              title="Alimentos que prefieres"
              onToggle={(id) => toggleId(id, setSelectedFoodPreferences)}
            />
          )}

          {(!initialSetup || isSetupStepThree) && (
            <section className={[
              'rounded-2xl border border-nutriplan-border bg-white shadow-nutriplan-card',
              initialSetup ? 'p-7' : 'p-5 sm:p-6',
            ].join(' ')}>
            <h2 className="text-xl font-bold text-nutriplan-heading">
              Alimentos que deseas evitar
            </h2>
            <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
              Añade alimentos del catálogo para que no se consideren en tus recomendaciones.
            </p>
            <div className="mt-5 flex flex-col gap-3 sm:flex-row sm:items-stretch">
              <select
                aria-label="Seleccionar alimento a excluir"
                className={[
                  'auth-input min-h-12 min-w-0 flex-1 rounded-xl',
                  initialSetup ? 'min-h-[52px]' : '',
                ].join(' ')}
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
                className="min-h-12 rounded-xl bg-nutriplan-primary px-6 font-bold text-white transition-colors hover:bg-[#003d2a] disabled:cursor-not-allowed disabled:opacity-50"
                disabled={!selectedFoodToExclude}
                onClick={addFoodToExcluded}
                type="button"
              >
                Añadir
              </button>
            </div>
            <div className="mt-4 flex min-h-12 flex-wrap gap-2 rounded-xl border border-dashed border-nutriplan-border bg-[#fbfdfb] p-3">
              {excludedFoods.length > 0 ? (
                excludedFoods.map((food) => (
                  <span
                    className="inline-flex min-h-8 items-center gap-2 rounded-full border border-[#dce8d7] bg-nutriplan-selected-soft px-3 text-sm font-medium text-nutriplan-heading"
                    key={food.id}
                  >
                    {food.nombre}
                    <button
                      aria-label={`Eliminar ${food.nombre}`}
                      className="grid size-5 place-items-center rounded-full text-lg leading-none text-nutriplan-muted hover:bg-white hover:text-nutriplan-heading"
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
          )}

          {(!initialSetup || isSetupStepOne) && (
            <BudgetField budget={budget} onChange={setBudget} spacious={initialSetup} />
          )}
        </div>

        <div className="mt-8 flex max-w-5xl flex-col-reverse gap-3 sm:flex-row sm:justify-end">
          {initialSetup && setupStep > 1 ? (
            <button
              className="flex min-h-12 w-full items-center justify-center rounded-xl border border-nutriplan-border px-6 font-semibold text-nutriplan-heading hover:border-nutriplan-secondary sm:w-36"
              disabled={isSaving}
              onClick={goToPreviousSetupStep}
              type="button"
            >
              Atrás
            </button>
          ) : !initialSetup ? (
            <Link
              className="flex min-h-12 w-full items-center justify-center rounded-xl border border-nutriplan-border px-6 font-semibold text-nutriplan-heading hover:border-nutriplan-secondary sm:w-36"
              to="/"
            >
              Cancelar
            </Link>
          ) : null}
          <button
            className={[
               'auth-primary-button min-h-12 w-full',
               isSetupStepOne ? '' : 'sm:w-40 sm:px-8',
            ].join(' ')}
            disabled={isSaving}
            onClick={() => void saveCurrentStep()}
            type="button"
          >
            {isSaving
              ? 'Guardando…'
              : initialSetup
                ? setupStep === 3
                  ? 'Completar configuración'
                  : 'Guardar y continuar'
                : 'Guardar cambios'}
          </button>
        </div>
      </div>
    </section>
  )
}

type PreferenceSaveOperation = {
  execute: () => Promise<unknown>
  isAlreadyApplied?: (error: unknown) => boolean
  markSynchronized: () => void
}

type RelationSyncOptions = {
  initialIds: number[]
  currentIds: number[]
  add: (id: number) => Promise<unknown>
  remove: (id: number) => Promise<unknown>
  setInitialIds: Dispatch<SetStateAction<number[]>>
}

function createRelationOperations({
  initialIds,
  currentIds,
  add,
  remove,
  setInitialIds,
}: RelationSyncOptions): PreferenceSaveOperation[] {
  const operations: PreferenceSaveOperation[] = []

  initialIds
    .filter((id) => !currentIds.includes(id))
    .forEach((id) =>
      operations.push({
        execute: () => remove(id),
        isAlreadyApplied: (error) => hasResponseStatus(error, 404),
        markSynchronized: () =>
          setInitialIds((current) => current.filter((currentId) => currentId !== id)),
      }),
    )

  currentIds
    .filter((id) => !initialIds.includes(id))
    .forEach((id) =>
      operations.push({
        execute: () => add(id),
        isAlreadyApplied: (error) => hasResponseStatus(error, 409),
        markSynchronized: () =>
          setInitialIds((current) =>
            current.includes(id) ? current : [...current, id],
          ),
      }),
    )

  return operations
}

async function executePreferenceOperations(
  operations: PreferenceSaveOperation[],
) {
  for (const operation of operations) {
    try {
      await operation.execute()
      operation.markSynchronized()
    } catch (error) {
      if (operation.isAlreadyApplied?.(error)) {
        operation.markSynchronized()
        continue
      }

      throw error
    }
  }
}

async function getSavedRelationIds() {
  const [preferences, foodPreferences, excludedFoods] = await Promise.all([
    getUserPreferences(),
    getUserFoodPreferences(),
    getExcludedFoods(),
  ])

  return {
    preferenceIds: preferences.map((item) => item.id),
    foodPreferenceIds: foodPreferences.map((item) => item.id),
    excludedFoodIds: excludedFoods.map((item) => item.id),
  }
}

function hasResponseStatus(error: unknown, status: number) {
  return axios.isAxiosError(error) && error.response?.status === status
}

type BudgetFieldProps = {
  budget: string
  onChange: (value: string) => void
  spacious?: boolean
}

function BudgetField({ budget, onChange, spacious = false }: BudgetFieldProps) {
  return (
    <section className={[
      'w-full rounded-2xl border border-nutriplan-border bg-white shadow-nutriplan-card',
      spacious ? 'p-7' : 'p-5 sm:p-6',
    ].join(' ')}>
      <h2 className="text-xl font-bold text-nutriplan-heading">
        Presupuesto diario
      </h2>
      <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
        Este valor se utiliza para generar recomendaciones compatibles con tu presupuesto.
      </p>
      <label className="mt-4 block w-full max-w-md">
        <span className="mb-2 block text-sm font-semibold text-nutriplan-heading">
          Presupuesto en soles
        </span>
        <div className="flex w-full overflow-hidden rounded-xl border border-nutriplan-border bg-white focus-within:border-nutriplan-secondary focus-within:ring-2 focus-within:ring-[#388d00]/15">
          <span className="flex min-h-12 shrink-0 items-center border-r border-nutriplan-border bg-[#f3f8f1] px-4 text-sm font-bold text-nutriplan-primary">
            S/
          </span>
          <input
            aria-label="Presupuesto diario"
            className={[
              'auth-input min-w-0 flex-1 rounded-none border-0 px-4 focus:border-transparent focus:shadow-none',
              spacious ? 'min-h-[52px]' : '',
            ].join(' ')}
            max={MAX_DAILY_BUDGET}
            min={MIN_DAILY_BUDGET}
            onChange={(event) => onChange(event.target.value)}
            required
            step="0.01"
            type="number"
            value={budget}
          />
        </div>
      </label>
    </section>
  )
}

type PreferenceSectionProps = {
  description: string
  options: Array<ApiPreference | ApiFoodPreference>
  selectedIds: number[]
  spacious?: boolean
  title: string
  onToggle: (id: number) => void
}

function PreferenceSection({
  description,
  options,
  selectedIds,
  spacious = false,
  title,
  onToggle,
}: PreferenceSectionProps) {
  return (
    <section className={[
      'rounded-2xl border border-nutriplan-border bg-white shadow-nutriplan-card',
      spacious ? 'p-7' : 'p-5 sm:p-6',
    ].join(' ')}>
      <h2 className="text-xl font-bold text-nutriplan-heading">{title}</h2>
      <p className="mt-2 text-sm leading-6 text-nutriplan-muted">{description}</p>
      {options.length > 0 ? (
        <div className={[
          'grid sm:grid-cols-2',
          spacious ? 'mt-5 gap-3' : 'mt-4 gap-3',
        ].join(' ')}>
          {options.map((option) => {
            const selected = selectedIds.includes(option.id)

            return (
              <button
                aria-pressed={selected}
                className={[
                  [
                    'flex min-h-12 flex-col justify-center rounded-xl border px-4 py-3 text-left transition-colors',
                    spacious ? 'sm:min-h-16 sm:px-5' : '',
                  ].join(' '),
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
                  <span className="min-w-0 font-semibold leading-5 text-nutriplan-heading">
                    {option.nombre}
                  </span>
                </span>
                {'descripcion' in option && option.descripcion && (
                  <span className="mt-1.5 block pl-8 text-xs leading-5 text-nutriplan-muted">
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
