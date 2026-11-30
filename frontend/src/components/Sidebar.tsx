import { NavLink } from 'react-router-dom'
import cartIcon from '../assets/figma/cart.svg'
import chefIcon from '../assets/figma/chef.svg'
import homeIcon from '../assets/figma/home.svg'
import calendarIcon from '../assets/figma/calendar.svg'
import userIcon from '../assets/figma/user.svg'
import preferencesIcon from '../assets/figma/profile-preferences.svg'
import isotipoNutriPlan from '../assets/logos/nutriplan-symbol.png'
import { ProfileMenu } from './ProfileMenu'
import { useAuth } from '../context/useAuth'
import type { ApiProfile } from '../types'

type SidebarItem = {
  to: string
  label: string
  mobileLabel: string
  icon: string
  end?: boolean
}

const sidebarItems: SidebarItem[] = [
  { to: '/dashboard', label: 'Inicio', mobileLabel: 'Inicio', icon: homeIcon, end: true },
  {
    to: '/menu-semanal',
    label: 'Mi menú semanal',
    mobileLabel: 'Menú',
    icon: calendarIcon,
  },
  { to: '/recetas', label: 'Recetas', mobileLabel: 'Recetas', icon: chefIcon },
  {
    to: '/lista-compras',
    label: 'Lista de compras',
    mobileLabel: 'Compras',
    icon: cartIcon,
  },
  {
    to: '/preferencias',
    label: 'Mis preferencias',
    mobileLabel: 'Preferencias',
    icon: preferencesIcon,
  },
  { to: '/perfil', label: 'Mi perfil', mobileLabel: 'Perfil', icon: userIcon },
]

type SidebarProps = {
  profile: ApiProfile | null
}

export function Sidebar({ profile }: SidebarProps) {
  const { logout } = useAuth()

  const renderNavigation = (mobile = false) =>
    sidebarItems.map((item) => (
      <NavLink
        className={({ isActive }) =>
          [
            mobile
              ? 'flex min-w-[72px] flex-1 flex-col items-center justify-center gap-1 rounded-xl px-1 py-2 text-[11px] transition-colors'
              : 'flex min-h-11 w-full items-center gap-3 rounded-xl px-3 text-sm transition-colors',
            isActive
              ? 'bg-nutriplan-selected font-bold text-nutriplan-sidebar'
              : 'font-normal text-white/80 hover:bg-white/10 hover:text-white',
          ].join(' ')
        }
        end={item.end}
        key={item.to}
        to={item.to}
      >
        {({ isActive }) => (
          <>
            <img
              alt=""
              className={`size-6${isActive ? ' sidebar-icon-active' : ''}`}
              src={item.icon}
            />
            <span>{mobile ? item.mobileLabel : item.label}</span>
          </>
        )}
      </NavLink>
    ))

  return (
    <>
      <aside className="fixed inset-y-0 left-0 z-40 hidden w-[248px] flex-col overflow-hidden border-r border-white/10 bg-nutriplan-sidebar px-5 py-7 text-white xl:flex">
        <div className="relative z-10 flex items-center gap-3 px-2">
          <img
            alt=""
            aria-hidden="true"
            className="h-10 w-9 object-contain"
            src={isotipoNutriPlan}
          />
          <span className="text-2xl font-bold leading-none tracking-tight">NutriPlan</span>
        </div>

        <nav
          aria-label="Navegación principal"
          className="relative z-10 mt-14 flex flex-col gap-2"
        >
          {renderNavigation()}
        </nav>

        <button
          className="relative z-10 mt-auto flex min-h-11 items-center gap-3 rounded-xl border-t border-white/10 px-3 pt-4 text-sm text-white/70 transition-colors hover:bg-white/10 hover:text-white"
          onClick={logout}
          type="button"
        >
          <span aria-hidden="true" className="grid size-6 place-items-center text-lg">
            ↪
          </span>
          Cerrar sesión
        </button>
        <div
          aria-hidden="true"
          className="figma-sprite-vegetables pointer-events-none absolute inset-x-0 bottom-0 -z-0 h-[150px] opacity-80"
        />
      </aside>

      <header className="sticky top-0 z-40 flex items-center justify-between border-b border-white/10 bg-nutriplan-primary px-5 py-4 text-white xl:hidden sm:px-8">
        <div className="flex items-center gap-2">
          <img
            alt=""
            aria-hidden="true"
            className="h-8 w-7 object-contain"
            src={isotipoNutriPlan}
          />
          <span className="text-lg font-bold leading-none">NutriPlan</span>
        </div>
        <div className="flex items-center gap-2">
          <ProfileMenu compact profile={profile} />
        </div>
      </header>

      <nav
        aria-label="Navegación móvil"
        className="fixed inset-x-0 bottom-0 z-50 flex gap-1 overflow-x-auto border-t border-white/10 bg-nutriplan-sidebar px-2 py-2 pb-[max(0.5rem,env(safe-area-inset-bottom))] text-white backdrop-blur xl:hidden"
      >
        {renderNavigation(true)}
      </nav>
    </>
  )
}
