import budgetIcon from '../../assets/figma/profile-budget.svg'
import preferencesIcon from '../../assets/figma/profile-preferences.svg'
import restrictionsIcon from '../../assets/figma/profile-restrictions.svg'
import userIcon from '../../assets/figma/profile-user.svg'
import type { ProfileInfoRow as ProfileInfoRowData } from '../../types'

const rowIcons = {
  user: userIcon,
  budget: budgetIcon,
  preferences: preferencesIcon,
  restrictions: restrictionsIcon,
}

type ProfileInfoRowProps = {
  row: ProfileInfoRowData
}

export function ProfileInfoRow({ row }: ProfileInfoRowProps) {
  return (
    <div className="flex min-h-[43px] items-center gap-3 px-3">
      <img alt="" className="size-6 shrink-0" src={rowIcons[row.icon]} />
      <span className="min-w-0 flex-1 text-[14px] font-medium text-nutriplan-heading">
        {row.label}
      </span>
      <span className="text-right text-[14px] text-nutriplan-heading">
        {row.value}
      </span>
      {row.showArrow && (
        <span
          aria-hidden="true"
          className="ml-1 text-[21px] leading-none text-nutriplan-muted"
        >
          ›
        </span>
      )}
    </div>
  )
}
