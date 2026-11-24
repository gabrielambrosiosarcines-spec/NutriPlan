import axios from 'axios'
import { clearStoredSession, getStoredSession } from './session'

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
})

api.interceptors.request.use((config) => {
  const session = getStoredSession()

  if (session) {
    config.headers.Authorization = `Bearer ${session.token}`
  }

  return config
})

api.interceptors.response.use(
  (response) => response,
  (error: unknown) => {
    if (axios.isAxiosError(error) && error.response?.status === 401) {
      clearStoredSession()
      window.dispatchEvent(new Event('nutriplan:unauthorized'))
    }

    return Promise.reject(error)
  },
)
