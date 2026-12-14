import { useState, type FormEvent } from 'react'
import { Brand } from '../../components/Brand'
import { ShelfArt } from '../../components/ShelfArt'
import './LoginPage.css'

type LoginPageProps = {
  onLogin: (username: string, password: string) => Promise<void>
  onContinueAsGuest: () => void
}

export function LoginPage({ onLogin, onContinueAsGuest }: LoginPageProps) {
  const [username, setUsername] = useState('admin')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [pending, setPending] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setPending(true)
    setError('')
    try {
      await onLogin(username, password)
      setPassword('')
    } catch (loginError) {
      setError(loginError instanceof Error ? loginError.message : 'Something went wrong.')
    } finally {
      setPending(false)
    }
  }

  return (
    <main className="login-page">
      <ShelfArt variant="login" />
      <span className="login-decoration login-decoration--left" aria-hidden="true">✳</span>
      <span className="login-decoration login-decoration--right" aria-hidden="true">✳</span>
      <section className="login-card">
        <Brand className="brand--login" />
        <div className="login-copy">
          <span className="eyebrow">YOUR MORNING, SORTED</span>
          <h1>A little bowl<br />of goodness.</h1>
          <p>Take a seat at the shelf. Sign in to manage your collection or browse as a guest.</p>
        </div>
        <form className="login-form" onSubmit={(event) => void handleSubmit(event)}>
          <label>
            Username
            <input
              autoComplete="username"
              required
              value={username}
              onChange={(event) => setUsername(event.target.value)}
              placeholder="admin"
            />
          </label>
          <label>
            Password
            <input
              autoComplete="current-password"
              required
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="Your password"
            />
          </label>
          {error && <p className="form-error" role="alert">{error}</p>}
          <button className="button button--primary button--wide" disabled={pending}>
            {pending ? 'Setting the table…' : 'Let me in'} <span aria-hidden="true">→</span>
          </button>
        </form>
        <div className="login-divider"><span>OR TAKE A LOOK AROUND</span></div>
        <button className="login-guest-button" type="button" onClick={onContinueAsGuest}>
          Continue without logging in <span aria-hidden="true">→</span>
        </button>
      </section>
    </main>
  )
}
