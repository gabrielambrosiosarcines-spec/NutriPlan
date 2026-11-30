import { useEffect, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import backIcon from '../assets/figma/back.svg'
import { RecipeCard } from '../components/recipes/RecipeCard'
import { getApiErrorMessage } from '../services/auth'
import { getRecipes } from '../services/recipes'
import type { ApiRecipe } from '../types'

const recipeTypes: Array<ApiRecipe['tipoComida'] | ''> = [
  '',
  'Desayuno',
  'Almuerzo',
  'Cena',
  'Merienda',
]

export function RecipesPage() {
  const [recipes, setRecipes] = useState<ApiRecipe[]>([])
  const [query, setQuery] = useState('')
  const [selectedType, setSelectedType] = useState<ApiRecipe['tipoComida'] | ''>('')
  const [maxTime, setMaxTime] = useState('')
  const [maxCost, setMaxCost] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [errorMessage, setErrorMessage] = useState('')
  const latestRequestId = useRef(0)

  useEffect(() => {
    let isMounted = true
    const requestId = ++latestRequestId.current
    const controller = new AbortController()

    async function loadRecipes() {
      setIsLoading(true)
      setErrorMessage('')

      try {
        const result = await getRecipes({
          busqueda: query.trim() || undefined,
          tipoComida: selectedType || undefined,
          tiempoMaximoMinutos: maxTime ? Number(maxTime) : undefined,
          costoMaximo: maxCost ? Number(maxCost) : undefined,
        }, controller.signal)

        if (isMounted && requestId === latestRequestId.current) {
          setRecipes(result)
        }
      } catch (error) {
        if (
          isMounted &&
          requestId === latestRequestId.current &&
          !controller.signal.aborted
        ) {
          setErrorMessage(
            getApiErrorMessage(
              error,
              'No pudimos cargar las recetas. Inténtalo nuevamente.',
            ),
          )
        }
      } finally {
        if (isMounted && requestId === latestRequestId.current) {
          setIsLoading(false)
        }
      }
    }

    void loadRecipes()

    return () => {
      isMounted = false
      controller.abort()
    }
  }, [maxCost, maxTime, query, selectedType])

  return (
    <section className="min-h-screen overflow-hidden bg-nutriplan-surface px-5 pb-12 pt-8 sm:px-8 lg:px-12 lg:pt-10">
      <div className="mx-auto max-w-6xl">
        <Link
          aria-label="Volver al inicio"
          className="inline-flex size-10 items-center justify-center rounded-full border border-nutriplan-border bg-white"
          to="/"
        >
          <img alt="" className="size-5" src={backIcon} />
        </Link>

        <div className="mt-6">
          <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
            Catálogo
          </p>
          <h1 className="mt-3 text-3xl font-bold leading-tight text-nutriplan-heading lg:text-4xl">
            Explorar recetas
          </h1>
          <p className="mt-3 max-w-2xl text-base leading-7 text-nutriplan-muted">
            Encuentra opciones usando los datos disponibles en el catálogo de NutriPlan.
          </p>
        </div>

        <div className="mt-8 grid gap-3 rounded-2xl border border-nutriplan-border bg-white p-4 shadow-[0_4px_14px_rgba(0,41,20,0.04)] md:grid-cols-[minmax(240px,1fr)_180px_160px_160px]">
          <label className="block">
            <span className="sr-only">Buscar receta</span>
            <input
              className="auth-input"
              onChange={(event) => setQuery(event.target.value)}
              placeholder="Buscar por nombre o descripción"
              type="search"
              value={query}
            />
          </label>
          <label className="block">
            <span className="sr-only">Tipo de comida</span>
            <select
              className="auth-input"
              onChange={(event) =>
                setSelectedType(event.target.value as ApiRecipe['tipoComida'] | '')
              }
              value={selectedType}
            >
              <option value="">Todos los tipos</option>
              {recipeTypes.slice(1).map((type) => (
                <option key={type} value={type}>
                  {type}
                </option>
              ))}
            </select>
          </label>
          <label className="block">
            <span className="sr-only">Tiempo máximo</span>
            <input
              className="auth-input"
              min="1"
              onChange={(event) => setMaxTime(event.target.value)}
              placeholder="Máx. minutos"
              type="number"
              value={maxTime}
            />
          </label>
          <label className="block">
            <span className="sr-only">Costo máximo</span>
            <input
              className="auth-input"
              min="0"
              onChange={(event) => setMaxCost(event.target.value)}
              placeholder="Costo máximo"
              step="0.01"
              type="number"
              value={maxCost}
            />
          </label>
        </div>

        <div className="mt-5 flex flex-wrap gap-2">
          {recipeTypes.map((type) => (
            <button
              className={[
                'min-h-10 rounded-full border px-4 text-sm font-semibold transition-colors',
                selectedType === type
                  ? 'border-nutriplan-primary bg-nutriplan-primary text-white'
                  : 'border-nutriplan-border bg-white text-nutriplan-heading hover:border-nutriplan-secondary',
              ].join(' ')}
              key={type || 'all'}
              onClick={() => setSelectedType(type)}
              type="button"
            >
              {type || 'Todas'}
            </button>
          ))}
        </div>

        {errorMessage && (
          <div
            aria-live="polite"
            className="mt-6 rounded-xl border border-[#e7b6b6] bg-[#fff4f4] px-4 py-3 text-sm text-[#a32929]"
          >
            {errorMessage}
          </div>
        )}

        {isLoading ? (
          <RecipesState message="Cargando recetas…" />
        ) : recipes.length > 0 ? (
          <div className="mt-7 grid max-w-6xl gap-4 xl:grid-cols-2">
            {recipes.map((recipe) => (
              <RecipeCard key={recipe.id} recipe={recipe} />
            ))}
          </div>
        ) : (
          <RecipesState message="No encontramos recetas con esos criterios." />
        )}
      </div>
    </section>
  )
}

type RecipesStateProps = {
  message: string
}

function RecipesState({ message }: RecipesStateProps) {
  return (
    <div className="mt-8 rounded-2xl border border-dashed border-nutriplan-border bg-white px-5 py-10 text-center text-sm text-nutriplan-muted">
      {message}
    </div>
  )
}
