import { Outlet } from 'react-router-dom'

export function OnboardingLayout() {
  return (
    <div className="min-h-screen bg-nutriplan-background text-nutriplan-text">
      <header className="border-b border-nutriplan-border bg-white">
        <div className="mx-auto flex max-w-6xl items-center gap-3 px-5 py-4 sm:px-8 lg:px-12">
          <div aria-hidden="true" className="figma-sprite-logo size-9 sm:size-10" />
          <span className="text-2xl font-bold leading-none tracking-tight text-nutriplan-heading">
            NutriPlan
          </span>
        </div>
      </header>
      <main>
        <Outlet />
      </main>
    </div>
  )
}
