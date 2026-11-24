import type { PreferenceFood } from '../../types'

type PreferenceOptionProps = {
  option: PreferenceFood
  selected: boolean
  onToggle: () => void
}

export function PreferenceOption({
  option,
  selected,
  onToggle,
}: PreferenceOptionProps) {
  return (
    <button
      aria-pressed={selected}
      className={[
        'flex h-[41px] w-full items-center rounded-[11px] border px-3 text-left transition-colors',
        selected
          ? 'border-[#c9e3b9] bg-nutriplan-selected-soft'
          : 'border-[#dce4dc] bg-white hover:border-nutriplan-secondary',
      ].join(' ')}
      onClick={onToggle}
      type="button"
    >
      <span
        aria-hidden="true"
        className={[
          'flex size-5 shrink-0 items-center justify-center rounded-[5px] border text-[14px] font-bold leading-none',
          selected
            ? 'border-nutriplan-primary bg-nutriplan-primary text-white'
            : 'border-[#afbbb0] bg-white text-transparent',
        ].join(' ')}
      >
        ✓
      </span>
      <span aria-hidden="true" className="ml-3 text-[20px] leading-none">
        {option.emoji}
      </span>
      <span className="ml-3 text-[16px] font-medium text-nutriplan-heading">
        {option.label}
      </span>
    </button>
  )
}
