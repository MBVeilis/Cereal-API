import { useEffect, useMemo, useState } from 'react'
import { Brand } from './components/Brand'
import { LoginPage } from './features/auth/LoginPage'
import { CerealCard } from './features/cereals/CerealCard'
import { CerealDetailDialog } from './features/cereals/CerealDetailDialog'
import { CerealEditorDialog } from './features/cereals/CerealEditorDialog'
import { CerealFilterPanel } from './features/cereals/CerealFilterPanel'
import { CerealManagerDialog } from './features/cereals/CerealManagerDialog'
import { ConfirmDeleteDialog } from './features/cereals/ConfirmDeleteDialog'
import { ShelfArt } from './components/ShelfArt'
import { UserManagerDialog } from './features/users/UserManagerDialog'
import { emptyCereal } from './features/cereals/cerealFields'
import { api, type Cereal, type CerealFilters, type CerealInput } from './api'
import { decodeAuthSession, type AuthSession } from './auth'
import './App.css'
import './styles/ui.css'

const TOKEN_KEY = 'cereal-api-token'

type ConnectionStatus = 'checking' | 'connected' | 'offline'

function getErrorMessage(error: unknown) {
  return error instanceof Error ? error.message : 'Something went wrong.'
}

function App() {
  const [token, setToken] = useState(() => sessionStorage.getItem(TOKEN_KEY))
  const [authSession, setAuthSession] = useState<AuthSession | null>(() => {
    const savedToken = sessionStorage.getItem(TOKEN_KEY)
    return savedToken ? decodeAuthSession(savedToken) : null
  })
  const [guestMode, setGuestMode] = useState(false)
  const [cereals, setCereals] = useState<Cereal[]>([])
  const [allCereals, setAllCereals] = useState<Cereal[]>([])
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')
  const [health, setHealth] = useState<ConnectionStatus>('checking')
  const [searchName, setSearchName] = useState('')
  const [managerOpen, setManagerOpen] = useState(false)
  const [usersOpen, setUsersOpen] = useState(false)
  const [editing, setEditing] = useState<CerealInput | null>(null)
  const [deletingCereal, setDeletingCereal] = useState<Cereal | null>(null)
  const [deleteError, setDeleteError] = useState('')
  const [selectedCereal, setSelectedCereal] = useState<Cereal | null>(null)
  const [detailLoading, setDetailLoading] = useState(false)

  useEffect(() => {
    if (!notice) return

    const timeoutId = window.setTimeout(() => setNotice(''), 4000)
    return () => window.clearTimeout(timeoutId)
  }, [notice])

  async function loadCereals(filters: CerealFilters = {}) {
    setLoading(true)
    setError('')
    try {
      const results = await api.getCereals(filters)
      setCereals(results)
      if (Object.keys(filters).length === 0) setAllCereals(results)
    } catch (requestError) {
      setError(getErrorMessage(requestError))
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    if (!token && !guestMode) return

    let active = true
    void api.getCereals()
      .then((results) => {
        if (!active) return
        setCereals(results)
        setAllCereals(results)
      })
      .catch((requestError: unknown) => {
        if (active) setError(getErrorMessage(requestError))
      })
      .finally(() => {
        if (active) setLoading(false)
      })
    void api.databaseHealth()
      .then(() => { if (active) setHealth('connected') })
      .catch(() => { if (active) setHealth('offline') })

    return () => { active = false }
  }, [token, guestMode])

  async function handleLogin(username: string, password: string) {
    const result = await api.login(username, password)
    sessionStorage.setItem(TOKEN_KEY, result.accessToken)
    setAuthSession(decodeAuthSession(result.accessToken))
    setGuestMode(false)
    setLoading(true)
    setToken(result.accessToken)
  }

  function handleLogout() {
    if (!token) {
      setGuestMode(false)
      setCereals([])
      setAllCereals([])
      setLoading(false)
      return
    }

    sessionStorage.removeItem(TOKEN_KEY)
    setToken(null)
    setAuthSession(null)
    setGuestMode(false)
    setCereals([])
    setAllCereals([])
    setHealth('checking')
    setLoading(false)
    setSearchName('')
    setManagerOpen(false)
    setUsersOpen(false)
    setEditing(null)
    setDeletingCereal(null)
    setDeleteError('')
    setSelectedCereal(null)
    setError('')
    setNotice('')
  }

  function handleSearch(filters: CerealFilters, name: string) {
    setSearchName(name)
    void loadCereals(filters)
  }

  function handleClearSearch() {
    setSearchName('')
    void loadCereals()
  }

  function handleContinueAsGuest() {
    setGuestMode(true)
    setLoading(true)
  }

  async function openDetails(cereal: Cereal) {
    setDetailLoading(true)
    setSelectedCereal(cereal)
    try {
      setSelectedCereal(await api.getCereal(cereal.id))
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setSelectedCereal(null)
    } finally {
      setDetailLoading(false)
    }
  }

  function startEditing(cereal?: Cereal) {
    setEditing(cereal ? { ...cereal } : { ...emptyCereal })
  }

  async function handleSaveCereal(cereal: CerealInput) {
    if (!token || !canManageCereals) return
    setBusy(true)
    setError('')
    try {
      const saved = await api.saveCereal(cereal, token)
      setNotice(cereal.id ? `${saved.name} updated.` : `${saved.name} added to the pantry.`)
      setEditing(null)
      setManagerOpen(false)
      await loadCereals()
    } catch (requestError) {
      setError(getErrorMessage(requestError))
    } finally {
      setBusy(false)
    }
  }

  function requestDeleteCereal(cereal: Cereal) {
    setDeleteError('')
    setDeletingCereal(cereal)
  }

  async function confirmDeleteCereal() {
    if (!token || !canManageCereals || !deletingCereal) return
    setBusy(true)
    setDeleteError('')
    try {
      await api.deleteCereal(deletingCereal.id, token)
      setNotice(`${deletingCereal.name} deleted.`)
      setDeletingCereal(null)
      await loadCereals()
    } catch (requestError) {
      setDeleteError(getErrorMessage(requestError))
    } finally {
      setBusy(false)
    }
  }

  async function handleImportCereals() {
    if (!token || !isAdmin) return
    setBusy(true)
    setError('')
    try {
      const result = await api.importCereals(token)
      setNotice(`${result.imported} cereals imported successfully.`)
      await loadCereals()
    } catch (requestError) {
      setError(getErrorMessage(requestError))
    } finally {
      setBusy(false)
    }
  }

  const visibleCereals = useMemo(() => {
    const search = searchName.trim().toLocaleLowerCase()
    return search
      ? cereals.filter((cereal) => cereal.name.toLocaleLowerCase().includes(search))
      : cereals
  }, [cereals, searchName])

  const isAdmin = authSession?.role === 'Admin'
  const canManageCereals =
    authSession?.role === 'Admin' || authSession?.role === 'Editor'

  if (!token && !guestMode) {
    return <LoginPage onLogin={handleLogin} onContinueAsGuest={handleContinueAsGuest} />
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <Brand />
        <nav className="topbar-actions" aria-label="Main actions">
          {guestMode && <span className="guest-badge">Browsing as guest</span>}
          {token && authSession?.role && (
            <span className={`role-badge role-badge--${authSession.role.toLowerCase()}`}>
              {authSession.username || authSession.role} · {authSession.role}
            </span>
          )}
          <span className={`connection connection--${health}`}>
            <i />
            {health === 'connected' ? 'Shelf connected' : health === 'offline' ? 'Shelf offline' : 'Checking shelf'}
          </span>
          {canManageCereals && <button className="button button--outline" onClick={() => setManagerOpen(true)}>Manage cereals</button>}
          {isAdmin && <button className="button button--outline" onClick={() => setUsersOpen(true)}>Manage users</button>}
          <button className="account-action" onClick={handleLogout}>
            <span className="account-arrow" aria-hidden="true">{token ? '↗' : '→'}</span>
            <span>{token ? 'Sign out' : 'Sign in'}</span>
          </button>
        </nav>
      </header>

      <main>
        <section className="hero">
          <div className="hero-copy">
            <span className="eyebrow"><span className="sun-icon">☀</span> GOOD MORNING, CEREAL LOVER</span>
            <h1>Find your <em>happy</em><br />breakfast.</h1>
            <p>A whole pantry of feel-good bowls. Find your next favourite by the things that matter to you.</p>
            <a className="hero-link" href="#pantry">Explore the pantry <span aria-hidden="true">↓</span></a>
          </div>
          <div className="hero-art" aria-hidden="true">
            <ShelfArt variant="hero" />
            <div className="hero-caption">A good day<br />starts here.</div>
          </div>
          <div className="hero-stats">
            <div><strong>{allCereals.length}</strong><span>cereals in the pantry</span></div>
            <span className="stat-divider" />
            <div><strong>100%</strong><span>breakfast energy</span></div>
          </div>
        </section>

        <section className="pantry-section" id="pantry">
          <div className="section-heading">
            <div>
              <span className="eyebrow">THE GOOD STUFF</span>
              <h2>Explore the pantry<span className="heading-period">.</span></h2>
            </div>
            {canManageCereals && (
              <button className="button button--primary" onClick={() => setManagerOpen(true)}>
                <span aria-hidden="true">＋</span> Add a cereal
              </button>
            )}
          </div>

          {!guestMode && (
            <CerealFilterPanel
              allCereals={allCereals}
              onSearch={handleSearch}
              onClear={handleClearSearch}
            />
          )}

          {error && (
            <div className="alert" role="alert">
              <span>{error}</span>
              <button onClick={() => setError('')} aria-label="Dismiss error">×</button>
            </div>
          )}
          {notice && (
            <div className="notice" role="status">
              <span>{notice}</span>
              <button onClick={() => setNotice('')} aria-label="Dismiss notice">×</button>
            </div>
          )}

          <div className="results-bar">
            <p><strong>{visibleCereals.length}</strong> cereals worth waking up for</p>
            <span>All the crunch, none of the guesswork</span>
          </div>
          {loading ? (
            <div className="empty-state"><span className="loading-bowl">🥣</span><p>Setting out the cereal…</p></div>
          ) : visibleCereals.length ? (
            <div className="cereal-grid">
              {visibleCereals.map((cereal, index) => (
                <CerealCard
                  key={cereal.id}
                  cereal={cereal}
                  index={index}
                  onSelect={guestMode ? undefined : openDetails}
                />
              ))}
            </div>
          ) : (
            <div className="empty-state">
              <span aria-hidden="true">🥄</span>
              <h3>No cereal in this bowl.</h3>
              <p>Try clearing a filter or searching for something else.</p>
            </div>
          )}
        </section>
      </main>

      <footer className="footer">
        <Brand />
        <span>Made for brighter mornings.</span>
        <button onClick={handleLogout}>{token ? 'Sign out' : 'Sign in'}</button>
      </footer>

      {managerOpen && (
        <CerealManagerDialog
          cereals={allCereals}
          busy={busy}
          canImport={isAdmin}
          onClose={() => setManagerOpen(false)}
          onAdd={() => startEditing()}
          onEdit={startEditing}
          onSelect={openDetails}
          onDelete={requestDeleteCereal}
          onImport={handleImportCereals}
        />
      )}
      {editing && (
        <CerealEditorDialog
          initialCereal={editing}
          busy={busy}
          error={error}
          onClose={() => setEditing(null)}
          onSave={handleSaveCereal}
        />
      )}
      {selectedCereal && (
        <CerealDetailDialog
          key={selectedCereal.id}
          cereal={selectedCereal}
          loading={detailLoading}
          onClose={() => setSelectedCereal(null)}
        />
      )}
      {deletingCereal && (
        <ConfirmDeleteDialog
          cereal={deletingCereal}
          busy={busy}
          error={deleteError}
          onCancel={() => {
            setDeletingCereal(null)
            setDeleteError('')
          }}
          onConfirm={() => void confirmDeleteCereal()}
        />
      )}
      {usersOpen && token && (
        <UserManagerDialog
          token={token}
          currentUserId={authSession?.id ?? null}
          onClose={() => setUsersOpen(false)}
          onUpdated={() => void loadCereals()}
        />
      )}
    </div>
  )
}

export default App
