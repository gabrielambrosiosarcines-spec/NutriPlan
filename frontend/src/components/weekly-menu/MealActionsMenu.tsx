type MealActionsMenuProps = {
  onClose: () => void
}

export function MealActionsMenu({ onClose }: MealActionsMenuProps) {
  return (
    <div
      aria-label="Menú de acciones"
      className="absolute right-0 top-8 z-20 flex h-10 w-10 items-center justify-center rounded-lg border border-nutriplan-border bg-white shadow-[0_4px_12px_rgba(0,41,20,0.12)]"
      role="dialog"
    >
      <button
        aria-label="Cerrar menú de acciones"
        className="flex size-7 items-center justify-center rounded-full text-xl leading-none text-nutriplan-muted hover:bg-nutriplan-selected-soft"
        onClick={onClose}
        type="button"
      >
        ×
      </button>
    </div>
  )
}
