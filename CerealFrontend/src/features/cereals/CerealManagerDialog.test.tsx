import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { cerealFixture } from '../../test/fixtures'
import { CerealManagerDialog } from './CerealManagerDialog'

describe('CerealManagerDialog', () => {
  it('passes the selected cereal to the delete confirmation flow', async () => {
    const user = userEvent.setup()
    const onDelete = vi.fn()

    render(
      <CerealManagerDialog
        cereals={[cerealFixture]}
        busy={false}
        canImport
        onClose={vi.fn()}
        onAdd={vi.fn()}
        onEdit={vi.fn()}
        onSelect={vi.fn()}
        onDelete={onDelete}
        onImport={vi.fn()}
      />,
    )
    await user.click(screen.getByRole('button', { name: 'Delete' }))

    expect(onDelete).toHaveBeenCalledWith(cerealFixture)
  })

  it('disables import while another management action is running', () => {
    render(
      <CerealManagerDialog
        cereals={[]}
        busy
        canImport
        onClose={vi.fn()}
        onAdd={vi.fn()}
        onEdit={vi.fn()}
        onSelect={vi.fn()}
        onDelete={vi.fn()}
        onImport={vi.fn()}
      />,
    )

    expect(screen.getByRole('button', { name: /Import CSV/ })).toBeDisabled()
  })
})
