import { Outlet } from 'react-router-dom'
import { Sidebar } from '../components/Sidebar'

export function DashboardLayout() {
  return (
    <div className="min-h-screen bg-nutriplan-background text-nutriplan-text">
      <Sidebar />
      <div className="min-h-screen lg:pl-[248px]">
        <main className="min-h-screen min-w-0 bg-nutriplan-surface pb-24 lg:pb-0">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
