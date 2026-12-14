import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { cerealFixture } from '../../test/fixtures'
import { CerealFilterPanel } from './CerealFilterPanel'

describe('CerealFilterPanel', () => {
  it('submits the selected server filters and client-side name search', async () => {
    const user = userEvent.setup()
    const onSearch = vi.fn()

    render(<CerealFilterPanel allCereals={[cerealFixture]} onSearch={onSearch} onClear={vi.fn()} />)
    await user.type(screen.getByLabelText('Name'), 'Honey')
    await user.selectOptions(screen.getByLabelText('Maker'), 'K')
    await user.selectOptions(screen.getByLabelText('Hot or cold'), 'H')
    await user.selectOptions(screen.getByLabelText('Sort by'), 'rating')
    await user.selectOptions(screen.getByLabelText('Direction'), 'DESC')
    await user.selectOptions(screen.getByLabelText('Nutrient'), 'sugars')
    await user.selectOptions(screen.getByLabelText('Condition'), 'gte')
    await user.type(screen.getByLabelText('Amount'), '8')
    await user.type(screen.getByLabelText('Rating from'), '40')
    await user.click(screen.getByRole('button', { name: /Find my cereal/ }))

    expect(onSearch).toHaveBeenCalledWith(
      expect.objectContaining({
        mfr: 'K',
        type: 'H',
        sortBy: 'rating',
        sortDirection: 'DESC',
        sugars: '8',
        sugarsOperator: 'gte',
        minRating: '40',
      }),
      'Honey',
    )
  })

  it('clears selected values and notifies the page', async () => {
    const user = userEvent.setup()
    const onClear = vi.fn()

    render(<CerealFilterPanel allCereals={[]} onSearch={vi.fn()} onClear={onClear} />)
    await user.type(screen.getByLabelText('Name'), 'Honey')
    await user.click(screen.getByRole('button', { name: 'Clear' }))

    expect(screen.getByLabelText('Name')).toHaveValue('')
    expect(onClear).toHaveBeenCalledOnce()
  })
})
