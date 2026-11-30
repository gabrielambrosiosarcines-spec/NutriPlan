import { useEffect, useState } from 'react'
import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../context/useAuth'
import { getApiErrorMessage } from '../services/auth'
import { getProfile } from '../services/profile'

export function ProtectedRoute() {
  const { isAuthenticated } = useAuth()
  const location = useLocation()

  if (!isAuthenticated) {
    return <Navigate replace state={{ from: location }} to="/login" />
  }

  return <Outlet />
}

export function PublicOnlyRoute() {
  const { isAuthenticated } = useAuth()
  const location = useLocation()

  if (isAuthenticated) {
    return (
      <Navigate
        replace
        to={location.pathname === '/registro' ? '/configuracion-inicial' : '/dashboard'}
      />
    )
  }

  return <Outlet />
}

export function OnboardingRoute() {
  const { isAuthenticated } = useAuth()
  const location = useLocation()
  const access = useOnboardingAccess(isAuthenticated)

  if (!isAuthenticated) {
    return <Navigate replace state={{ from: location }} to="/login" />
  }

  if (access.status === 'loading') {
    return <RouteGuardState message="Comprobando tu configuración…" />
  }

  if (access.status === 'error') {
    return <RouteGuardState message={access.message} onRetry={access.retry} />
  }

  if (access.status === 'complete') {
    return <Navigate replace to="/dashboard" />
  }

  return <Outlet />
}

export function CompletedOnboardingRoute() {
  const { isAuthenticated } = useAuth()
  const location = useLocation()
  const access = useOnboardingAccess(isAuthenticated)

  if (!isAuthenticated) {
    return <Navigate replace state={{ from: location }} to="/login" />
  }

  if (access.status === 'loading') {
    return <RouteGuardState message="Comprobando tu configuración…" />
  }

  if (access.status === 'error') {
    return <RouteGuardState message={access.message} onRetry={access.retry} />
  }

  if (access.status === 'incomplete') {
    return <Navigate replace to="/configuracion-inicial" />
  }

  return <Outlet />
}

type OnboardingAccess =
  | {
      status: 'loading'
      message?: undefined
      retry: () => void
    }
  | {
      status: 'complete' | 'incomplete'
      message?: undefined
      retry: () => void
    }
  | {
      status: 'error'
      message: string
      retry: () => void
    }

function useOnboardingAccess(isAuthenticated: boolean): OnboardingAccess {
  const [status, setStatus] = useState<OnboardingAccess['status']>('loading')
  const [message, setMessage] = useState('')
  const [retryToken, setRetryToken] = useState(0)

  useEffect(() => {
    if (!isAuthenticated) {
      return
    }

    let isMounted = true

    void getProfile()
      .then((profile) => {
        if (isMounted) {
          setStatus(profile.onboardingCompletado ? 'complete' : 'incomplete')
        }
      })
      .catch((error: unknown) => {
        if (isMounted) {
          setStatus('error')
          setMessage(
            getApiErrorMessage(
              error,
              'No pudimos comprobar el estado de tu configuración.',
            ),
          )
        }
      })

    return () => {
      isMounted = false
    }
  }, [isAuthenticated, retryToken])

  return {
    message: status === 'error' ? message : undefined,
    retry: () => {
      setStatus('loading')
      setMessage('')
      setRetryToken((current) => current + 1)
    },
    status,
  } as OnboardingAccess
}

type RouteGuardStateProps = {
  message: string
  onRetry?: () => void
}

function RouteGuardState({ message, onRetry }: RouteGuardStateProps) {
  return (
    <main className="grid min-h-screen place-items-center bg-nutriplan-surface px-5">
      <div className="w-full max-w-md rounded-2xl border border-nutriplan-border bg-white p-6 text-center shadow-[0_6px_20px_rgba(0,80,55,0.05)]">
        <p className="text-sm leading-6 text-nutriplan-muted">{message}</p>
        {onRetry && (
          <button
            className="auth-primary-button mt-5"
            onClick={onRetry}
            type="button"
          >
            Intentar nuevamente
          </button>
        )}
      </div>
    </main>
  )
}
