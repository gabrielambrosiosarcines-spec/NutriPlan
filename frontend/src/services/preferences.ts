import { api } from './api'
import type {
  ApiFood,
  ApiFoodPreference,
  ApiExcludedFood,
  ApiPreference,
} from '../types'

export async function getPreferenceOptions() {
  const response = await api.get<ApiPreference[]>('/api/preferencias/disponibles')
  return response.data
}

export async function getUserPreferences() {
  const response = await api.get<ApiPreference[]>('/api/preferencias')
  return response.data
}

export async function addUserPreference(preferenceId: number) {
  await api.post('/api/preferencias', {
    preferenciaAlimentariaId: preferenceId,
  })
}

export async function removeUserPreference(preferenceId: number) {
  await api.delete(`/api/preferencias/${preferenceId}`)
}

export async function getFoodPreferenceOptions() {
  const response = await api.get<ApiFoodPreference[]>(
    '/api/preferencias-alimentos/disponibles',
  )
  return response.data
}

export async function getUserFoodPreferences() {
  const response = await api.get<ApiFoodPreference[]>('/api/preferencias-alimentos')
  return response.data
}

export async function addUserFoodPreference(preferenceId: number) {
  await api.post('/api/preferencias-alimentos', {
    preferenciaAlimentoId: preferenceId,
  })
}

export async function removeUserFoodPreference(preferenceId: number) {
  await api.delete(`/api/preferencias-alimentos/${preferenceId}`)
}

export async function getFoods() {
  const response = await api.get<ApiFood[]>('/api/alimentos')
  return response.data
}

export async function getExcludedFoods() {
  const response = await api.get<ApiExcludedFood[]>('/api/alimentos-excluidos')
  return response.data
}

export async function addExcludedFood(foodId: number) {
  await api.post('/api/alimentos-excluidos', {
    alimentoId: foodId,
  })
}

export async function removeExcludedFood(foodId: number) {
  await api.delete(`/api/alimentos-excluidos/${foodId}`)
}
