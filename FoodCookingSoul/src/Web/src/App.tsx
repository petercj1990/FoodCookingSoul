import { BrowserRouter, Routes, Route } from 'react-router-dom'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { Landing } from './pages/Landing'
import { RecipeForm } from './pages/RecipeForm'
import { RecipeAnalysis } from './pages/RecipeAnalysis'

const queryClient = new QueryClient()

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<Landing />} />
          <Route path="/recipes/new" element={<RecipeForm />} />
          <Route path="/recipes/:id/analysis" element={<RecipeAnalysis />} />
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  )
}
