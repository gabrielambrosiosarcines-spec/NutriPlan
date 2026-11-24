import type { PreferencesDemo } from '../types'

// Datos temporales del primer paso. Se reemplazarán por las preferencias del usuario.
export const preferencesDemoData: PreferencesDemo = {
  foods: [
    { id: 'chicken', label: 'Pollo', emoji: '🍗' },
    { id: 'fish', label: 'Pescado', emoji: '🐟' },
    { id: 'vegetables', label: 'Verduras', emoji: '🌿' },
    { id: 'fruits', label: 'Frutas', emoji: '🍎' },
    { id: 'meat', label: 'Carnes', emoji: '🥩' },
    { id: 'legumes', label: 'Legumbres', emoji: '🫘' },
  ],
  selectedFoodIds: ['chicken', 'vegetables', 'fruits'],
  excludedFoods: [
    { id: 'fried-food', label: 'Frituras' },
    { id: 'sugary-drinks', label: 'Bebidas azucaradas' },
  ],
  dailyBudget: 15,
}
