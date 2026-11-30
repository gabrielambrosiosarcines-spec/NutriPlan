import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import isotipoNutriPlan from '../../assets/logos/nutriplan-symbol.png'

type AuthPageShellProps = {
  children: ReactNode
  description: string
}

export function AuthPageShell({
  children,
  description,
}: AuthPageShellProps) {
  return (
    <main className="min-h-screen bg-nutriplan-background lg:grid lg:grid-cols-[minmax(360px,0.85fr)_minmax(0,1.15fr)]">
      <section className="relative flex min-h-[300px] overflow-hidden bg-nutriplan-primary px-7 py-8 text-white sm:px-12 lg:min-h-screen lg:flex-col lg:justify-between lg:px-[clamp(4rem,7vw,8rem)] lg:py-14">
        <div className="relative z-10">
          <Link
            aria-label="Ir al inicio de sesión"
            className="inline-flex items-center gap-3 sm:gap-4"
            to="/login"
          >
            <img
              alt="Isotipo de NutriPlan"
              className="h-16 w-14 object-contain object-left sm:h-20 sm:w-16 lg:h-24 lg:w-20"
              src={isotipoNutriPlan}
            />
            <span className="text-2xl font-bold leading-none tracking-tight text-white sm:text-[26px]">
              NutriPlan
            </span>
          </Link>
          <div className="mt-12 max-w-[420px] sm:mt-16 lg:mt-24">
            <p className="text-2xl font-medium leading-tight text-white/90">Tu plan de</p>
            <h2 className="mt-2 text-4xl font-bold leading-[1.05] text-nutriplan-selected sm:text-5xl">
              alimentación saludable
            </h2>
            <p className="mt-7 max-w-[340px] text-lg leading-8 text-white/80">
              {description}
            </p>
          </div>
        </div>
        <div
          aria-hidden="true"
          className="figma-sprite-vegetables absolute -bottom-8 right-0 h-48 w-full max-w-[520px] opacity-80 lg:h-64"
        />
      </section>

      <section className="flex items-start justify-center bg-white px-6 py-12 sm:px-12 sm:py-16 lg:items-center lg:px-[clamp(4rem,7vw,8rem)] lg:py-20">
        {children}
      </section>
    </main>
  )
}
