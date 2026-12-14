import { render } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { ShelfArt } from './ShelfArt'

describe('ShelfArt', () => {
  it('keeps decorative shelf art out of the accessibility tree', () => {
    const { container } = render(<ShelfArt variant="hero" />)

    expect(container.firstElementChild).toHaveAttribute('aria-hidden', 'true')
  })
})
