import { useEffect, useState } from 'react'
import { getProfilePhoto } from '../../services/profile'
import type { ApiProfile } from '../../types'

type ProfileAvatarProps = {
  profile: ApiProfile | null
  previewUrl?: string | null
  sizeClassName?: string
  className?: string
}

export function ProfileAvatar({
  profile,
  previewUrl = null,
  sizeClassName = 'size-14',
  className = '',
}: ProfileAvatarProps) {
  const [photoUrl, setPhotoUrl] = useState<string | null>(null)

  useEffect(() => {
    let isMounted = true
    let objectUrl: string | null = null

    if (!profile?.tieneFotoPerfil) {
      return () => {
        isMounted = false
      }
    }

    void getProfilePhoto()
      .then((photo) => {
        if (isMounted) {
          objectUrl = URL.createObjectURL(photo)
          setPhotoUrl(objectUrl)
        }
      })
      .catch(() => {
        if (isMounted) {
          setPhotoUrl(null)
        }
      })

    return () => {
      isMounted = false
      if (objectUrl) {
        URL.revokeObjectURL(objectUrl)
      }
    }
  }, [profile?.tieneFotoPerfil, profile?.fotoPerfilActualizadaEnUtc])

  const initials = getInitials(profile?.nombre ?? '')
  const source =
    previewUrl ?? (profile?.tieneFotoPerfil ? photoUrl : null)

  return (
    <div
      aria-label={source ? `Foto de perfil de ${profile?.nombre ?? 'usuario'}` : undefined}
      className={`grid shrink-0 place-items-center overflow-hidden rounded-full bg-nutriplan-selected text-lg font-bold text-nutriplan-primary ${sizeClassName} ${className}`}
      role={source ? 'img' : undefined}
    >
      {source ? (
        <img
          alt={`Foto de perfil de ${profile?.nombre ?? 'usuario'}`}
          className="size-full object-cover"
          src={source}
        />
      ) : (
        <span aria-hidden="true">{initials}</span>
      )}
    </div>
  )
}

function getInitials(name: string) {
  const parts = name.trim().split(/\s+/).filter(Boolean)
  return (
    parts
      .slice(0, 2)
      .map((part) => part[0]?.toUpperCase())
      .join('') || 'N'
  )
}
