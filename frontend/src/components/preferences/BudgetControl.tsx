type BudgetControlProps = {
  value: number
  onDecrease: () => void
  onIncrease: () => void
}

export function BudgetControl({
  value,
  onDecrease,
  onIncrease,
}: BudgetControlProps) {
  return (
    <div className="flex h-[42px] items-center rounded-[11px] border border-[#dce4dc] bg-white px-3">
      <span
        aria-hidden="true"
        className="flex size-6 items-center justify-center rounded-md bg-[#e9f7df] text-[16px] font-bold text-nutriplan-primary"
      >
        S
      </span>
      <span className="ml-3 text-[16px] font-medium text-nutriplan-heading">
        S/ {value.toFixed(2)}
      </span>
      <div className="ml-auto flex items-center gap-3">
        <button
          aria-label="Disminuir presupuesto"
          className="flex size-7 items-center justify-center rounded-full bg-[#e9f7df] text-[22px] leading-none text-nutriplan-primary hover:bg-nutriplan-selected"
          onClick={onDecrease}
          type="button"
        >
          −
        </button>
        <button
          aria-label="Aumentar presupuesto"
          className="flex size-7 items-center justify-center rounded-full bg-[#e9f7df] text-[22px] leading-none text-nutriplan-primary hover:bg-nutriplan-selected"
          onClick={onIncrease}
          type="button"
        >
          +
        </button>
      </div>
    </div>
  )
}
