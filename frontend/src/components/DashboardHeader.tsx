import bellIcon from '../assets/figma/bell.svg'
import { ProfileMenu } from './ProfileMenu'
import type { ApiProfile } from '../types'

type DashboardHeaderProps = {
  profile: ApiProfile | null
}

export function DashboardHeader({ profile }: DashboardHeaderProps) {
  return (
    <header className="sticky top-0 z-30 hidden h-[76px] items-center justify-end gap-5 border-b border-nutriplan-border bg-white/95 px-8 backdrop-blur xl:flex">
      <div className="flex items-center gap-5">
        <span
          aria-label="Notificaciones"
          className="grid size-10 place-items-center rounded-full border border-transparent"
        >
          <img alt="" className="size-6" src={bellIcon} />
        </span>
        <ProfileMenu profile={profile} />
      </div>
    </header>
  )
}
