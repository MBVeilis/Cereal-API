import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { cerealFixture } from '../../test/fixtures'
import { CerealDetailDialog } from './CerealDetailDialog'

describe('CerealDetailDialog', () => {
  it('shows nutrition information and closes on request', async () => {
    const user = userEvent.setup()
    const onClose = vi.fn()

    render(<CerealDetailDialog cereal={cerealFixture} loading={false} onClose={onClose} />)

    expect(screen.getByRole('heading', { name: 'Honey Oats' })).toBeInTheDocument()
    expect(screen.getByText('120')).toBeInTheDocument()
    await user.click(screen.getByRole('button', { name: 'Close' }))

    expect(onClose).toHaveBeenCalledOnce()
  })

  it('shows a loading state while the cereal is being fetched', () => {
    render(<CerealDetailDialog cereal={cerealFixture} loading onClose={vi.fn()} />)

    expect(screen.getByText('Fetching the good stuff…')).toBeInTheDocument()
  })
})
