export function Landing() {
  return (
    <main style={{ maxWidth: 720, margin: '0 auto', padding: '4rem 2rem', fontFamily: 'sans-serif' }}>
      <h1 style={{ fontSize: '2.5rem', marginBottom: '0.5rem' }}>FoodCookingSoul</h1>
      <p style={{ fontSize: '1.25rem', color: '#555', marginBottom: '2rem' }}>
        Understand your recipes through the lens of <strong>Salt</strong>, <strong>Fat</strong>,{' '}
        <strong>Acid</strong>, and <strong>Heat</strong> — the four forces behind every great dish.
      </p>
      <p style={{ marginBottom: '3rem', lineHeight: 1.7 }}>
        Enter your recipe, let our analysis map it onto the SFAH compass, then have a conversation
        with our culinary guide to refine your score and document exactly how you cook it.
      </p>
      <div style={{ display: 'flex', gap: '1rem' }}>
        <a href="/auth/google" style={btnStyle('#4285F4')}>Continue with Google</a>
        <a href="/auth/apple" style={btnStyle('#000')}>Continue with Apple</a>
      </div>
    </main>
  )
}

const btnStyle = (bg: string): React.CSSProperties => ({
  display: 'inline-block',
  padding: '0.75rem 1.5rem',
  background: bg,
  color: '#fff',
  borderRadius: 8,
  textDecoration: 'none',
  fontWeight: 600,
})
