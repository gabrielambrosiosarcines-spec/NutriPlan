import filterIcon from '../../assets/figma/recipe-filter.svg'
import searchIcon from '../../assets/figma/recipe-search.svg'

type RecipeSearchBarProps = {
  value: string
  onChange: (value: string) => void
}

export function RecipeSearchBar({
  value,
  onChange,
}: RecipeSearchBarProps) {
  return (
    <div className="flex gap-[10px]">
      <label className="flex h-[43px] min-w-0 flex-1 items-center rounded-[11px] border border-[#dce4dc] bg-white px-3">
        <img alt="" className="size-5 shrink-0" src={searchIcon} />
        <input
          aria-label="Buscar una receta"
          className="ml-2 min-w-0 flex-1 bg-transparent text-[15px] text-nutriplan-heading outline-none placeholder:text-nutriplan-muted"
          onChange={(event) => onChange(event.target.value)}
          placeholder="Buscar una receta..."
          type="search"
          value={value}
        />
      </label>
      <button
        aria-label="Filtrar recetas"
        className="flex size-[43px] shrink-0 items-center justify-center rounded-[11px] bg-nutriplan-selected-soft"
        type="button"
      >
        <img alt="" className="size-6" src={filterIcon} />
      </button>
    </div>
  )
}
