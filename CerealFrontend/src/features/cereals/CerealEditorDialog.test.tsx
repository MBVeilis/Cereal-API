import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { cerealInputFixture } from '../../test/fixtures'
import { CerealEditorDialog } from './CerealEditorDialog'

describe('CerealEditorDialog', () => {
  it('submits the edited cereal while preserving its existing fields', async () => {
    const user = userEvent.setup()
    const onSave = vi.fn()

    render(
      <CerealEditorDialog
        initialCereal={cerealInputFixture}
        busy={false}
        error=""
        onClose={vi.fn()}
        onSave={onSave}
      />,
    )
    await user.clear(screen.getByLabelText('Name'))
    await user.type(screen.getByLabelText('Name'), 'Honey Oat Crunch')
    await user.click(screen.getByRole('button', { name: 'Save changes' }))

    expect(onSave).toHaveBeenCalledWith({
      ...cerealInputFixture,
      name: 'Honey Oat Crunch',
    })
  })

  it('shows save errors without closing the editor', () => {
    render(
      <CerealEditorDialog
        initialCereal={cerealInputFixture}
        busy={false}
        error="Could not save cereal"
        onClose={vi.fn()}
        onSave={vi.fn()}
      />,
    )

    expect(screen.getByRole('alert')).toHaveTextContent('Could not save cereal')
    expect(screen.getByRole('dialog', { name: 'Update cereal' })).toBeInTheDocument()
  })
})
