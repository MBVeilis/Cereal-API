import type { CerealInput } from '../../api'

export type NutritionKey = Exclude<keyof CerealInput, 'id' | 'name' | 'mfr' | 'type'>

export const emptyCereal: CerealInput = {
  id: 0,
  name: '',
  mfr: '',
  type: 'C',
  calories: 0,
  protein: 0,
  fat: 0,
  sodium: 0,
  fiber: 0,
  carbo: 0,
  sugars: 0,
  potass: 0,
  vitamins: 0,
  shelf: 1,
  weight: 1,
  cups: 1,
  rating: 0,
}

export const nutritionFields: ReadonlyArray<readonly [NutritionKey, string, string]> = [
  ['calories', 'Calories', 'kcal'],
  ['protein', 'Protein', 'g'],
  ['fat', 'Fat', 'g'],
  ['sodium', 'Sodium', 'mg'],
  ['fiber', 'Fiber', 'g'],
  ['carbo', 'Carbohydrates', 'g'],
  ['sugars', 'Sugars', 'g'],
  ['potass', 'Potassium', 'mg'],
  ['vitamins', 'Vitamins', '%'],
  ['shelf', 'Shelf', ''],
  ['weight', 'Weight', 'oz'],
  ['cups', 'Cups', ''],
  ['rating', 'Rating', '/100'],
]

export const numericFilterFields = nutritionFields.map(([key, label]) => [key, label] as const)
