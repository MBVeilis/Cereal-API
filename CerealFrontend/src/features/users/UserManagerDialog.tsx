import { useEffect, useState, type FormEvent } from 'react'
import { api, type ApiUser, type UserRole } from '../../api'
import './UserManagerDialog.css'
import '../cereals/CerealDialog.css'

type UserManagerDialogProps = {
  token: string
  currentUserId: number | null
  onClose: () => void
  onUpdated: () => void
}

type UserEditor = {
  id: number | null
  username: string
  role: UserRole
  password: string
}

const emptyEditor: UserEditor = {
  id: null,
  username: '',
  role: 'User',
  password: '',
}

export function UserManagerDialog({
  token,
  currentUserId,
  onClose,
  onUpdated,
}: UserManagerDialogProps) {
  const [users, setUsers] = useState<ApiUser[]>([])
  const [editor, setEditor] = useState<UserEditor | null>(null)
  const [deleteTarget, setDeleteTarget] = useState<ApiUser | null>(null)
  const [busy, setBusy] = useState(true)
  const [error, setError] = useState('')

  async function loadUsers() {
    setBusy(true)
    setError('')
    try {
      setUsers(await api.getUsers(token))
    } catch (requestError) {
      setError(requestError instanceof Error ? requestError.message : 'Could not load users.')
    } finally {
      setBusy(false)
    }
  }

  useEffect(() => {
    let active = true
    void api.getUsers(token)
      .then((nextUsers) => {
        if (active) setUsers(nextUsers)
      })
      .catch((requestError: unknown) => {
        if (active) setError(requestError instanceof Error ? requestError.message : 'Could not load users.')
      })
      .finally(() => {
        if (active) setBusy(false)
      })

    return () => {
      active = false
    }
  }, [token])

  function openCreate() {
    setEditor({ ...emptyEditor })
  }

  function openEdit(user: ApiUser) {
    setEditor({ id: user.id, username: user.username, role: user.role, password: '' })
  }

  async function saveUser(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!editor) return

    setBusy(true)
    setError('')
    try {
      if (editor.id === null) {
        await api.createUser({
          username: editor.username,
          password: editor.password,
          role: editor.role,
        }, token)
      } else {
        await api.updateUser(editor.id, {
          username: editor.username,
          role: editor.role,
          password: editor.password || undefined,
        }, token)
      }
      setEditor(null)
      await loadUsers()
      onUpdated()
    } catch (requestError) {
      setError(requestError instanceof Error ? requestError.message : 'Could not save user.')
      setBusy(false)
    }
  }

  async function confirmDelete() {
    if (!deleteTarget) return
    setBusy(true)
    setError('')
    try {
      await api.deleteUser(deleteTarget.id, token)
      setDeleteTarget(null)
      await loadUsers()
      onUpdated()
    } catch (requestError) {
      setError(requestError instanceof Error ? requestError.message : 'Could not delete user.')
      setBusy(false)
    }
  }

  return (
    <div className="modal-backdrop" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose() }}>
      <section className="modal modal--users" role="dialog" aria-modal="true" aria-labelledby="users-title">
        <div className="modal-heading">
          <div><span className="eyebrow">THE STAFF ROOM</span><h2 id="users-title">User management</h2></div>
          <button className="close-button" onClick={onClose} aria-label="Close">×</button>
        </div>

        <div className="user-toolbar">
          <span>{users.length} shelf users</span>
          <button className="button button--primary" disabled={busy} onClick={openCreate}>＋ New user</button>
        </div>

        {error && <div className="alert" role="alert"><span>{error}</span></div>}

        <div className="table-wrap">
          <table>
            <thead><tr><th>Username</th><th>Role</th><th>Created</th><th>Actions</th></tr></thead>
            <tbody>
              {users.map((user) => (
                <tr key={user.id}>
                  <td className="user-name">{user.username}</td>
                  <td><span className={`role-badge role-badge--${user.role.toLowerCase()}`}>{user.role}</span></td>
                  <td>{new Date(user.createdAt).toLocaleDateString()}</td>
                  <td className="table-actions">
                    <button disabled={busy} onClick={() => openEdit(user)}>Edit</button>
                    <button
                      className="delete-action"
                      disabled={busy || user.id === currentUserId}
                      onClick={() => setDeleteTarget(user)}
                    >
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {editor && (
          <form className="user-editor" onSubmit={(event) => void saveUser(event)}>
            <h3>{editor.id === null ? 'Create user' : `Edit ${editor.username}`}</h3>
            <label>
              Username
              <input
                value={editor.username}
                required
                maxLength={50}
                onChange={(event) => setEditor({ ...editor, username: event.target.value })}
              />
            </label>
            <label>
              Role
              <select
                value={editor.role}
                onChange={(event) => setEditor({ ...editor, role: event.target.value as UserRole })}
              >
                <option value="User">User</option>
                <option value="Editor">Editor</option>
                <option value="Admin">Admin</option>
              </select>
            </label>
            <label>
              Password
              <input
                type="password"
                minLength={editor.id === null ? 8 : undefined}
                required={editor.id === null}
                value={editor.password}
                onChange={(event) => setEditor({ ...editor, password: event.target.value })}
              />
              {editor.id !== null && <small>(leave blank to keep current password)</small>}
            </label>
            <div className="user-editor-actions">
              <button type="button" className="button button--outline" onClick={() => setEditor(null)}>Cancel</button>
              <button type="submit" className="button button--primary" disabled={busy}>Save user</button>
            </div>
          </form>
        )}

        {deleteTarget && (
          <div className="user-delete-confirm" role="alertdialog" aria-modal="true" aria-label={`Delete ${deleteTarget.username}`}>
            <p>Delete <strong>{deleteTarget.username}</strong>?</p>
            <div>
              <button className="button button--outline" onClick={() => setDeleteTarget(null)}>Cancel</button>
              <button className="button button--danger" disabled={busy} onClick={() => void confirmDelete()}>Delete user</button>
            </div>
          </div>
        )}
      </section>
    </div>
  )
}
