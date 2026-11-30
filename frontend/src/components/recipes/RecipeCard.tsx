import { Link } from 'react-router-dom'
import breakfastImage from '../../assets/figma/recipe-breakfast.png'
import chickenImage from '../../assets/figma/recipe-chicken.png'
import clockIcon from '../../assets/figma/recipe-clock.svg'
import saladImage from '../../assets/figma/recipe-salad.png'
import type { ApiRecipe } from '../../types'

const recipeImages: Record<ApiRecipe['tipoComida'], string> = {
  Desayuno: breakfastImage,
  Almuerzo: chickenImage,
  Cena: saladImage,
  Merienda: breakfastImage,
}

type RecipeCardProps = {
  recipe: ApiRecipe
}

export function RecipeCard({ recipe }: RecipeCardProps) {
  return (
    <article className="flex min-h-[150px] gap-4 rounded-2xl border border-nutriplan-border bg-white p-4 shadow-[0_4px_14px_rgba(0,41,20,0.04)]">
      <div className="size-20 shrink-0 overflow-hidden rounded-xl bg-nutriplan-selected-soft sm:size-24">
        <img
          alt=""
          className="size-full object-cover"
          src={recipeImages[recipe.tipoComida]}
        />
      </div>
      <div className="min-w-0 flex-1">
        <div className="flex flex-wrap items-start justify-between gap-2">
          <div>
            <span className="text-xs font-semibold uppercase tracking-[0.1em] text-nutriplan-secondary">
              {recipe.tipoComida}
            </span>
            <h2 className="mt-1 text-lg font-bold leading-tight text-nutriplan-heading">
              {recipe.nombre}
            </h2>
          </div>
          <span className="rounded-full bg-[#f1f5ef] px-2.5 py-1 text-xs font-semibold text-nutriplan-muted">
            {recipe.costoEstimado === null
              ? 'Costo pendiente'
              : `S/ ${recipe.costoEstimado.toFixed(2)}`}
          </span>
        </div>
        <p className="mt-2 line-clamp-2 text-sm leading-5 text-nutriplan-muted">
          {recipe.descripcion}
        </p>
        <div className="mt-3 flex flex-wrap items-center gap-3 text-xs text-nutriplan-muted">
          <span className="inline-flex items-center gap-1 rounded-full bg-[#f1f5ef] px-2.5 py-1">
            <img alt="" className="size-3.5" src={clockIcon} />
            {recipe.tiempoPreparacionMinutos === null
              ? 'Tiempo pendiente'
              : `${recipe.tiempoPreparacionMinutos} min`}
          </span>
          <span>{recipe.porciones} porciones</span>
          <Link
            className="ml-auto font-bold text-nutriplan-primary hover:underline"
            to={`/recetas/${recipe.id}`}
          >
            Ver receta →
          </Link>
        </div>
      </div>
    </article>
  )
}
