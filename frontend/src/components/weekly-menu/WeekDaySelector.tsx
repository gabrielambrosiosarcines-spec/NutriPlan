import arrowLeftIcon from '../../assets/figma/weekly-arrow-left.svg'
import arrowRightIcon from '../../assets/figma/weekly-arrow-right.svg'
import type { ApiMenuDay } from '../../types'

type WeekDaySelectorProps = {
  days: ApiMenuDay[]
  selectedDay: string
  onSelectDay: (date: string) => void
  onMove: (direction: -1 | 1) => void
}

export function WeekDaySelector({
  days,
  selectedDay,
  onSelectDay,
  onMove,
}: WeekDaySelectorProps) {
  return (
    <div className="flex min-h-14 items-center rounded-2xl border border-nutriplan-border bg-white px-2 shadow-[0_2px_8px_rgba(0,41,20,0.04)]">
      <button
        aria-label="Día anterior"
        className="flex size-9 shrink-0 items-center justify-center rounded-full hover:bg-nutriplan-selected-soft"
        onClick={() => onMove(-1)}
        type="button"
      >
        <img alt="" className="size-5" src={arrowLeftIcon} />
      </button>
      <div className="flex min-w-0 flex-1 gap-1 overflow-x-auto px-1 py-1 sm:justify-center sm:gap-2">
        {days.map((day) => (
          <button
            aria-pressed={selectedDay === day.fecha}
            className={[
              'flex min-w-[58px] shrink-0 flex-col items-center rounded-xl px-2 py-2 text-xs font-semibold transition-colors',
              selectedDay === day.fecha
                ? 'bg-nutriplan-primary text-white'
                : 'text-nutriplan-heading hover:bg-nutriplan-selected-soft',
            ].join(' ')}
            key={day.fecha}
            onClick={() => onSelectDay(day.fecha)}
            type="button"
          >
            <span>{formatWeekday(day.fecha)}</span>
            <span className="mt-0.5 text-sm">{formatDayNumber(day.fecha)}</span>
          </button>
        ))}
      </div>
      <button
        aria-label="Día siguiente"
        className="flex size-9 shrink-0 items-center justify-center rounded-full hover:bg-nutriplan-selected-soft"
        onClick={() => onMove(1)}
        type="button"
      >
        <img alt="" className="size-5" src={arrowRightIcon} />
      </button>
    </div>
  )
}

function formatWeekday(date: string) {
  return new Intl.DateTimeFormat('es-PE', {
    weekday: 'short',
    timeZone: 'UTC',
  })
    .format(new Date(`${date}T12:00:00Z`))
    .replace('.', '')
}

function formatDayNumber(date: string) {
  return new Intl.DateTimeFormat('es-PE', {
    day: 'numeric',
    month: 'short',
    timeZone: 'UTC',
  })
    .format(new Date(`${date}T12:00:00Z`))
    .replace('.', '')
}
