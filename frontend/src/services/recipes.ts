import { api } from './api'
import type { ApiRecipe, ApiRecipeDetail } from '../types'

export type RecipeFilters = {
  busqueda?: string
  tipoComida?: ApiRecipe['tipoComida']
  tiempoMaximoMinutos?: number
  costoMaximo?: number
}

export async function getRecipes(
  filters: RecipeFilters = {},
  signal?: AbortSignal,
) {
  const response = await api.get<ApiRecipe[]>('/api/recetas', {
    params: {
      Busqueda: filters.busqueda || undefined,
      TipoComida: filters.tipoComida || undefined,
      TiempoMaximoMinutos: filters.tiempoMaximoMinutos || undefined,
      CostoMaximo: filters.costoMaximo || undefined,
    },
    signal,
  })
  return response.data
}

export async function getRecipeById(recipeId: number) {
  const response = await api.get<ApiRecipeDetail>(`/api/recetas/${recipeId}`)
  return response.data
}
