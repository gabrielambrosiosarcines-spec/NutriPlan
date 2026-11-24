import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'

type AuthPageShellProps = {
  children: ReactNode
  description: string
  eyebrow: string
  title: string
}

export function AuthPageShell({
  children,
  description,
  eyebrow,
  title,
}: AuthPageShellProps) {
  return (
    <main className="min-h-screen bg-nutriplan-background lg:grid lg:grid-cols-[minmax(360px,0.8fr)_minmax(520px,1.2fr)]">
      <section className="relative flex min-h-[270px] overflow-hidden bg-nutriplan-primary px-7 py-8 text-white sm:px-12 lg:min-h-screen lg:flex-col lg:justify-between lg:px-[clamp(3rem,8vw,8rem)] lg:py-14">
        <div className="relative z-10">
          <Link className="inline-flex items-center gap-3" to="/login">
            <span aria-hidden="true" className="figma-sprite-logo size-10" />
            <span className="text-2xl font-bold tracking-tight">NutriPlan</span>
          </Link>
          <div className="mt-12 max-w-[390px] sm:mt-16 lg:mt-20">
            <p className="text-2xl font-medium leading-tight text-white/90">{eyebrow}</p>
            <h2 className="mt-1 text-4xl font-bold leading-[1.05] text-nutriplan-selected sm:text-5xl">
              {title}
            </h2>
            <p className="mt-6 max-w-[300px] text-base leading-7 text-white/80">
              {description}
            </p>
          </div>
        </div>
        <div
          aria-hidden="true"
          className="figma-sprite-vegetables absolute -bottom-8 right-0 h-44 w-full max-w-[440px] opacity-90 lg:h-56"
        />
      </section>

      <section className="flex items-start justify-center bg-white px-6 py-10 sm:px-10 sm:py-14 lg:items-center lg:px-16 lg:py-20">
        {children}
      </section>
    </main>
  )
}
