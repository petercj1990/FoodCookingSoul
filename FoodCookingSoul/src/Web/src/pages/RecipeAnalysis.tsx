import { useState, useEffect } from 'react'
import { useParams } from 'react-router-dom'
import { api } from '../api/client'
import { SfahCompass } from '../components/SfahCompass/SfahCompass'
import type { SfahScore } from '../api/types'

export function RecipeAnalysis() {
  const { id } = useParams<{ id: string }>()
  const [initialScore, setInitialScore] = useState<SfahScore | null>(null)
  const [refinedScore, setRefinedScore] = useState<SfahScore | null>(null)
  const [message, setMessage] = useState('')
  const [history, setHistory] = useState<{ role: 'assistant' | 'user'; text: string }[]>([])
  const [conversationDone, setConversationDone] = useState(false)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    if (!id) return
    api.analyzeRecipe(id).then(score => {
      setInitialScore(score)
      setLoading(false)
      return api.sendConversationMessage(id, null)
    }).then(res => {
      setHistory([{ role: 'assistant', text: res.assistantMessage }])
      if (res.isComplete) setConversationDone(true)
    })
  }, [id])

  const sendMessage = async () => {
    if (!id || !message.trim()) return
    const userMsg = message
    setMessage('')
    setHistory(h => [...h, { role: 'user', text: userMsg }])
    const res = await api.sendConversationMessage(id, userMsg)
    setHistory(h => [...h, { role: 'assistant', text: res.assistantMessage }])
    if (res.isComplete) {
      setConversationDone(true)
      const updated = await api.analyzeRecipe(id)
      setRefinedScore(updated)
    }
  }

  if (loading) return <p style={{ padding: '2rem', fontFamily: 'sans-serif' }}>Analysing…</p>

  return (
    <main style={{ maxWidth: 800, margin: '0 auto', padding: '2rem', fontFamily: 'sans-serif' }}>
      <h2>Recipe Analysis</h2>
      {initialScore && (
        <div style={{ textAlign: 'center', margin: '2rem 0' }}>
          <SfahCompass initial={initialScore} refined={refinedScore ?? undefined} />
        </div>
      )}

      <div style={{ border: '1px solid #eee', borderRadius: 8, padding: '1rem', marginBottom: '1rem', maxHeight: 360, overflowY: 'auto' }}>
        {history.map((m, i) => (
          <div key={i} style={{ marginBottom: 12, textAlign: m.role === 'user' ? 'right' : 'left' }}>
            <span style={{
              display: 'inline-block', padding: '8px 12px', borderRadius: 12,
              background: m.role === 'user' ? '#4A90D9' : '#f0f0f0',
              color: m.role === 'user' ? '#fff' : '#333',
              maxWidth: '80%',
            }}>{m.text}</span>
          </div>
        ))}
      </div>

      {!conversationDone && (
        <div style={{ display: 'flex', gap: 8 }}>
          <input
            value={message} onChange={e => setMessage(e.target.value)}
            onKeyDown={e => e.key === 'Enter' && sendMessage()}
            placeholder="Answer the question…"
            style={{ flex: 1 }}
          />
          <button onClick={sendMessage}>Send</button>
        </div>
      )}
      {conversationDone && refinedScore && (
        <p style={{ color: '#7ED321', fontWeight: 600 }}>Analysis complete — your refined score is shown above.</p>
      )}
    </main>
  )
}
