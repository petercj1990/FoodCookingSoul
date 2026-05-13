# Ingredient and Technique DB grows via LLM cache, not manual curation

The app ships with a seeded set of Ingredient and Technique SFAH profiles. When Analysis encounters an unknown ingredient or technique, it falls back to the LLM for a score and caches the result back to the database. There is no curation UI at launch.

## Considered Options

- **Static seed only** — fast and consistent, but the long tail of exotic ingredients always falls back to the LLM with no learning
- **Manual curation UI** — gives editorial control but adds significant build cost and ongoing maintenance burden before product-market fit
- **LLM cache (chosen)** — the DB enriches itself automatically through real usage; a curation UI can be layered on later if quality control becomes a concern
