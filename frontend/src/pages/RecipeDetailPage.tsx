import axios from 'axios'
import { useEffect, useState } from 'react'
import type { ReactNode } from 'react'
import { Link, useParams } from 'react-router-dom'
import backIcon from '../assets/figma/back.svg'
import breakfastImage from '../assets/figma/recipe-breakfast.png'
import chickenImage from '../assets/figma/recipe-chicken.png'
import clockIcon from '../assets/figma/recipe-clock.svg'
import saladImage from '../assets/figma/recipe-salad.png'
import { getApiErrorMessage } from '../services/auth'
import { getRecipeById } from '../services/recipes'
import type { ApiRecipeDetail } from '../types'

const recipeImages: Record<ApiRecipeDetail['tipoComida'], string> = {
  Desayuno: breakfastImage,
  Almuerzo: chickenImage,
  Cena: saladImage,
  Merienda: breakfastImage,
}

export function RecipeDetailPage() {
  const { recipeId } = useParams()
  const [recipe, setRecipe] = useState<ApiRecipeDetail | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [errorMessage, setErrorMessage] = useState('')

  useEffect(() => {
    let isMounted = true
    const id = Number(recipeId)

    async function loadRecipe() {
      if (!Number.isInteger(id) || id < 1) {
        setErrorMessage('La receta solicitada no es válida.')
        setIsLoading(false)
        return
      }

      setIsLoading(true)
      setErrorMessage('')

      try {
        const result = await getRecipeById(id)

        if (isMounted) {
          setRecipe(result)
        }
      } catch (error) {
        if (isMounted) {
          setErrorMessage(
            axios.isAxiosError(error) && error.response?.status === 404
              ? 'No encontramos esta receta.'
              : getApiErrorMessage(
                  error,
                  'No pudimos cargar el detalle de la receta.',
                ),
          )
        }
      } finally {
        if (isMounted) {
          setIsLoading(false)
        }
      }
    }

    void loadRecipe()

    return () => {
      isMounted = false
    }
  }, [recipeId])

  if (isLoading) {
    return <RecipeDetailState message="Cargando el detalle de la receta…" />
  }

  if (!recipe) {
    return (
      <RecipeDetailState
        action={
          <Link className="auth-primary-button mx-auto max-w-sm" to="/recetas">
            Volver a recetas
          </Link>
        }
        message={errorMessage || 'No encontramos esta receta.'}
      />
    )
  }

  const preparationSteps = recipe.instrucciones
    .split(/\r?\n+/)
    .map((step) => step.trim())
    .filter(Boolean)
    .map((step) => step.replace(/^\d+[.)]\s*/, ''))

  return (
    <section className="min-h-screen bg-nutriplan-background px-4 pb-10 pt-6 sm:px-8 sm:pt-8 lg:px-10 lg:pb-12 lg:pt-10">
      <div className="mx-auto max-w-7xl">
        <Link
          aria-label="Volver a recetas"
          className="inline-flex size-10 items-center justify-center rounded-full border border-nutriplan-border bg-white"
          to="/recetas"
        >
          <img alt="" className="size-5" src={backIcon} />
        </Link>

        <div className="mt-5 grid gap-5 lg:grid-cols-[minmax(0,1.05fr)_minmax(360px,0.95fr)]">
          <div className="space-y-5">
            <div className="relative aspect-[16/10] overflow-hidden rounded-2xl bg-nutriplan-selected-soft shadow-[0_8px_24px_rgba(0,80,55,0.10)]">
              <img
                alt=""
                className="size-full object-cover"
                src={recipeImages[recipe.tipoComida]}
              />
            </div>

            <section className="rounded-2xl border border-nutriplan-border bg-white p-6 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
              <div className="flex items-center justify-between gap-4">
                <h2 className="text-xl font-bold text-nutriplan-heading">
                  Así lo preparas
                </h2>
                <span className="rounded-full bg-nutriplan-selected-soft px-3 py-1 text-xs font-bold text-nutriplan-primary">
                  {preparationSteps.length} {preparationSteps.length === 1 ? 'paso' : 'pasos'}
                </span>
              </div>
              {preparationSteps.length > 0 ? (
                <ol className="mt-5 space-y-4">
                  {preparationSteps.map((step, index) => (
                    <li className="flex items-start gap-3" key={`${step}-${index}`}>
                      <span className="grid size-7 shrink-0 place-items-center rounded-full bg-nutriplan-primary text-xs font-bold text-white">
                        {index + 1}
                      </span>
                      <p className="pt-1 text-sm leading-7 text-nutriplan-muted">{step}</p>
                    </li>
                  ))}
                </ol>
              ) : (
                <p className="mt-5 text-sm leading-7 text-nutriplan-muted">
                  Esta receta no tiene instrucciones registradas.
                </p>
              )}
            </section>
          </div>

          <div className="space-y-5">
            <section>
              <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
                Detalle de receta
              </p>
              <h1 className="mt-1 text-2xl font-bold leading-tight text-nutriplan-heading lg:text-3xl">
                {recipe.nombre}
              </h1>
              <p className="mt-3 text-base leading-6 text-nutriplan-muted">
                {recipe.descripcion}
              </p>
              <div className="mt-4 grid grid-cols-2 gap-3 sm:grid-cols-3">
                <RecipeFact
                  icon={clockIcon}
                  label="Preparación"
                  value={
                    recipe.tiempoPreparacionMinutos === null
                      ? 'Pendiente'
                      : `${recipe.tiempoPreparacionMinutos} min`
                  }
                />
                <RecipeFact label="Categoría" value={recipe.tipoComida} />
                <RecipeFact label="Porciones" value={String(recipe.porciones)} />
              </div>
            </section>

            <section className="rounded-2xl border border-nutriplan-border bg-white p-6 shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
              <h2 className="text-xl font-bold text-nutriplan-heading">Ingredientes</h2>
              {recipe.ingredientes.length > 0 ? (
                <ul className="mt-5 divide-y divide-[#e6ece5]">
                  {recipe.ingredientes.map((ingredient) => (
                    <li
                      className="flex items-center justify-between gap-4 py-3 text-sm"
                      key={ingredient.alimentoId}
                    >
                      <span className="font-medium text-nutriplan-heading">
                        {ingredient.alimentoNombre}
                      </span>
                      <span className="shrink-0 text-right text-nutriplan-muted">
                        {ingredient.cantidad} {ingredient.unidadMedida}
                      </span>
                    </li>
                  ))}
                </ul>
              ) : (
                <p className="mt-5 text-sm text-nutriplan-muted">
                  Esta receta no tiene ingredientes registrados.
                </p>
              )}
            </section>
          </div>
        </div>
      </div>
    </section>
  )
}

type RecipeFactProps = {
  icon?: string
  label: string
  value: string
}

function RecipeFact({ icon, label, value }: RecipeFactProps) {
  return (
    <div className="rounded-xl border border-nutriplan-border bg-white p-3">
      <span className="flex items-center gap-1 text-xs text-nutriplan-muted">
        {icon && <img alt="" className="size-4" src={icon} />}
        {label}
      </span>
      <strong className="mt-2 block text-sm text-nutriplan-heading">{value}</strong>
    </div>
  )
}

type RecipeDetailStateProps = {
  action?: ReactNode
  message: string
}

function RecipeDetailState({ action, message }: RecipeDetailStateProps) {
  return (
    <section className="grid min-h-screen place-items-center bg-nutriplan-surface px-6 py-12 text-center">
      <div className="max-w-md">
        <div className="mx-auto grid size-14 place-items-center rounded-full bg-nutriplan-selected-soft text-2xl text-nutriplan-primary">
          !
        </div>
        <p className="mt-5 text-base leading-7 text-nutriplan-muted">{message}</p>
        {action && <div className="mt-6">{action}</div>}
      </div>
    </section>
  )
}
