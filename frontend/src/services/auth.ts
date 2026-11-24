import axios from 'axios'
import { api } from './api'
import type { ApiErrorResponse, LoginRequest, LoginResponse, RegisterRequest } from '../types'

export async function loginUser(request: LoginRequest) {
  const response = await api.post<LoginResponse>('/api/auth/login', request)
  return response.data
}

export async function registerUser(request: RegisterRequest) {
  await api.post('/api/auth/register', {
    email: request.email,
    password: request.password,
    nombre: request.name,
    presupuestoDiario: request.dailyBudget,
  })
}

export function getApiErrorMessage(
  error: unknown,
  fallback = 'No pudimos completar la solicitud.',
) {
  if (!axios.isAxiosError<ApiErrorResponse>(error)) {
    return fallback
  }

  const response = error.response?.data
  const messages = Array.isArray(response?.errors)
    ? response.errors.filter(Boolean)
    : response?.errors
      ? Object.values(response.errors).flat().filter(Boolean)
      : []

  if (messages && messages.length > 0) {
    return messages.join(' ')
  }

  return response?.error ?? error.message ?? fallback
}
