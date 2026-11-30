import { Link } from 'react-router-dom'
import breakfastImage from '../../assets/figma/recipe-breakfast.png'
import chickenImage from '../../assets/figma/recipe-chicken.png'
import clockIcon from '../../assets/figma/recipe-clock.svg'
import saladImage from '../../assets/figma/recipe-salad.png'
import type { ApiMenuMeal } from '../../types'

const mealImages: Record<ApiMenuMeal['tipoComida'], string> = {
  Desayuno: breakfastImage,
  Almuerzo: chickenImage,
  Cena: saladImage,
  Merienda: breakfastImage,
}

type WeeklyMealCardProps = {
  meal: ApiMenuMeal
  isRegenerating: boolean
  onRegenerate: () => void
}

export function WeeklyMealCard({
  meal,
  isRegenerating,
  onRegenerate,
}: WeeklyMealCardProps) {
  const assigned =
    meal.estado === 'Asignada' &&
    meal.recetaId !== null &&
    meal.recetaNombre !== null

  return (
    <article className="rounded-2xl border border-nutriplan-border bg-white p-4 shadow-[0_6px_20px_rgba(0,80,55,0.05)] sm:p-5">
      <div className="flex items-center gap-4">
        <div className="size-20 shrink-0 overflow-hidden rounded-xl bg-nutriplan-selected-soft">
          <img
            alt=""
            className="size-full object-cover"
            src={mealImages[meal.tipoComida]}
          />
        </div>
        <div className="min-w-0 flex-1">
          <div className="flex flex-wrap items-center gap-2">
            <h2 className="text-base font-bold text-nutriplan-heading">
              {meal.tipoComida}
            </h2>
            {meal.fueRegenerada && (
              <span className="rounded-full bg-[#f1f5ef] px-2 py-1 text-[11px] font-semibold text-nutriplan-secondary">
                Regenerada
              </span>
            )}
          </div>
          {assigned ? (
            <Link
              className="mt-2 block break-words text-sm font-semibold text-nutriplan-primary hover:underline"
              to={`/recetas/${meal.recetaId}`}
            >
              {meal.recetaNombre}
            </Link>
          ) : (
            <p className="mt-2 text-sm font-semibold text-nutriplan-muted">
              Sin receta asignada
            </p>
          )}
          <div className="mt-3 flex flex-wrap gap-2 text-xs text-nutriplan-muted">
            {meal.tiempoPreparacionMinutos !== null && (
              <span className="inline-flex items-center gap-1 rounded-full bg-[#f1f5ef] px-2.5 py-1">
                <img alt="" className="size-3.5" src={clockIcon} />
                {meal.tiempoPreparacionMinutos} min
              </span>
            )}
            {meal.costoPorPorcion !== null && (
              <span className="rounded-full bg-nutriplan-selected-soft px-2.5 py-1">
                S/ {meal.costoPorPorcion.toFixed(2)} por porción
              </span>
            )}
          </div>
          {!assigned && meal.motivoNoAsignacion && (
            <p className="mt-3 text-xs leading-5 text-[#9a5a1d]">
              {formatMealReason(meal.motivoNoAsignacion)}
            </p>
          )}
        </div>
        <button
          className="min-h-10 shrink-0 rounded-lg border border-nutriplan-border px-3 text-xs font-bold text-nutriplan-primary hover:border-nutriplan-secondary disabled:cursor-wait disabled:opacity-50"
          disabled={isRegenerating}
          onClick={onRegenerate}
          type="button"
        >
          {isRegenerating ? '…' : 'Regenerar'}
        </button>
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
