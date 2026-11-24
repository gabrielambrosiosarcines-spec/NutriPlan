import { Link } from 'react-router-dom'

export function NotFoundPage() {
  return (
    <section className="mx-auto max-w-6xl px-6 py-16">
      <h1 className="text-3xl font-bold text-slate-950">Página no encontrada</h1>
      <Link className="mt-4 inline-block text-emerald-700 underline" to="/">
        Volver al inicio
      </Link>
    </section>
  )
}
