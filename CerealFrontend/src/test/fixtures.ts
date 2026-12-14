import type { Cereal, CerealInput } from '../api'

export const cerealFixture: Cereal = {
  id: 7,
  name: 'Honey Oats',
  mfr: 'K',
  type: 'C',
  calories: 120,
  protein: 3,
  fat: 2,
  sodium: 150,
  fiber: 4,
  carbo: 22,
  sugars: 8,
  potass: 90,
  vitamins: 25,
  shelf: 2,
  weight: 1,
  cups: 1,
  rating: 42.5,
}

export const cerealInputFixture: CerealInput = { ...cerealFixture }
