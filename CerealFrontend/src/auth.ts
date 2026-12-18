export type UserRole = 'Admin' | 'Editor' | 'User'

export type AuthSession = {
  id: number | null
  username: string
  role: UserRole | null
}

function readJwtClaim(payload: Record<string, unknown>, names: string[]) {
  for (const name of names) {
    const value = payload[name]
    if (typeof value === 'string') return value
  }
  return null
}

export function decodeAuthSession(token: string): AuthSession {
  try {
    const encodedPayload = token.split('.')[1]
    if (!encodedPayload) return { id: null, username: '', role: null }

    const base64 = encodedPayload.replace(/-/g, '+').replace(/_/g, '/')
    const padded = base64.padEnd(Math.ceil(base64.length / 4) * 4, '=')
    const payload = JSON.parse(atob(padded)) as Record<string, unknown>

    const idValue = readJwtClaim(payload, [
      'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier',
      'sub',
    ])
    const username = readJwtClaim(payload, [
      'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name',
      'unique_name',
      'name',
    ]) ?? ''
    const roleValue = readJwtClaim(payload, [
      'http://schemas.microsoft.com/ws/2008/06/identity/claims/role',
      'role',
    ])
    const role: UserRole | null =
      roleValue === 'Admin' || roleValue === 'Editor' || roleValue === 'User'
        ? roleValue
        : null

    return {
      id: idValue && /^\\d+$/.test(idValue) ? Number(idValue) : null,
      username,
      role,
    }
  } catch {
    return { id: null, username: '', role: null }
  }
}
