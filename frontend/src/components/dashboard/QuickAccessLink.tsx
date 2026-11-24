import { Link } from 'react-router-dom'
import calendarIcon from '../../assets/figma/quick-calendar.svg'
import cartIcon from '../../assets/figma/quick-cart.svg'
import chefIcon from '../../assets/figma/quick-chef.svg'
import chevronIcon from '../../assets/figma/chevron.svg'
import type { QuickAccess } from '../../types'

const quickAccessIcons = {
  calendar: calendarIcon,
  chef: chefIcon,
  cart: cartIcon,
}

type QuickAccessLinkProps = {
  access: QuickAccess
}

export function QuickAccessLink({ access }: QuickAccessLinkProps) {
  return (
    <Link
      className="flex h-[43px] items-center rounded-xl border border-[#e2e8e0] bg-white px-[17px] text-[16px] font-semibold text-nutriplan-heading transition-colors hover:border-nutriplan-secondary"
      to={access.to}
    >
      <img alt="" className="size-6 shrink-0" src={quickAccessIcons[access.icon]} />
      <span className="ml-3">{access.label}</span>
      <img alt="" className="ml-auto size-5 shrink-0" src={chevronIcon} />
    </Link>
  )
}
