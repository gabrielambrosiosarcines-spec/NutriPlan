import chickenRecipeImage from '../assets/figma/recipe-chicken.png'
import saladRecipeImage from '../assets/figma/recipe-salad.png'
import type { RecipeCategory, RecipeDemo } from '../types'

export type RecipeFilter = {
  id: 'all' | RecipeCategory
  label: string
  emoji?: string
}

export const recipeFilters: RecipeFilter[] = [
  { id: 'all', label: 'Todas' },
  { id: 'breakfast', label: 'Desayunos', emoji: '🌤️' },
  { id: 'lunch', label: 'Almuerzos', emoji: '🍴' },
  { id: 'dinner', label: 'Cenas', emoji: '🌙' },
]

// Datos temporales. Se reemplazarán por el catálogo de recetas de la API.
export const recipesDemoData: RecipeDemo[] = [
  {
    id: 'chicken-with-rice',
    title: 'Pollo a la plancha con arroz',
    description: 'Pollo, arroz, lechuga y tomate.',
    category: 'lunch',
    timeMinutes: 30,
    difficulty: 'Fácil',
    image: chickenRecipeImage,
    favorite: false,
  },
  {
    id: 'egg-salad',
    title: 'Ensalada con huevo',
    description: 'Lechuga, huevo, zanahoria y pepino.',
    category: 'dinner',
    timeMinutes: 15,
    difficulty: 'Fácil',
    image: saladRecipeImage,
    favorite: true,
  },
]
