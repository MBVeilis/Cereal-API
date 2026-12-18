const API_BASE = (import.meta.env.VITE_API_BASE_URL ?? '/api').replace(/\/$/, '')

export type Cereal = {
  id: number
  name: string
  mfr: string
  type: string
  calories: number
  protein: number
  fat: number
  sodium: number
  fiber: number
  carbo: number
  sugars: number
  potass: number
  vitamins: number
  shelf: number
  weight: number
  cups: number
  rating: number
}

export type CerealInput = Omit<Cereal, 'id'> & { id: number }
export type CerealFilters = Record<string, string>

export type UserRole = 'Admin' | 'Editor' | 'User'

export type ApiUser = {
  id: number
  username: string
  role: UserRole
  createdAt: string
  updatedAt: string | null
}

export type CreateUserRequest = {
  username: string
  password: string
  role: UserRole
}

export type UpdateUserRequest = {
  username: string
  role: UserRole
  password?: string
}

type LoginResponse = {
  accessToken: string
  tokenType: string
  expireAt: string
}

async function request<T>(
  path: string,
  options: RequestInit = {},
  token?: string,
): Promise<T> {
  const headers = new Headers(options.headers)
  if (options.body) headers.set('Content-Type', 'application/json')
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const response = await fetch(`${API_BASE}/${path}`, { ...options, headers })
  if (!response.ok) {
    let message = `Request failed (${response.status})`
    try {
      const body: { message?: string; title?: string } = await response.json()
      message = body.message ?? body.title ?? message
    } catch {
      // Some responses, such as a 204, have no JSON body.
    }
    throw new Error(message)
  }

  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

export const api = {
  login: (username: string, password: string) =>
    request<LoginResponse>('auth/login', {
      method: 'POST',
      body: JSON.stringify({ username, password }),
    }),

  getUsers: (token: string) =>
    request<ApiUser[]>('users', {}, token),

  getUser: (id: number, token: string) =>
    request<ApiUser>(`users/${id}`, {}, token),

  createUser: (input: CreateUserRequest, token: string) =>
    request<ApiUser>('users', {
      method: 'POST',
      body: JSON.stringify(input),
    }, token),

  updateUser: (id: number, input: UpdateUserRequest, token: string) =>
    request<ApiUser>(`users/${id}`, {
      method: 'PUT',
      body: JSON.stringify(input),
    }, token),

  deleteUser: (id: number, token: string) =>
    request<void>(`users/${id}`, { method: 'DELETE' }, token),

  getCereals: (filters: CerealFilters = {}) => {
    const query = new URLSearchParams(filters).toString()
    return request<Cereal[]>(`cereals${query ? `?${query}` : ''}`)
  },

  getCereal: (id: number) => request<Cereal>(`cereals/${id}`),

  saveCereal: (cereal: CerealInput, token: string) =>
    request<Cereal>(
      'cereals',
      { method: 'POST', body: JSON.stringify(cereal) },
      token,
    ),

  deleteCereal: (id: number, token: string) =>
    request<void>(`cereals/${id}`, { method: 'DELETE' }, token),

  importCereals: (token: string) =>
    request<{ message: string; imported: number }>(
      'cereals/import',
      { method: 'POST' },
      token,
    ),

  databaseHealth: () =>
    request<{ status: string; database: string }>('health/database'),

  imageUrl: (id: number) => `${API_BASE}/cereals/${id}/image`,
}
