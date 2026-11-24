import { NavLink } from 'react-router-dom'
import cartIcon from '../assets/figma/cart.svg'
import chefIcon from '../assets/figma/chef.svg'
import homeIcon from '../assets/figma/home.svg'
import calendarIcon from '../assets/figma/calendar.svg'
import userIcon from '../assets/figma/user.svg'
import preferencesIcon from '../assets/figma/profile-preferences.svg'
import { useAuth } from '../context/useAuth'

type SidebarItem = {
  to: string
  label: string
  icon: string
  end?: boolean
}

const sidebarItems: SidebarItem[] = [
  { to: '/', label: 'Inicio', icon: homeIcon, end: true },
  { to: '/menu-semanal', label: 'Menús', icon: calendarIcon },
  { to: '/recetas', label: 'Recetas', icon: chefIcon },
  { to: '/lista-compras', label: 'Compras', icon: cartIcon },
  { to: '/preferencias', label: 'Preferencias', icon: preferencesIcon },
  { to: '/perfil', label: 'Perfil', icon: userIcon },
]

export function Sidebar() {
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
              : 'font-normal text-white hover:bg-white/10',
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
            <span>{item.label}</span>
          </>
        )}
      </NavLink>
    ))

  return (
    <>
      <aside className="fixed inset-y-0 left-0 z-40 hidden w-[248px] flex-col overflow-hidden bg-nutriplan-sidebar px-5 py-7 text-white lg:flex">
        <div className="relative z-10 flex items-center gap-3 px-2">
          <div aria-hidden="true" className="figma-sprite-logo size-8" />
          <span className="text-[22px] font-bold leading-none">NutriPlan</span>
        </div>

        <nav
          aria-label="Navegación principal"
          className="relative z-10 mt-12 flex flex-col gap-2"
        >
          {renderNavigation()}
        </nav>

        <button
          className="mt-auto flex min-h-11 items-center gap-3 rounded-xl px-3 text-sm text-white/80 transition-colors hover:bg-white/10 hover:text-white"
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

      <header className="flex items-center justify-between bg-nutriplan-primary px-5 py-4 text-white lg:hidden">
        <div className="flex items-center gap-2">
          <div aria-hidden="true" className="figma-sprite-logo size-7" />
          <span className="text-lg font-bold">NutriPlan</span>
        </div>
        <button
          aria-label="Cerrar sesión"
          className="grid size-10 place-items-center rounded-full bg-white/10 text-lg"
          onClick={logout}
          type="button"
        >
          ↪
        </button>
      </header>

      <nav
        aria-label="Navegación móvil"
        className="fixed inset-x-0 bottom-0 z-50 flex gap-1 overflow-x-auto border-t border-white/10 bg-nutriplan-sidebar px-2 py-2 text-white lg:hidden"
      >
        {renderNavigation(true)}
      </nav>
    </>
  )
}
