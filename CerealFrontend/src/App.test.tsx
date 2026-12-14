import { render, screen, waitFor, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { api } from './api'
import { cerealFixture } from './test/fixtures'
import App from './App'

vi.mock('./api', () => ({
  api: {
    login: vi.fn(),
    getCereals: vi.fn(),
    getCereal: vi.fn(),
    saveCereal: vi.fn(),
    deleteCereal: vi.fn(),
    importCereals: vi.fn(),
    databaseHealth: vi.fn(),
    imageUrl: (id: number) => `/api/cereals/${id}/image`,
  },
}))

describe('App', () => {
  beforeEach(() => {
    sessionStorage.clear()
    vi.mocked(api.getCereals).mockResolvedValue([cerealFixture])
    vi.mocked(api.getCereal).mockResolvedValue(cerealFixture)
    vi.mocked(api.databaseHealth).mockResolvedValue({
      status: 'Connected',
      database: 'CerealDatabase',
    })
  })

  it('lets guests browse public cereals and open cereal details', async () => {
    const user = userEvent.setup()
    render(<App />)

    await user.click(screen.getByRole('button', { name: /Continue without logging in/ }))

    expect(await screen.findByRole('button', { name: /Honey Oats/ })).toBeInTheDocument()
    expect(api.getCereals).toHaveBeenCalledWith()
    expect(within(screen.getByRole('banner')).getByRole('button', { name: 'Sign in' })).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Manage cereals' })).not.toBeInTheDocument()

    await user.click(screen.getByRole('button', { name: /Honey Oats/ }))
    expect(await screen.findByRole('dialog', { name: 'Honey Oats' })).toBeInTheDocument()
  })

  it('uses the saved JWT for the signed-in view and returns to login on sign out', async () => {
    const user = userEvent.setup()
    sessionStorage.setItem('cereal-api-token', 'test-token')
    render(<App />)

    const header = within(screen.getByRole('banner'))
    expect(await header.findByRole('button', { name: 'Sign out' })).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Manage cereals' })).toBeInTheDocument()
    await user.click(header.getByRole('button', { name: 'Sign out' }))

    await waitFor(() => expect(sessionStorage.getItem('cereal-api-token')).toBeNull())
    expect(screen.getByRole('button', { name: /Let me in/ })).toBeInTheDocument()
  })
})
