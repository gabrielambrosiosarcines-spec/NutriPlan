import breakfastImage from '../assets/figma/recipe-breakfast.png'
import chickenImage from '../assets/figma/recipe-chicken.png'
import saladImage from '../assets/figma/recipe-salad.png'
import type { WeeklyMenuDay } from '../types'

export const weeklyMenuDemoData: WeeklyMenuDay[] = [
  {
    id: 'lun',
    label: 'Lun',
    meals: [
      {
        id: 'lun-breakfast',
        name: 'Desayuno',
        time: '7:00 a. m.',
        title: 'Huevos sancochados y pan integral',
        image: breakfastImage,
      },
      {
        id: 'lun-lunch',
        name: 'Almuerzo',
        time: '1:00 p. m.',
        title: 'Pollo a la plancha con arroz y ensalada',
        image: chickenImage,
      },
      {
        id: 'lun-dinner',
        name: 'Cena',
        time: '7:00 p. m.',
        title: 'Ensalada con huevo',
        image: saladImage,
      },
    ],
  },
  {
    id: 'mar',
    label: 'Mar',
    meals: [
      {
        id: 'mar-breakfast',
        name: 'Desayuno',
        time: '7:00 a. m.',
        title: 'Avena con fruta y yogur',
        image: saladImage,
      },
      {
        id: 'mar-lunch',
        name: 'Almuerzo',
        time: '1:00 p. m.',
        title: 'Pollo al horno con verduras',
        image: chickenImage,
      },
      {
        id: 'mar-dinner',
        name: 'Cena',
        time: '7:00 p. m.',
        title: 'Ensalada fresca con huevo',
        image: saladImage,
      },
    ],
  },
  {
    id: 'mie',
    label: 'Mié',
    meals: [
      {
        id: 'mie-breakfast',
        name: 'Desayuno',
        time: '7:00 a. m.',
        title: 'Huevos revueltos y pan integral',
        image: breakfastImage,
      },
      {
        id: 'mie-lunch',
        name: 'Almuerzo',
        time: '1:00 p. m.',
        title: 'Arroz con pollo y ensalada',
        image: chickenImage,
      },
      {
        id: 'mie-dinner',
        name: 'Cena',
        time: '7:00 p. m.',
        title: 'Ensalada de verduras',
        image: saladImage,
      },
    ],
  },
  {
    id: 'jue',
    label: 'Jue',
    meals: [
      {
        id: 'jue-breakfast',
        name: 'Desayuno',
        time: '7:00 a. m.',
        title: 'Huevos sancochados y fruta',
        image: breakfastImage,
      },
      {
        id: 'jue-lunch',
        name: 'Almuerzo',
        time: '1:00 p. m.',
        title: 'Pollo a la plancha con arroz',
        image: chickenImage,
      },
      {
        id: 'jue-dinner',
        name: 'Cena',
        time: '7:00 p. m.',
        title: 'Ensalada con huevo',
        image: saladImage,
      },
    ],
  },
  {
    id: 'vie',
    label: 'Vie',
    meals: [
      {
        id: 'vie-breakfast',
        name: 'Desayuno',
        time: '7:00 a. m.',
        title: 'Pan integral con huevos',
        image: breakfastImage,
      },
      {
        id: 'vie-lunch',
        name: 'Almuerzo',
        time: '1:00 p. m.',
        title: 'Pollo con arroz y verduras',
        image: chickenImage,
      },
      {
        id: 'vie-dinner',
        name: 'Cena',
        time: '7:00 p. m.',
        title: 'Ensalada de huevo y pepino',
        image: saladImage,
      },
    ],
  },
  {
    id: 'sab',
    label: 'Sáb',
    meals: [
      {
        id: 'sab-breakfast',
        name: 'Desayuno',
        time: '8:00 a. m.',
        title: 'Huevos sancochados y pan integral',
        image: breakfastImage,
      },
      {
        id: 'sab-lunch',
        name: 'Almuerzo',
        time: '1:00 p. m.',
        title: 'Pollo a la plancha con ensalada',
        image: chickenImage,
      },
      {
        id: 'sab-dinner',
        name: 'Cena',
        time: '7:00 p. m.',
        title: 'Ensalada con huevo',
        image: saladImage,
      },
    ],
  },
  {
    id: 'dom',
    label: 'Dom',
    meals: [
      {
        id: 'dom-breakfast',
        name: 'Desayuno',
        time: '8:00 a. m.',
        title: 'Huevos y pan integral',
        image: breakfastImage,
      },
      {
        id: 'dom-lunch',
        name: 'Almuerzo',
        time: '1:00 p. m.',
        title: 'Pollo con arroz y ensalada',
        image: chickenImage,
      },
      {
        id: 'dom-dinner',
        name: 'Cena',
        time: '7:00 p. m.',
        title: 'Ensalada fresca con huevo',
        image: saladImage,
      },
    ],
  },
]
