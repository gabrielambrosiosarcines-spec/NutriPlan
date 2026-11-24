import { api } from './api'
import type { ApiShoppingList, ApiShoppingItem } from '../types'

export async function getShoppingList(menuId: number) {
  const response = await api.get<ApiShoppingList>(
    `/api/menus-semanales/${menuId}/lista-compras`,
  )
  return response.data
}

export async function generateShoppingList(menuId: number) {
  const response = await api.post<ApiShoppingList>(
    `/api/menus-semanales/${menuId}/lista-compras`,
  )
  return response.data
}

export async function updateShoppingItem(
  listId: number,
  itemId: number,
  comprado: boolean,
) {
  const response = await api.patch<ApiShoppingItem>(
    `/api/listas-compras/${listId}/items/${itemId}`,
    { comprado },
  )
  return response.data
}
