import type { DashboardMeal } from '../../types'
import forkIcon from '../../assets/figma/fork.svg'
import moonIcon from '../../assets/figma/moon.svg'
import sunIcon from '../../assets/figma/sun.svg'

const mealIcons = {
  sun: sunIcon,
  fork: forkIcon,
  moon: moonIcon,
}

type MealSummaryCardProps = {
  meal: DashboardMeal
}

export function MealSummaryCard({ meal }: MealSummaryCardProps) {
  const isCompleted = meal.status === 'completed'

  return (
    <article
      className={[
        'flex h-[130px] min-w-0 flex-col items-center rounded-[17px] border border-nutriplan-border pt-[14px]',
        isCompleted ? 'bg-nutriplan-selected-soft' : 'bg-white',
      ].join(' ')}
    >
      <img alt="" className="size-8" src={mealIcons[meal.icon]} />
      <h3 className="mt-[10px] text-[17px] font-bold leading-[21px] text-nutriplan-heading">
        {meal.name}
      </h3>
      <span
        className={[
          'mt-[10px] flex h-6 w-[117px] items-center rounded-full px-[10px] text-[12px] font-medium leading-none',
          isCompleted
            ? 'bg-[#d3efc1] text-[#126f33]'
            : 'bg-[#f0f3f0] text-nutriplan-muted',
        ].join(' ')}
      >
        {meal.statusLabel}
      </span>
    </article>
  )
}
