import axios from 'axios'
import { useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import cartIcon from '../assets/figma/quick-cart.svg'
import { WeeklyMealCard } from '../components/weekly-menu/WeeklyMealCard'
import { WeekDaySelector } from '../components/weekly-menu/WeekDaySelector'
import { getApiErrorMessage } from '../services/auth'
import {
  generateWeeklyMenu,
  getCurrentMenu,
  regenerateMenuMeal,
} from '../services/menu'
import type { ApiCurrentMenu } from '../types'

export function WeeklyMenuPage() {
  const [menu, setMenu] = useState<ApiCurrentMenu | null>(null)
  const [selectedDate, setSelectedDate] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isGenerating, setIsGenerating] = useState(false)
  const [regeneratingMealId, setRegeneratingMealId] = useState<number | null>(null)
  const [errorMessage, setErrorMessage] = useState('')

  useEffect(() => {
    let isMounted = true

    async function loadMenu() {
      setIsLoading(true)
      setErrorMessage('')

      try {
        const currentMenu = await getCurrentMenu()

        if (isMounted) {
          setMenu(currentMenu)
          setSelectedDate(currentMenu.dias[0]?.fecha ?? '')
        }
      } catch (error) {
        if (
          isMounted &&
          !(axios.isAxiosError(error) && error.response?.status === 404)
        ) {
          setErrorMessage(
            getApiErrorMessage(
              error,
              'No pudimos cargar tu menú semanal.',
            ),
          )
        }
      } finally {
        if (isMounted) {
          setIsLoading(false)
        }
      }
    }

    void loadMenu()

    return () => {
      isMounted = false
    }
  }, [])

  const selectedDay = useMemo(
    () =>
      menu?.dias.find((day) => day.fecha === selectedDate) ??
      menu?.dias[0] ??
      null,
    [menu, selectedDate],
  )

  function moveDay(direction: -1 | 1) {
    if (!menu || menu.dias.length === 0) {
      return
    }

    const currentIndex = menu.dias.findIndex((day) => day.fecha === selectedDay?.fecha)
    const nextIndex =
      (currentIndex + direction + menu.dias.length) % menu.dias.length
    setSelectedDate(menu.dias[nextIndex].fecha)
  }

  async function handleGenerate() {
    setIsGenerating(true)
    setErrorMessage('')

    try {
      const generatedMenu = await generateWeeklyMenu()
      setMenu(generatedMenu)
      setSelectedDate(generatedMenu.dias[0]?.fecha ?? '')
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos generar el menú. Revisa tus preferencias e inténtalo nuevamente.',
        ),
      )
    } finally {
      setIsGenerating(false)
    }
  }

  async function handleRegenerate(mealId: number) {
    if (!menu) {
      return
    }

    setRegeneratingMealId(mealId)
    setErrorMessage('')

    try {
      await regenerateMenuMeal(menu.id, mealId)
      const updatedMenu = await getCurrentMenu()
      setMenu(updatedMenu)
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos regenerar esta comida. Inténtalo nuevamente.',
        ),
      )
    } finally {
      setRegeneratingMealId(null)
    }
  }

  if (isLoading) {
    return <MenuState message="Cargando tu menú semanal…" />
  }

  return (
    <section className="min-h-screen bg-nutriplan-surface px-5 pb-12 pt-8 sm:px-8 lg:px-12 lg:pt-10">
      <div className="mx-auto max-w-6xl">
        <div className="flex flex-wrap items-start justify-between gap-5">
          <div>
            <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
              Planificación
            </p>
            <h1 className="mt-3 text-3xl font-bold leading-tight text-nutriplan-heading lg:text-4xl">
              Mi menú semanal
            </h1>
            <p className="mt-3 text-base leading-7 text-nutriplan-muted">
              Organiza tus comidas de manera sencilla y flexible.
            </p>
          </div>
          {menu && (
            <div className="rounded-xl border border-nutriplan-border bg-white px-4 py-3 text-sm text-nutriplan-muted">
              <span className="font-semibold text-nutriplan-heading">
                {formatDateRange(menu.fechaInicio, menu.fechaFin)}
              </span>
              <span className="mx-2">·</span>
              <span>{menu.estado}</span>
            </div>
          )}
        </div>

        {errorMessage && (
          <div
            aria-live="polite"
            className="mt-6 rounded-xl border border-[#e7b6b6] bg-[#fff4f4] px-4 py-3 text-sm text-[#a32929]"
          >
            {errorMessage}
          </div>
        )}

        {!menu ? (
          <section className="mt-10 max-w-2xl rounded-2xl border border-dashed border-nutriplan-border bg-white p-8 text-center">
            <div className="mx-auto grid size-16 place-items-center rounded-full bg-nutriplan-selected-soft text-3xl">
              🥗
            </div>
            <h2 className="mt-5 text-2xl font-bold text-nutriplan-heading">
              Aún no tienes un menú semanal
            </h2>
            <p className="mx-auto mt-3 max-w-lg text-sm leading-6 text-nutriplan-muted">
              Genera un menú usando tus preferencias, alimentos excluidos y presupuesto diario.
            </p>
            <button
              className="auth-primary-button mx-auto mt-6 max-w-sm"
              disabled={isGenerating}
              onClick={() => void handleGenerate()}
              type="button"
            >
              {isGenerating ? 'Generando menú…' : 'Generar mi menú'}
            </button>
            <Link
              className="mt-4 inline-block text-sm font-semibold text-nutriplan-primary hover:underline"
              to="/preferencias"
            >
              Revisar mis preferencias
            </Link>
          </section>
        ) : (
          <>
            {menu.advertencias.length > 0 && (
              <div className="mt-7 rounded-xl border border-[#ecd5a9] bg-[#fff9eb] px-4 py-3 text-sm leading-6 text-[#7b5a22]">
                {menu.advertencias.map((warning) => (
                  <p key={warning}>{warning}</p>
                ))}
              </div>
            )}

            <div className="mt-8">
              <WeekDaySelector
                days={menu.dias}
                onMove={moveDay}
                onSelectDay={setSelectedDate}
                selectedDay={selectedDay?.fecha ?? ''}
              />
            </div>

            {selectedDay ? (
              <section className="mt-6">
                <div className="flex flex-wrap items-end justify-between gap-3">
                  <div>
                    <h2 className="text-2xl font-bold text-nutriplan-heading">
                      {formatLongDate(selectedDay.fecha)}
                    </h2>
                    <p className="mt-1 text-sm text-nutriplan-muted">
                      {selectedDay.comidas.length} comida
                      {selectedDay.comidas.length === 1 ? '' : 's'} registradas
                    </p>
                  </div>
                  <span className="text-sm font-semibold text-nutriplan-secondary">
                    Costo del día: S/ {selectedDay.costoTotalDia.toFixed(2)}
                  </span>
                </div>

                <div className="mt-5 grid max-w-5xl gap-4 lg:grid-cols-2">
                  {selectedDay.comidas.map((meal) => (
                    <WeeklyMealCard
                      isRegenerating={regeneratingMealId === meal.id}
                      key={meal.id}
                      meal={meal}
                      onRegenerate={() => void handleRegenerate(meal.id)}
                    />
                  ))}
                </div>

                {selectedDay.comidas.length === 0 && (
                  <p className="mt-5 rounded-xl border border-dashed border-nutriplan-border bg-white px-4 py-6 text-center text-sm text-nutriplan-muted">
                    Este día no tiene comidas registradas.
                  </p>
                )}
              </section>
            ) : (
              <p className="mt-6 rounded-xl border border-dashed border-nutriplan-border bg-white px-4 py-6 text-center text-sm text-nutriplan-muted">
                El menú no contiene días disponibles.
              </p>
            )}

            <Link
              className="mt-8 flex min-h-12 max-w-5xl items-center justify-center gap-2 rounded-xl bg-nutriplan-selected px-4 text-sm font-bold text-nutriplan-primary hover:bg-[#b9e200]"
              to="/lista-compras"
            >
              <img alt="" className="size-6" src={cartIcon} />
              Lista de ingredientes del menú
              <span aria-hidden="true" className="ml-auto text-xl">→</span>
            </Link>
          </>
        )}
      </div>
    </section>
  )
}

function formatDateRange(start: string, end: string) {
  return `${formatShortDate(start)} – ${formatShortDate(end)}`
}

function formatShortDate(date: string) {
  return new Intl.DateTimeFormat('es-PE', {
    day: 'numeric',
    month: 'short',
    timeZone: 'UTC',
  })
    .format(new Date(`${date}T12:00:00Z`))
    .replace('.', '')
}

function formatLongDate(date: string) {
  const formatted = new Intl.DateTimeFormat('es-PE', {
    day: 'numeric',
    month: 'long',
    weekday: 'long',
    timeZone: 'UTC',
  }).format(new Date(`${date}T12:00:00Z`))

  return formatted.charAt(0).toUpperCase() + formatted.slice(1)
}

type MenuStateProps = {
  message: string
}

function MenuState({ message }: MenuStateProps) {
  return (
    <section className="grid min-h-screen place-items-center bg-nutriplan-surface px-6 py-12 text-center">
      <div className="max-w-md">
        <div className="mx-auto grid size-14 place-items-center rounded-full bg-nutriplan-selected-soft text-2xl text-nutriplan-primary">
          …
        </div>
        <p className="mt-5 text-base leading-7 text-nutriplan-muted">{message}</p>
      </div>
    </section>
  )
}
