import profileAvatar from '../assets/figma/profile-avatar.png'
import type { ProfileDemo } from '../types'

// Datos temporales. Se reemplazarán por la información del perfil de la API.
export const profileDemoData: ProfileDemo = {
  fullName: 'Gabriel Ambrosio',
  description: 'Usuario de NutriPlan',
  avatar: profileAvatar,
  infoRows: [
    {
      id: 'age',
      label: 'Edad',
      value: '19 años',
      icon: 'user',
      showArrow: false,
    },
    {
      id: 'budget',
      label: 'Presupuesto diario',
      value: 'S/ 15.00',
      icon: 'budget',
      showArrow: false,
    },
    {
      id: 'preferences',
      label: 'Preferencias',
      value: 'Personalizadas',
      icon: 'preferences',
      showArrow: true,
    },
    {
      id: 'restrictions',
      label: 'Restricciones',
      value: 'Según perfil',
      icon: 'restrictions',
      showArrow: true,
    },
  ],
}
