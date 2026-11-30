import axios from 'axios'
import { api } from './api'
import type {
  ApiErrorResponse,
  ChangePasswordRequest,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
} from '../types'

export async function loginUser(request: LoginRequest) {
  const response = await api.post<LoginResponse>('/api/auth/login', request)
  return response.data
}

export async function registerUser(request: RegisterRequest) {
  await api.post('/api/auth/register', {
    email: request.email,
    password: request.password,
    nombre: request.name,
  })
}

export async function changePassword(request: ChangePasswordRequest) {
  await api.post('/api/auth/cambiar-contrasena', request)
}

export function startGoogleLogin(returnUrl: '/login' | '/registro') {
  const apiUrl = import.meta.env.VITE_API_URL

  if (!apiUrl) {
    throw new Error('La URL de la API no está configurada.')
  }

  const normalizedApiUrl = apiUrl.replace(/\/$/, '')
  const encodedReturnUrl = encodeURIComponent(returnUrl)

  window.location.assign(
    `${normalizedApiUrl}/api/auth/google?returnUrl=${encodedReturnUrl}`,
  )
}

export function consumeGoogleAuthCallback():
  | { response: LoginResponse }
  | { error: string }
  | null {
  const hash = window.location.hash

  if (!hash.startsWith('#google_')) {
    return null
  }

  const parameters = new URLSearchParams(hash.slice(1))
  window.history.replaceState(
    {},
    document.title,
    `${window.location.pathname}${window.location.search}`,
  )

  const error = parameters.get('google_error')

  if (error) {
    return { error }
  }

  const token = parameters.get('google_token')
  const expiresAt = parameters.get('google_expires')
  const userId = parameters.get('google_user_id')
  const email = parameters.get('google_email')

  if (!token || !expiresAt || !userId || !email) {
    return {
      error: 'No recibimos una respuesta válida de Google.',
    }
  }

  return {
    response: {
      expiraEnUtc: expiresAt,
      token,
      usuario: {
        email,
        id: userId,
      },
    },
  }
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
