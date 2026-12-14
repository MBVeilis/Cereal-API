import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { cerealFixture } from '../../test/fixtures'
import { ConfirmDeleteDialog } from './ConfirmDeleteDialog'

describe('ConfirmDeleteDialog', () => {
  it('asks for confirmation before deleting the named cereal', async () => {
    const user = userEvent.setup()
    const onConfirm = vi.fn()
    const onCancel = vi.fn()

    render(
      <ConfirmDeleteDialog
        cereal={cerealFixture}
        busy={false}
        error=""
        onCancel={onCancel}
        onConfirm={onConfirm}
      />,
    )
    expect(screen.getByRole('alertdialog')).toHaveTextContent('Honey Oats')
    await user.click(screen.getByRole('button', { name: 'Delete cereal' }))

    expect(onConfirm).toHaveBeenCalledOnce()
    expect(onCancel).not.toHaveBeenCalled()
  })

  it('keeps the confirmation visible when deletion fails', () => {
    render(
      <ConfirmDeleteDialog
        cereal={cerealFixture}
        busy={false}
        error="Delete request failed"
        onCancel={vi.fn()}
        onConfirm={vi.fn()}
      />,
    )

    expect(screen.getByRole('alert')).toHaveTextContent('Delete request failed')
    expect(screen.getByRole('alertdialog')).toBeInTheDocument()
  })
})
