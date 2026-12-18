import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { api } from '../../api'
import { UserManagerDialog } from './UserManagerDialog'

vi.mock('../../api', () => ({
  api: {
    getUsers: vi.fn(),
    createUser: vi.fn(),
    updateUser: vi.fn(),
    deleteUser: vi.fn(),
  },
}))

describe('UserManagerDialog', () => {
  beforeEach(() => {
    vi.mocked(api.getUsers).mockResolvedValue([
      {
        id: 1,
        username: 'admin',
        role: 'Admin',
        createdAt: '2026-01-01T00:00:00Z',
        updatedAt: null,
      },
    ])
  })

  it('loads and shows users', async () => {
    render(
      <UserManagerDialog
        token="token"
        currentUserId={1}
        onClose={vi.fn()}
        onUpdated={vi.fn()}
      />,
    )

    expect(await screen.findByText('admin')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Delete' })).toBeDisabled()
  })

  it('creates a user with the selected role', async () => {
    const user = userEvent.setup()
    vi.mocked(api.createUser).mockResolvedValue({
      id: 2,
      username: 'editor',
      role: 'Editor',
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: null,
    })

    render(
      <UserManagerDialog
        token="token"
        currentUserId={1}
        onClose={vi.fn()}
        onUpdated={vi.fn()}
      />,
    )

    await user.click(await screen.findByRole('button', { name: /New user/ }))
    await user.type(screen.getByLabelText('Username'), 'editor')
    await user.type(screen.getByLabelText(/Password/), 'secret123')
    await user.selectOptions(screen.getByLabelText('Role'), 'Editor')
    await user.click(screen.getByRole('button', { name: 'Save user' }))

    await waitFor(() => {
      expect(api.createUser).toHaveBeenCalledWith({
        username: 'editor',
        password: 'secret123',
        role: 'Editor',
      }, 'token')
    })
  })
})
