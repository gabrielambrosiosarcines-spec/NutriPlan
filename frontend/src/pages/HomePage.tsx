import axios from 'axios'
import { useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import plateImage from '../assets/figma/dashboard-plate.png'
import calendarIcon from '../assets/figma/quick-calendar.svg'
import cartIcon from '../assets/figma/quick-cart.svg'
import chefIcon from '../assets/figma/quick-chef.svg'
import { getApiErrorMessage } from '../services/auth'
import { getCurrentMenu } from '../services/menu'
import { getProfile } from '../services/profile'
import type { ApiCurrentMenu, ApiMenuMeal, ApiProfile, QuickAccess } from '../types'

const quickAccess: QuickAccess[] = [
  { label: 'Mi plan alimenticio', to: '/menu-semanal', icon: 'calendar' },
  { label: 'Explorar recetas', to: '/recetas', icon: 'chef' },
  { label: 'Lista de compras', to: '/lista-compras', icon: 'cart' },
]

const quickAccessIcons = {
  calendar: calendarIcon,
  chef: chefIcon,
  cart: cartIcon,
}

export function HomePage() {
  const [profile, setProfile] = useState<ApiProfile | null>(null)
  const [menu, setMenu] = useState<ApiCurrentMenu | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [errorMessage, setErrorMessage] = useState('')
  const [menuMessage, setMenuMessage] = useState('')

  useEffect(() => {
    let isMounted = true

    async function loadDashboard() {
      setIsLoading(true)
      setErrorMessage('')
      setMenuMessage('')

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
      } else if (
        axios.isAxiosError(menuResult.reason) &&
        menuResult.reason.response?.status === 404
      ) {
        setMenu(null)
        setMenuMessage('Todavía no tienes un menú semanal generado.')
      } else {
        setMenuMessage(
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
  }, [])

  const displayName = profile?.nombre || 'tu día'
  const today = getLocalDate()
  const currentDay = useMemo(
    () =>
      menu?.dias.find((day) => day.fecha === today) ??
      menu?.dias[0] ??
      null,
    [menu, today],
  )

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
    <section className="relative min-h-screen overflow-hidden bg-nutriplan-surface px-5 pb-12 pt-8 sm:px-8 sm:pt-10 lg:px-12 lg:pb-14 lg:pt-12">
      <img
        alt=""
        className="pointer-events-none absolute right-0 top-24 hidden h-[160px] w-[280px] object-cover opacity-80 sm:block lg:top-28 lg:h-[190px] lg:w-[330px]"
        src={plateImage}
      />

      <div className="relative z-10 mx-auto max-w-6xl">
        <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
          Tu espacio personal
        </p>
        <h1 className="mt-3 max-w-[700px] text-3xl font-bold leading-tight text-nutriplan-heading lg:text-4xl">
          ¡Hola, {displayName}! 👋
        </h1>
        <p className="mt-3 max-w-[520px] text-base leading-7 text-nutriplan-muted">
          Organiza tus comidas y toma decisiones saludables de forma sencilla.
        </p>

        {errorMessage && (
          <div
            aria-live="polite"
            className="mt-6 max-w-3xl rounded-xl border border-[#e7b6b6] bg-[#fff4f4] px-4 py-3 text-sm text-[#a32929]"
          >
            {errorMessage}
          </div>
        )}

        <div className="mt-8 grid gap-6 lg:grid-cols-[minmax(0,1.35fr)_minmax(280px,0.65fr)]">
          <section className="rounded-2xl bg-nutriplan-primary p-6 text-white shadow-[0_8px_24px_rgba(0,80,55,0.12)] sm:p-8">
            <div className="flex flex-wrap items-start justify-between gap-4">
              <div>
                <p className="text-sm font-semibold uppercase tracking-[0.12em] text-white/70">
                  {menu ? 'Menú actual' : 'Siguiente paso'}
                </p>
                <h2 className="mt-2 text-2xl font-bold sm:text-3xl">
                  {menu ? 'Tu alimentación de hoy' : 'Configura tu alimentación'}
                </h2>
              </div>
              <span className="rounded-full bg-white/10 px-3 py-2 text-xs font-semibold text-white/80">
                {menu ? menu.estado : 'Pendiente'}
              </span>
            </div>

            {menu && currentDay ? (
              <div className="mt-7 grid gap-3 sm:grid-cols-2">
                {currentDay.comidas.map((meal) => (
                  <DashboardMealCard key={meal.id} meal={meal} />
                ))}
              </div>
            ) : (
              <div className="mt-7 rounded-xl bg-white/10 p-5">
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
            )}

            {menu && menu.advertencias.length > 0 && (
              <p className="mt-5 text-sm leading-6 text-white/75">
                {menu.advertencias[0]}
              </p>
            )}
            {menu && (
              <Link
                className="mt-6 inline-flex min-h-11 items-center rounded-xl bg-white/10 px-5 text-sm font-bold text-white hover:bg-white/20"
                to="/menu-semanal"
              >
                Ver menú semanal
              </Link>
            )}
          </section>

          <section className="rounded-2xl border border-nutriplan-border bg-white p-6 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
            <p className="text-sm font-semibold uppercase tracking-[0.12em] text-nutriplan-secondary">
              Tu presupuesto
            </p>
            <p className="mt-3 text-3xl font-bold text-nutriplan-heading">
              S/ {profile?.presupuestoDiario.toFixed(2) ?? '—'}
            </p>
            <p className="mt-2 text-sm leading-6 text-nutriplan-muted">
              Presupuesto diario guardado en tu perfil.
            </p>
            <Link
              className="mt-6 inline-flex min-h-11 items-center rounded-xl border border-nutriplan-border px-4 text-sm font-bold text-nutriplan-primary hover:border-nutriplan-secondary"
              to="/perfil"
            >
              Ver mi perfil
            </Link>
          </section>
        </div>

        <h2 className="mt-10 text-2xl font-bold leading-tight text-nutriplan-heading">
          Accesos rápidos
        </h2>
        <div className="mt-4 grid max-w-5xl gap-3 sm:grid-cols-3">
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
      </div>
    </section>
  )
}

type DashboardMealCardProps = {
  meal: ApiMenuMeal
}

function DashboardMealCard({ meal }: DashboardMealCardProps) {
  const assigned = meal.estado === 'Asignada'

  return (
    <article className="rounded-xl bg-white/10 p-4">
      <p className="text-xs font-semibold uppercase tracking-[0.1em] text-white/65">
        {meal.tipoComida}
      </p>
      <h3 className="mt-2 text-base font-bold text-white">
        {assigned ? meal.recetaNombre : 'Sin receta asignada'}
      </h3>
      <p className="mt-2 text-sm text-white/70">
        {assigned && meal.tiempoPreparacionMinutos
          ? `${meal.tiempoPreparacionMinutos} min de preparación`
          : meal.motivoNoAsignacion || 'Estado registrado en tu menú'}
      </p>
    </article>
  )
}

function getLocalDate() {
  const date = new Date()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${date.getFullYear()}-${month}-${day}`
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
