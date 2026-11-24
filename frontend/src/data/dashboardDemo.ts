import type { DashboardMeal, QuickAccess } from '../types'

// Datos temporales de demostración. Se reemplazarán por el perfil y el menú de la API.
export const dashboardDemoData: {
  userName: string
  meals: DashboardMeal[]
  quickAccess: QuickAccess[]
} = {
  userName: 'Gabriel',
  meals: [
    {
      id: 'breakfast',
      name: 'Desayuno',
      icon: 'sun',
      status: 'completed',
      statusLabel: '✓ Completado',
    },
    {
      id: 'lunch',
      name: 'Almuerzo',
      icon: 'fork',
      status: 'pending',
      statusLabel: 'Pendiente',
    },
    {
      id: 'dinner',
      name: 'Cena',
      icon: 'moon',
      status: 'pending',
      statusLabel: 'Pendiente',
    },
  ],
  quickAccess: [
    {
      label: 'Mi plan alimenticio',
      to: '/menu-semanal',
      icon: 'calendar',
    },
    {
      label: 'Explorar recetas',
      to: '/recetas',
      icon: 'chef',
    },
    {
      label: 'Lista de compras',
      to: '/lista-compras',
      icon: 'cart',
    },
  ],
}
