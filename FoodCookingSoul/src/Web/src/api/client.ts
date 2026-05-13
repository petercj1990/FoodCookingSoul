import type { SfahScore, ConversationResponse } from './types'

const base = '/api'

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const token = sessionStorage.getItem('token')
  const res = await fetch(`${base}${path}`, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init?.headers,
    },
  })
  if (!res.ok) throw new Error(`${res.status} ${res.statusText}`)
  return res.json()
}

export const api = {
  submitRecipe: (body: unknown) =>
    request<{ id: string }>('/recipes', { method: 'POST', body: JSON.stringify(body) }),

  analyzeRecipe: (id: string) =>
    request<SfahScore>(`/recipes/${id}/analyze`, { method: 'POST' }),

  sendConversationMessage: (id: string, message: string | null) =>
    request<ConversationResponse>(`/recipes/${id}/conversation`, {
      method: 'POST',
      body: JSON.stringify({ message }),
    }),
}
