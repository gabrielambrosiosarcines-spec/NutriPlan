import axios from 'axios'
import { useEffect, useState } from 'react'
import type { ReactNode } from 'react'
import { Link, useParams } from 'react-router-dom'
import backIcon from '../assets/figma/back.svg'
import clockIcon from '../assets/figma/recipe-clock.svg'
import forkIcon from '../assets/figma/fork.svg'
import { getApiErrorMessage } from '../services/auth'
import { getRecipeById } from '../services/recipes'
import type { ApiRecipeDetail } from '../types'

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

  return (
    <section className="min-h-screen bg-nutriplan-surface px-5 pb-12 pt-8 sm:px-8 lg:px-12 lg:pt-10">
      <div className="mx-auto max-w-5xl">
        <Link
          aria-label="Volver a recetas"
          className="inline-flex size-10 items-center justify-center rounded-full border border-nutriplan-border bg-white"
          to="/recetas"
        >
          <img alt="" className="size-5" src={backIcon} />
        </Link>

        <div className="mt-7 grid gap-6 lg:grid-cols-[minmax(260px,0.65fr)_minmax(420px,1.35fr)]">
          <div className="flex min-h-[260px] items-center justify-center rounded-2xl bg-nutriplan-primary p-8 text-center">
            <div>
              <div className="mx-auto grid size-24 place-items-center rounded-full bg-nutriplan-selected">
                <img alt="" className="size-14" src={forkIcon} />
              </div>
              <p className="mt-6 text-sm font-semibold uppercase tracking-[0.14em] text-white/70">
                {recipe.tipoComida}
              </p>
              <p className="mt-2 text-sm text-white/75">
                Información del catálogo NutriPlan
              </p>
            </div>
          </div>

          <div>
            <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
              Detalle de receta
            </p>
            <h1 className="mt-3 text-3xl font-bold leading-tight text-nutriplan-heading lg:text-4xl">
              {recipe.nombre}
            </h1>
            <p className="mt-4 text-base leading-7 text-nutriplan-muted">
              {recipe.descripcion}
            </p>
            <div className="mt-6 grid grid-cols-2 gap-3 sm:grid-cols-3">
              <RecipeFact
                icon={clockIcon}
                label="Preparación"
                value={`${recipe.tiempoPreparacionMinutos} min`}
              />
              <RecipeFact label="Porciones" value={String(recipe.porciones)} />
              <RecipeFact
                label="Costo estimado"
                value={`S/ ${recipe.costoEstimado.toFixed(2)}`}
              />
            </div>
          </div>
        </div>

        <div className="mt-8 grid gap-6 lg:grid-cols-2">
          <section className="rounded-2xl border border-nutriplan-border bg-white p-6 shadow-[0_4px_14px_rgba(0,41,20,0.04)]">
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

          <section className="rounded-2xl border border-nutriplan-border bg-white p-6 shadow-[0_4px_14px_rgba(0,41,20,0.04)]">
            <h2 className="text-xl font-bold text-nutriplan-heading">Preparación</h2>
            <p className="mt-5 whitespace-pre-line text-sm leading-7 text-nutriplan-muted">
              {recipe.instrucciones || 'Esta receta no tiene instrucciones registradas.'}
            </p>
          </section>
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
