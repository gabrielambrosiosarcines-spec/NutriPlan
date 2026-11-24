import { api } from './api'
import type { ApiProfile, UpdateProfileRequest } from '../types'

export async function getProfile() {
  const response = await api.get<ApiProfile>('/api/perfil')
  return response.data
}

export async function updateProfile(request: UpdateProfileRequest) {
  const response = await api.put<ApiProfile>('/api/perfil', request)
  return response.data
}
