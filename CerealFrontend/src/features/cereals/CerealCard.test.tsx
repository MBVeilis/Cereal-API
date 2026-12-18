import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { cerealFixture } from '../../test/fixtures'
import { CerealCard } from './CerealCard'

describe('CerealCard', () => {
  it('shows key cereal facts and opens that cereal when selected', async () => {
    const user = userEvent.setup()
    const onSelect = vi.fn()

    render(<CerealCard cereal={cerealFixture} index={0} onSelect={onSelect} />)
    await user.click(screen.getByRole('button', { name: /Honey Oats/ }))

    expect(screen.getByText('120')).toBeInTheDocument()
    expect(screen.getByText('8g')).toBeInTheDocument()
    expect(onSelect).toHaveBeenCalledWith(cerealFixture)
  })

  it('renders as read-only content without an action when no handler is provided', () => {
    render(<CerealCard cereal={cerealFixture} index={0} />)

    expect(screen.queryByRole('button', { name: /Honey Oats/ })).not.toBeInTheDocument()
    expect(screen.getByText('Honey Oats')).toBeInTheDocument()
  })
})
