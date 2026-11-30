import axios from 'axios'
import { useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import dashboardHeroImage from '../assets/images/dashboard/dashboard-hero.jpg'
import breakfastImage from '../assets/figma/recipe-breakfast.png'
import calendarIcon from '../assets/figma/quick-calendar.svg'
import cartIcon from '../assets/figma/quick-cart.svg'
import chefIcon from '../assets/figma/quick-chef.svg'
import forkIcon from '../assets/figma/fork.svg'
import recipeClockIcon from '../assets/figma/recipe-clock.svg'
import recipeChickenImage from '../assets/figma/recipe-chicken.png'
import recipeSaladImage from '../assets/figma/recipe-salad.png'
import { getApiErrorMessage } from '../services/auth'
import { getCurrentMenu } from '../services/menu'
import { getProfile } from '../services/profile'
import { ProfileAvatar } from '../components/profile/ProfileAvatar'
import type { ApiCurrentMenu, ApiMenuMeal, ApiProfile, QuickAccess } from '../types'

const quickAccess: QuickAccess[] = [
  { label: 'Mi menú semanal', to: '/menu-semanal', icon: 'calendar' },
  { label: 'Explorar recetas', to: '/recetas', icon: 'chef' },
  { label: 'Lista de compras', to: '/lista-compras', icon: 'cart' },
]

const quickAccessIcons = {
  calendar: calendarIcon,
  chef: chefIcon,
  cart: cartIcon,
}

const dashboardMealTypes: Array<ApiMenuMeal['tipoComida']> = [
  'Desayuno',
  'Almuerzo',
  'Cena',
]

const mealPhotos: Record<ApiMenuMeal['tipoComida'], string> = {
  Desayuno: breakfastImage,
  Almuerzo: recipeChickenImage,
  Cena: recipeSaladImage,
  Merienda: breakfastImage,
}

export function HomePage() {
  const [profile, setProfile] = useState<ApiProfile | null>(null)
  const [menu, setMenu] = useState<ApiCurrentMenu | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [errorMessage, setErrorMessage] = useState('')
  const [menuMessage, setMenuMessage] = useState('')
  const [menuErrorMessage, setMenuErrorMessage] = useState('')
  const [menuStatus, setMenuStatus] = useState<'available' | 'empty' | 'error'>(
    'empty',
  )
  const [reloadToken, setReloadToken] = useState(0)

  useEffect(() => {
    let isMounted = true

    async function loadDashboard() {
      setIsLoading(true)
      setErrorMessage('')
      setMenuMessage('')
      setMenuErrorMessage('')

      const [profileResult, menuResult] = await Promise.allSettled([
        getProfile(),
        getCurrentMenu(),
      ])

      if (!isMounted) {
        return
      }

      if (profileResult.status === 'fulfilled') {
        setProfile(profileResult.value)
      } else {
        setErrorMessage(
          getApiErrorMessage(
            profileResult.reason,
            'No pudimos cargar tu información de inicio.',
          ),
        )
      }

      if (menuResult.status === 'fulfilled') {
        setMenu(menuResult.value)
        setMenuStatus('available')
      } else if (
        axios.isAxiosError(menuResult.reason) &&
        menuResult.reason.response?.status === 404
      ) {
        setMenu(null)
        setMenuStatus('empty')
        setMenuMessage('Todavía no tienes un menú semanal generado.')
      } else {
        setMenu(null)
        setMenuStatus('error')
        setMenuErrorMessage(
          getApiErrorMessage(
            menuResult.reason,
            'No pudimos consultar tu menú actual.',
          ),
        )
      }

      setIsLoading(false)
    }

    void loadDashboard()

    return () => {
      isMounted = false
    }
  }, [reloadToken])

  const displayName = profile?.nombre || 'tu día'
  const today = getLocalDate()
  const currentDay = useMemo(
    () =>
      menu?.dias.find((day) => day.fecha === today) ??
      menu?.dias.find((day) => day.fecha > today) ??
      menu?.dias[menu.dias.length - 1] ??
      null,
    [menu, today],
  )
  const isToday = currentDay?.fecha === today

  if (isLoading) {
    return <DashboardState message="Cargando tu inicio…" />
  }

  if (errorMessage && !profile) {
    return (
      <DashboardState
        action={
          <button
            className="auth-primary-button max-w-sm"
            onClick={() => window.location.reload()}
            type="button"
          >
            Intentar nuevamente
          </button>
        }
        message={errorMessage}
      />
    )
  }

  return (
    <section className="min-h-screen bg-nutriplan-background px-4 pb-10 pt-6 sm:px-8 sm:pt-8 lg:px-10 lg:pb-12 lg:pt-10">
      <div className="mx-auto max-w-7xl">
        <div className="flex max-w-3xl items-center gap-4">
          <ProfileAvatar
            className="border-2 border-white shadow-[0_4px_14px_rgba(0,80,55,0.12)]"
            profile={profile}
            sizeClassName="size-12"
          />
          <div>
            <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
              Tu espacio personal
            </p>
            <h1 className="mt-1 max-w-[700px] text-2xl font-bold leading-tight text-nutriplan-heading sm:text-3xl">
              ¡Hola, {displayName}! 👋
            </h1>
          </div>
        </div>
        <p className="mt-2 max-w-[520px] text-sm leading-6 text-nutriplan-muted sm:text-base sm:leading-7">
          Organiza tus comidas y toma decisiones saludables de forma sencilla.
        </p>

        {errorMessage && (
          <div
            aria-live="polite"
            className="mt-5 max-w-3xl rounded-xl border border-[#e7b6b6] bg-[#fff4f4] px-4 py-3 text-sm text-[#a32929]"
          >
            {errorMessage}
          </div>
        )}

        <div className="mt-7 grid gap-6 lg:grid-cols-[minmax(0,1.5fr)_minmax(300px,0.72fr)]">
          <section className="grid overflow-hidden rounded-2xl border border-nutriplan-border bg-white shadow-[0_8px_24px_rgba(0,80,55,0.10)] lg:grid-cols-[minmax(0,1.05fr)_minmax(300px,0.95fr)]">
            <div className="bg-nutriplan-primary p-6 text-white sm:p-7">
              <div className="flex flex-wrap items-start justify-between gap-4">
                <div>
                  <p className="text-sm font-semibold uppercase tracking-[0.12em] text-white/70">
                    {menuStatus === 'error'
                      ? 'Menú actual'
                      : menu
                        ? 'Menú semanal'
                        : profile?.onboardingCompletado === false
                          ? 'Siguiente paso'
                          : 'Menú semanal'}
                  </p>
                  <h2 className="mt-2 text-xl font-bold sm:text-2xl">
                    {menuStatus === 'error'
                      ? 'No pudimos cargar tu menú'
                      : menu
                        ? isToday
                          ? 'Tu alimentación de hoy'
                          : 'Próximo día de tu menú'
                        : profile?.onboardingCompletado === false
                          ? 'Configura tu alimentación'
                          : 'Genera tu menú semanal'}
                  </h2>
                </div>
                <span className="rounded-full bg-white/10 px-3 py-2 text-xs font-semibold text-white/80">
                  {menuStatus === 'error'
                    ? 'Error'
                    : menu
                      ? menu.estado
                      : profile?.onboardingCompletado === false
                        ? 'Pendiente'
                        : 'Configurado'}
                </span>
              </div>

              {menuStatus === 'error' ? (
                <div className="mt-6 rounded-xl bg-white/10 p-5">
                  <p className="text-sm leading-6 text-white/80">{menuErrorMessage}</p>
                  <button
                    className="mt-5 min-h-11 rounded-xl bg-nutriplan-selected px-5 text-sm font-bold text-nutriplan-primary"
                    onClick={() => setReloadToken((current) => current + 1)}
                    type="button"
                  >
                    Reintentar
                  </button>
                </div>
              ) : menu && currentDay ? (
                <div className="mt-6 rounded-xl bg-white/10 p-5">
                  <p className="text-sm leading-6 text-white/80">
                    {isToday
                      ? 'Tu menú está listo para acompañarte durante el día.'
                      : formatDashboardDate(currentDay.fecha)}
                  </p>
                  {menu.comidasNoAsignadas > 0 && (
                    <p className="mt-3 text-sm text-white/70">
                      {menu.comidasNoAsignadas} comida
                      {menu.comidasNoAsignadas === 1 ? '' : 's'} pendiente
                      {menu.comidasNoAsignadas === 1 ? '' : 's'} de asignar.
                    </p>
                  )}
                </div>
              ) : profile?.onboardingCompletado === false ? (
                <div className="mt-6 rounded-xl bg-white/10 p-5">
                  <p className="text-sm leading-6 text-white/80">
                    {menuMessage ||
                      'Completa tus preferencias para tener una base lista para tu próximo menú.'}
                  </p>
                  <Link
                    className="mt-5 inline-flex min-h-11 items-center rounded-xl bg-nutriplan-selected px-5 font-bold text-nutriplan-primary"
                    to="/configuracion-inicial"
                  >
                    Configurar preferencias
                  </Link>
                </div>
              ) : (
                <div className="mt-6 rounded-xl bg-white/10 p-5">
                  <p className="text-sm leading-6 text-white/80">
                    {menuMessage ||
                      'Tu configuración está lista. Genera tu menú semanal cuando quieras.'}
                  </p>
                </div>
              )}

              {menu && menu.advertencias.length > 0 && (
                <p className="mt-4 text-sm leading-6 text-white/75">
                  {menu.advertencias[0]}
                </p>
              )}
              <Link
                className="mt-5 inline-flex min-h-10 items-center rounded-xl bg-nutriplan-selected px-4 text-sm font-bold text-nutriplan-primary hover:bg-[#b9e200]"
                to={menu ? '/menu-semanal' : profile?.onboardingCompletado === false ? '/configuracion-inicial' : '/menu-semanal'}
              >
                {menu
                  ? 'Consultar menú semanal'
                  : profile?.onboardingCompletado === false
                    ? 'Configurar preferencias'
                    : 'Generar menú semanal'}
              </Link>
            </div>
            <div className="relative aspect-[1144/786] h-full w-full overflow-hidden lg:self-center">
              <img
                alt="Comida saludable de NutriPlan"
                className="h-full w-full object-cover object-center"
                src={dashboardHeroImage}
              />
            </div>
          </section>

          <section className="rounded-2xl border border-nutriplan-border bg-white p-6 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
            <p className="text-sm font-semibold uppercase tracking-[0.12em] text-nutriplan-secondary">
              Tu presupuesto
            </p>
            <p className="mt-2 text-3xl font-bold text-nutriplan-heading">
              S/ {profile?.presupuestoDiario?.toFixed(2) ?? '—'}
            </p>
            <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
              Presupuesto diario guardado en tu perfil.
            </p>
            <Link
              className="mt-6 inline-flex min-h-11 items-center rounded-xl border border-nutriplan-border px-4 text-sm font-bold text-nutriplan-primary hover:border-nutriplan-secondary"
              to="/perfil"
            >
              Editar presupuesto
            </Link>
          </section>
        </div>

        <section className="mt-9">
          <div className="flex flex-wrap items-end justify-between gap-3">
            <div>
              <p className="text-sm font-semibold uppercase tracking-[0.12em] text-nutriplan-secondary">
                Plan de hoy
              </p>
              <h2 className="mt-1 text-xl font-bold leading-tight text-nutriplan-heading sm:text-2xl">
                Hoy en tu mesa
              </h2>
            </div>
            {menu && currentDay && !isToday && (
              <p className="text-sm text-nutriplan-muted">{formatDashboardDate(currentDay.fecha)}</p>
            )}
          </div>

          {menuStatus === 'error' ? (
            <div className="mt-4 rounded-2xl border border-[#e7b6b6] bg-[#fff4f4] p-5 text-sm text-[#a32929]">
              {menuErrorMessage}
            </div>
          ) : menu && currentDay ? (
            <div className="mt-4 grid items-stretch gap-4 md:grid-cols-2 lg:grid-cols-3">
              {dashboardMealTypes.map((mealType) => (
                <DashboardMealCard
                  key={mealType}
                  meal={currentDay.comidas.find((meal) => meal.tipoComida === mealType) ?? null}
                  mealType={mealType}
                />
              ))}
            </div>
          ) : (
            <div className="mt-4 rounded-2xl border border-dashed border-nutriplan-border bg-white p-5">
              <p className="text-sm leading-6 text-nutriplan-muted">
                {menuMessage || 'Todavía no hay comidas asignadas para mostrar.'}
              </p>
              <Link
                className="mt-4 inline-flex min-h-10 items-center rounded-xl bg-nutriplan-primary px-4 text-sm font-bold text-white"
                to={profile?.onboardingCompletado === false ? '/configuracion-inicial' : '/menu-semanal'}
              >
                {profile?.onboardingCompletado === false
                  ? 'Configurar preferencias'
                  : 'Generar menú semanal'}
              </Link>
            </div>
          )}
        </section>

        <section className="mt-9">
          <h2 className="text-xl font-bold leading-tight text-nutriplan-heading sm:text-2xl">
            Accesos rápidos
          </h2>
        <div className="mt-4 grid gap-3 md:grid-cols-3">
          {quickAccess.map((access) => (
            <Link
              className="flex min-h-14 items-center rounded-xl border border-nutriplan-border bg-white px-4 text-sm font-bold text-nutriplan-heading transition-colors hover:border-nutriplan-secondary"
              key={access.to}
              to={access.to}
            >
              <img alt="" className="size-6 shrink-0" src={quickAccessIcons[access.icon]} />
              <span className="ml-3">{access.label}</span>
              <span aria-hidden="true" className="ml-auto text-xl text-nutriplan-muted">
                →
              </span>
            </Link>
          ))}
        </div>
        </section>
      </div>
    </section>
  )
}

type DashboardMealCardProps = {
  meal: ApiMenuMeal | null
  mealType: ApiMenuMeal['tipoComida']
}

function DashboardMealCard({ meal, mealType }: DashboardMealCardProps) {
  const assignedMeal =
    meal &&
    meal.estado === 'Asignada' &&
    meal.recetaId !== null &&
    meal.recetaNombre !== null
      ? meal
      : null

  return (
    <article className="flex h-full min-h-[140px] items-center gap-4 rounded-xl border border-nutriplan-border bg-white p-4 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
      <div className="relative size-24 shrink-0 overflow-hidden rounded-xl bg-nutriplan-selected-soft">
        {assignedMeal ? (
          <Link
            aria-label={`Ver receta ${assignedMeal.recetaNombre}`}
            className="block size-full"
            to={`/recetas/${assignedMeal.recetaId}`}
          >
            <img
              alt=""
              className="size-full object-cover transition-transform hover:scale-105"
              src={mealPhotos[mealType]}
            />
          </Link>
        ) : (
          <div className="flex size-full items-center justify-center text-nutriplan-muted">
            <img alt="" className="size-8 opacity-60" src={forkIcon} />
          </div>
        )}
      </div>
      <div className="min-w-0 flex-1">
        <p className="text-xs font-semibold uppercase tracking-[0.1em] text-nutriplan-secondary">
          {mealType}
        </p>
        {assignedMeal ? (
          <Link
            className="mt-1 block min-h-10 break-words text-base font-bold leading-5 text-nutriplan-heading hover:text-nutriplan-primary hover:underline"
            to={`/recetas/${assignedMeal.recetaId}`}
          >
            {assignedMeal.recetaNombre}
          </Link>
        ) : (
          <p className="mt-1 text-base font-bold leading-5 text-nutriplan-heading">
            Sin receta asignada
          </p>
        )}
        {meal?.tiempoPreparacionMinutos !== null &&
          meal?.tiempoPreparacionMinutos !== undefined && (
            <span className="mt-3 inline-flex max-w-full items-center gap-1.5 rounded-full bg-[#f1f5ef] px-3 py-1.5 text-xs font-semibold text-nutriplan-muted">
              <img alt="" className="size-3.5" src={recipeClockIcon} />
              {meal.tiempoPreparacionMinutos} min de preparación
            </span>
          )}
        {!assignedMeal && meal?.motivoNoAsignacion && (
          <p className="mt-2 truncate text-xs leading-5 text-[#9a5a1d]">
            {formatMealReason(meal.motivoNoAsignacion)}
          </p>
        )}
      </div>
    </article>
  )
}

function formatMealReason(reason: string) {
  const messages: Record<string, string> = {
    PresupuestoInsuficiente:
      'No encontramos una receta compatible con tu presupuesto.',
    SinRecetasCompatibles:
      'No encontramos recetas compatibles con tus preferencias.',
  }

  return messages[reason] ?? reason
}

function getLocalDate() {
  const date = new Date()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${date.getFullYear()}-${month}-${day}`
}

function formatDashboardDate(date: string) {
  const formatted = new Intl.DateTimeFormat('es-PE', {
    day: 'numeric',
    month: 'long',
    weekday: 'long',
    timeZone: 'UTC',
  }).format(new Date(`${date}T12:00:00Z`))

  return `Mostrando el menú del ${formatted}.`
}

type DashboardStateProps = {
  action?: ReactNode
  message: string
}

function DashboardState({ action, message }: DashboardStateProps) {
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
