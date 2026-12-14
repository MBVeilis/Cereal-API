import { fireEvent, render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { CerealArtwork } from './CerealArtwork'

describe('CerealArtwork', () => {
  it('shows the cereal image without rendering the bowl fallback underneath', () => {
    render(<CerealArtwork cerealId={7} alt="Honey Oats cereal" className="card-artwork" />)

    expect(screen.getByRole('img', { name: 'Honey Oats cereal' })).toBeInTheDocument()
    expect(document.querySelector('.cereal-artwork-fallback')).not.toBeInTheDocument()
  })

  it('shows the bowl fallback when the cereal image cannot load', () => {
    render(<CerealArtwork cerealId={7} alt="Honey Oats cereal" className="card-artwork" />)

    fireEvent.error(screen.getByRole('img', { name: 'Honey Oats cereal' }))

    expect(document.querySelector('.cereal-artwork-fallback')).toBeInTheDocument()
    expect(screen.queryByRole('img', { name: 'Honey Oats cereal' })).not.toBeInTheDocument()
  })
})
