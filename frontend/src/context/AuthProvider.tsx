import { useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import {
  clearStoredSession,
  getStoredSession,
  saveStoredSession,
} from '../services/session'
import { loginUser, registerUser } from '../services/auth'
import type {
  AuthContextValue,
  AuthSession,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
} from '../types'
import { AuthContext } from './AuthContext'

type AuthProviderProps = {
  children: ReactNode
}

export function AuthProvider({ children }: AuthProviderProps) {
  const [session, setSession] = useState<AuthSession | null>(() => getStoredSession())

  useEffect(() => {
    function handleUnauthorized() {
      clearStoredSession()
      setSession(null)
    }

    function handleStorage(event: StorageEvent) {
      if (event.key === 'nutriplan.session') {
        setSession(getStoredSession())
      }
    }

    window.addEventListener('nutriplan:unauthorized', handleUnauthorized)
    window.addEventListener('storage', handleStorage)

    return () => {
      window.removeEventListener('nutriplan:unauthorized', handleUnauthorized)
      window.removeEventListener('storage', handleStorage)
    }
  }, [])

  async function login(request: LoginRequest) {
    const response = await loginUser(request)
    loginWithResponse(response)
  }

  async function register(request: RegisterRequest) {
    await registerUser(request)
    await login({
      email: request.email,
      password: request.password,
    })
  }

  function logout() {
    clearStoredSession()
    setSession(null)
  }

  function loginWithResponse(response: LoginResponse) {
    const nextSession = {
      token: response.token,
      expiresAt: response.expiraEnUtc,
      user: response.usuario,
    }

    saveStoredSession(nextSession)
    setSession(nextSession)
  }

  const value = useMemo<AuthContextValue>(
    () => ({
      isAuthenticated: session !== null,
      login,
      loginWithResponse,
      logout,
      register,
      session,
    }),
    [session],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
