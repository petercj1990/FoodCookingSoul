import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api } from '../api/client'

export function RecipeForm() {
  const navigate = useNavigate()
  const [name, setName] = useState('')
  const [cuisineType, setCuisineType] = useState('')
  const [serves, setServes] = useState('')
  const [notes, setNotes] = useState('')
  const [ingredients, setIngredients] = useState([{ name: '', quantity: '', unit: '' }])
  const [techniques, setTechniques] = useState([''])
  const [submitting, setSubmitting] = useState(false)

  const addIngredient = () => setIngredients([...ingredients, { name: '', quantity: '', unit: '' }])
  const addTechnique = () => setTechniques([...techniques, ''])

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setSubmitting(true)
    try {
      const { id } = await api.submitRecipe({
        name,
        cuisineType: cuisineType || undefined,
        serves: serves ? Number(serves) : undefined,
        notes: notes || undefined,
        ingredients: ingredients.map(i => ({
          ingredientName: i.name,
          quantity: parseFloat(i.quantity),
          unit: i.unit,
        })),
        techniqueNames: techniques.filter(Boolean),
      })
      navigate(`/recipes/${id}/analysis`)
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <main style={{ maxWidth: 640, margin: '0 auto', padding: '2rem', fontFamily: 'sans-serif' }}>
      <h2>New Recipe</h2>
      <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
        <input placeholder="Recipe name" value={name} onChange={e => setName(e.target.value)} required />
        <input placeholder="Cuisine type (optional)" value={cuisineType} onChange={e => setCuisineType(e.target.value)} />
        <input placeholder="Serves (optional)" type="number" value={serves} onChange={e => setServes(e.target.value)} />

        <fieldset style={{ border: '1px solid #ddd', borderRadius: 8, padding: '1rem' }}>
          <legend>Ingredients</legend>
          {ingredients.map((ing, i) => (
            <div key={i} style={{ display: 'flex', gap: 8, marginBottom: 8 }}>
              <input placeholder="Ingredient" value={ing.name} onChange={e => {
                const next = [...ingredients]; next[i].name = e.target.value; setIngredients(next)
              }} style={{ flex: 2 }} />
              <input placeholder="Qty" type="number" value={ing.quantity} onChange={e => {
                const next = [...ingredients]; next[i].quantity = e.target.value; setIngredients(next)
              }} style={{ flex: 1 }} />
              <input placeholder="Unit" value={ing.unit} onChange={e => {
                const next = [...ingredients]; next[i].unit = e.target.value; setIngredients(next)
              }} style={{ flex: 1 }} />
            </div>
          ))}
          <button type="button" onClick={addIngredient}>+ Add ingredient</button>
        </fieldset>

        <fieldset style={{ border: '1px solid #ddd', borderRadius: 8, padding: '1rem' }}>
          <legend>Techniques</legend>
          {techniques.map((t, i) => (
            <input key={i} placeholder="e.g. caramelizing, braising" value={t} onChange={e => {
              const next = [...techniques]; next[i] = e.target.value; setTechniques(next)
            }} style={{ display: 'block', marginBottom: 8, width: '100%' }} />
          ))}
          <button type="button" onClick={addTechnique}>+ Add technique</button>
        </fieldset>

        <textarea placeholder="Notes (optional)" value={notes} onChange={e => setNotes(e.target.value)} rows={3} />
        <button type="submit" disabled={submitting}>{submitting ? 'Submitting…' : 'Submit Recipe'}</button>
      </form>
    </main>
  )
}
