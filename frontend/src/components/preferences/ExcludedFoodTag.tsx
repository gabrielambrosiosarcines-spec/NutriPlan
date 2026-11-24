type ExcludedFoodTagProps = {
  label: string
  onRemove: () => void
}

export function ExcludedFoodTag({
  label,
  onRemove,
}: ExcludedFoodTagProps) {
  return (
    <span className="inline-flex h-8 items-center gap-2 rounded-full bg-[#f1f3f1] px-3 text-[14px] font-medium text-nutriplan-heading">
      {label}
      <button
        aria-label={`Eliminar ${label}`}
        className="text-[17px] leading-none text-nutriplan-muted hover:text-nutriplan-heading"
        onClick={onRemove}
        type="button"
      >
        ×
      </button>
    </span>
  )
}
