import type { RecipeFilter } from '../../data/recipesDemo'

type RecipeFilterPillProps = {
  filter: RecipeFilter
  active: boolean
  onSelect: () => void
}

export function RecipeFilterPill({
  filter,
  active,
  onSelect,
}: RecipeFilterPillProps) {
  return (
    <button
      aria-pressed={active}
      className={[
        'flex h-[35px] shrink-0 items-center justify-center gap-2 rounded-full border px-4 text-[14px] font-semibold transition-colors',
        active
          ? 'border-nutriplan-primary bg-nutriplan-primary text-white'
          : 'border-[#e1e8df] bg-white text-nutriplan-heading hover:border-nutriplan-secondary',
      ].join(' ')}
      onClick={onSelect}
      type="button"
    >
      {filter.emoji && <span aria-hidden="true">{filter.emoji}</span>}
      {filter.label}
    </button>
  )
}
