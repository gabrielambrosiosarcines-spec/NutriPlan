import { useEffect, useState } from 'react'
import { Outlet } from 'react-router-dom'
import { DashboardHeader } from '../components/DashboardHeader'
import { Sidebar } from '../components/Sidebar'
import { getProfile, PROFILE_UPDATED_EVENT } from '../services/profile'
import type { ApiProfile } from '../types'

export function DashboardLayout() {
  const [profile, setProfile] = useState<ApiProfile | null>(null)

  useEffect(() => {
    let isMounted = true

    void getProfile()
      .then((currentProfile) => {
        if (isMounted) {
          setProfile(currentProfile)
        }
      })
      .catch(() => {
        // La navegación sigue disponible aunque el perfil no pueda cargarse.
      })

    function handleProfileUpdated(event: Event) {
      const profileEvent = event as CustomEvent<ApiProfile>
      if (profileEvent.detail) {
        setProfile(profileEvent.detail)
      }
    }

    window.addEventListener(PROFILE_UPDATED_EVENT, handleProfileUpdated)

    return () => {
      isMounted = false
      window.removeEventListener(PROFILE_UPDATED_EVENT, handleProfileUpdated)
    }
  }, [])

  return (
    <div className="min-h-screen bg-nutriplan-background text-nutriplan-text">
      <Sidebar profile={profile} />
      <div className="min-h-screen xl:pl-[248px]">
        <DashboardHeader profile={profile} />
        <main className="min-h-screen min-w-0 bg-nutriplan-surface pb-24 xl:pb-0">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
