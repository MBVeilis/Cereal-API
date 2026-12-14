import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { Brand } from './Brand'

describe('Brand', () => {
  it('exposes the Cereal Shelf home link to assistive technology', () => {
    render(<Brand />)

    expect(screen.getByRole('link', { name: 'Cereal Shelf home' })).toHaveTextContent('Cereal Shelf')
  })
})
