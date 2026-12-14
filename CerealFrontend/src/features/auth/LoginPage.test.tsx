import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { LoginPage } from './LoginPage'

describe('LoginPage', () => {
  it('submits the entered credentials to the login handler', async () => {
    const user = userEvent.setup()
    const onLogin = vi.fn().mockResolvedValue(undefined)

    render(<LoginPage onLogin={onLogin} onContinueAsGuest={vi.fn()} />)
    await user.type(screen.getByLabelText('Password'), 'secret')
    await user.click(screen.getByRole('button', { name: /Let me in/ }))

    expect(onLogin).toHaveBeenCalledWith('admin', 'secret')
  })

  it('offers guest browsing without submitting login credentials', async () => {
    const user = userEvent.setup()
    const onLogin = vi.fn()
    const onContinueAsGuest = vi.fn()

    render(<LoginPage onLogin={onLogin} onContinueAsGuest={onContinueAsGuest} />)
    await user.click(screen.getByRole('button', { name: /Continue without logging in/ }))

    expect(onContinueAsGuest).toHaveBeenCalledOnce()
    expect(onLogin).not.toHaveBeenCalled()
  })

  it('shows errors returned by the login handler', async () => {
    const user = userEvent.setup()
    const onLogin = vi.fn().mockRejectedValue(new Error('Invalid credentials'))

    render(<LoginPage onLogin={onLogin} onContinueAsGuest={vi.fn()} />)
    await user.type(screen.getByLabelText('Password'), 'wrong')
    await user.click(screen.getByRole('button', { name: /Let me in/ }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Invalid credentials')
  })
})
