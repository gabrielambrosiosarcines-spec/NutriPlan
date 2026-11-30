import { api } from './api'
import type { ApiProfile, UpdateProfileRequest } from '../types'

export const PROFILE_UPDATED_EVENT = 'nutriplan:profile-updated'

export async function getProfile() {
  const response = await api.get<ApiProfile>('/api/perfil')
  return response.data
}

export async function updateProfile(request: UpdateProfileRequest) {
  const response = await api.put<ApiProfile>('/api/perfil', request)
  return response.data
}

export async function completeOnboarding() {
  const response = await api.post<ApiProfile>('/api/perfil/onboarding-completado')
  return response.data
}

export async function getProfilePhoto() {
  const response = await api.get<Blob>('/api/perfil/foto', {
    responseType: 'blob',
  })
  return response.data
}

export async function uploadProfilePhoto(file: File) {
  const formData = new FormData()
  formData.append('foto', file)

  const response = await api.put<ApiProfile>('/api/perfil/foto', formData)
  return response.data
}

export async function deleteProfilePhoto() {
  const response = await api.delete<ApiProfile>('/api/perfil/foto')
  return response.data
}

export function notifyProfileUpdated(profile: ApiProfile) {
  window.dispatchEvent(
    new CustomEvent<ApiProfile>(PROFILE_UPDATED_EVENT, {
      detail: profile,
    }),
  )
}
