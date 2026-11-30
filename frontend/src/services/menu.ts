import { api } from './api'
import type { ApiCurrentMenu, ApiMenuMeal } from '../types'

export async function getCurrentMenu() {
  const response = await api.get<ApiCurrentMenu>('/api/menus-semanales/actual')
  return response.data
}

export async function getMenuById(menuId: number) {
  const response = await api.get<ApiCurrentMenu>(
    `/api/menus-semanales/${menuId}`,
  )
  return response.data
}

export async function generateWeeklyMenu() {
  const response = await api.post<ApiCurrentMenu>('/api/menus-semanales', {})
  return response.data
}

export async function regenerateMenuMeal(menuId: number, mealId: number) {
  const response = await api.post<ApiMenuMeal>(
    `/api/menus-semanales/${menuId}/comidas/${mealId}/regenerar`,
  )
  return response.data
}
