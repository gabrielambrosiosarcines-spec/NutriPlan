import { useEffect, useRef, useState } from 'react'
import { ChevronDown } from 'lucide-react'
import { Link } from 'react-router-dom'
import { useAuth } from '../context/useAuth'
import type { ApiProfile } from '../types'
import { ProfileAvatar } from './profile/ProfileAvatar'

type ProfileMenuProps = {
  compact?: boolean
  profile: ApiProfile | null
}

export function ProfileMenu({ compact = false, profile }: ProfileMenuProps) {
  const { logout } = useAuth()
  const [isOpen, setIsOpen] = useState(false)
  const menuRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    if (!isOpen) {
      return
    }

    function handlePointerDown(event: PointerEvent) {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        setIsOpen(false)
      }
    }

    function handleKeyDown(event: KeyboardEvent) {
      if (event.key === 'Escape') {
        setIsOpen(false)
      }
    }

    document.addEventListener('pointerdown', handlePointerDown)
    document.addEventListener('keydown', handleKeyDown)

    return () => {
      document.removeEventListener('pointerdown', handlePointerDown)
      document.removeEventListener('keydown', handleKeyDown)
    }
  }, [isOpen])

  function closeMenu() {
    setIsOpen(false)
  }

  return (
    <div className="relative" ref={menuRef}>
      <button
        aria-expanded={isOpen}
        aria-haspopup="menu"
        aria-label={compact ? 'Abrir menú de perfil' : undefined}
        className={[
          'flex items-center rounded-full leading-none transition-colors hover:bg-nutriplan-background',
          compact ? 'p-0.5' : 'min-w-0 gap-3 px-2 py-1.5',
        ].join(' ')}
        onClick={() => setIsOpen((current) => !current)}
        type="button"
      >
        <ProfileAvatar
          className="border border-nutriplan-border"
          profile={profile}
          sizeClassName="size-10"
        />
        {!compact && (
          <>
            <span className="max-w-44 truncate text-sm font-bold text-nutriplan-heading">
              {profile?.nombre ?? 'Mi perfil'}
            </span>
            <ChevronDown
              aria-hidden="true"
              className="size-5 shrink-0 text-nutriplan-secondary"
              strokeWidth={1.8}
            />
          </>
        )}
      </button>

      {isOpen && (
        <div
          className="absolute right-0 top-full z-50 mt-2 w-56 overflow-hidden rounded-xl border border-nutriplan-border bg-white p-1.5 shadow-nutriplan-elevated"
          role="menu"
        >
          <Link
            className="block rounded-lg px-3 py-2.5 text-sm font-semibold text-nutriplan-heading hover:bg-nutriplan-background"
            onClick={closeMenu}
            role="menuitem"
            to="/perfil"
          >
            Mi perfil
          </Link>
          <Link
            className="block rounded-lg px-3 py-2.5 text-sm font-semibold text-nutriplan-heading hover:bg-nutriplan-background"
            onClick={closeMenu}
            role="menuitem"
            to="/preferencias"
          >
            Mis preferencias
          </Link>
          <div className="my-1 border-t border-nutriplan-border" />
          <button
            className="block w-full rounded-lg px-3 py-2.5 text-left text-sm font-semibold text-[#a32929] hover:bg-[#fff4f4]"
            onClick={() => {
              closeMenu()
              logout()
            }}
            role="menuitem"
            type="button"
          >
            Cerrar sesión
          </button>
        </div>
      )}
    </div>
  )
}
