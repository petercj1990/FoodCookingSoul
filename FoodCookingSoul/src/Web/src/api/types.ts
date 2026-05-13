export interface SfahScore {
  salt: number
  fat: number
  acid: number
  heat: number
}

export interface Recipe {
  id: string
  name: string
  cuisineType?: string
  serves?: number
  notes?: string
  initialScore?: SfahScore
  refinedScore?: SfahScore
  method?: string
}

export interface ConversationResponse {
  assistantMessage: string
  isComplete: boolean
}
