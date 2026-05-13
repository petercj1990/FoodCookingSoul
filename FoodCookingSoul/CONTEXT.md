# FoodCookingSoul

A recipe analysis app that maps dishes onto the Salt / Fat / Acid / Heat compass. Chefs enter recipes; the app scores them across four elemental dimensions and visualizes the result before and after a guided LLM interview.

## Language

### People & Accounts

**Chef**:
An individual user account. Every Chef owns one personal Restaurant created automatically on signup.
_Avoid_: User, Consumer, Home Cook

**Restaurant**:
An organizational workspace that owns a Shared Library of Recipes. Every Chef has exactly one personal Restaurant; Chefs can also be members of additional external Restaurants.
_Avoid_: Organization, Team, Account

**Head Chef**:
A Chef with admin rights over a Restaurant. Controls Shared Library curation, invite access, and Restaurant Settings. A personal Restaurant's sole member is always its own Head Chef.
_Avoid_: Admin, Owner, Manager

### Recipes

**Recipe**:
A dish defined by its Recipe Ingredients (each with quantity and unit), Techniques, cuisine type, serving size, and optional notes. Owned by a Restaurant; authored by a Chef.
_Avoid_: Dish, Meal

**Recipe Ingredient**:
An ingredient as it appears on a specific Recipe, including quantity and unit. Distinct from the Ingredient entity in the database, which carries its own SFAH profile.
_Avoid_: Ingredient line, item

**Ingredient**:
A database entity representing a known food item with an associated SFAH profile. Grown automatically via LLM cache when an unknown ingredient is encountered.
_Avoid_: Food, item

**Technique**:
A database entity representing a cooking method with an associated SFAH profile (e.g. caramelizing → Fat + Heat, pickling → Acid).
_Avoid_: Method, step, process

**Shared Library**:
The canonical collection of Recipes belonging to a Restaurant, curated by the Head Chef via the Proposal flow.
_Avoid_: Recipe book, collection

**Proposal**:
A Recipe submitted by a Chef for inclusion in a Restaurant's Shared Library, pending Head Chef approval.
_Avoid_: Submission, request, draft

### Analysis & Scoring

**SFAH Score**:
Four independent 0–1 floats representing how strongly a Recipe expresses Salt, Fat, Acid, and Heat. A Recipe can score high on multiple dimensions simultaneously. Exists in two states: initial (pre-Conversation) and refined (post-Conversation).
_Avoid_: Rating, score, compass score

**Analysis**:
The process of computing a Recipe's initial SFAH Score. Resolves each Ingredient and Technique against DB profiles first; falls back to the LLM for unknowns and caches the result back to the DB.
_Avoid_: Scoring, grading

**Conversation**:
A confidence-driven LLM interview conducted after the initial Analysis. Probes techniques, quantities, and order of operations to refine the SFAH Score and produce a Method. Stops when the score stabilises or the Restaurant's question cap is reached — whichever comes first. The Chef can exit early at any time.
_Avoid_: Chat, dialogue, Q&A

**Method**:
A structured, ordered account of how a Recipe is prepared, built incrementally as a by-product of the Conversation. Not a form the Chef fills in directly.
_Avoid_: Instructions, steps, procedure

### Configuration

**Restaurant Settings**:
Per-Restaurant configuration managed by the Head Chef (or a solo Chef on their personal Restaurant). Controls behaviours including the Conversation question cap.
_Avoid_: Preferences, config, admin panel

## Relationships

- A **Chef** owns exactly one personal **Restaurant** (created on signup)
- A **Chef** can be a member of zero or more additional **Restaurants**
- A **Chef** joins an external **Restaurant** by invitation from a **Head Chef** only
- A **Restaurant** has one or more **Head Chefs**
- A **Restaurant** owns a **Shared Library** of **Recipes**
- A **Recipe** is authored by a **Chef** and owned by a **Restaurant**
- A **Recipe** has one or more **Recipe Ingredients**, each with quantity and unit
- A **Recipe** has exactly one initial **SFAH Score** (from Analysis) and one refined **SFAH Score** (from Conversation)
- A **Chef** submits a **Proposal** to contribute a **Recipe** to a **Restaurant's** Shared Library; a **Head Chef** approves or rejects it
- **Ingredient** and **Technique** DB profiles are seeded at launch and extended automatically via LLM cache

## Example dialogue

> **Dev:** "When a Chef submits a Recipe, does it go straight into the Shared Library?"
> **Head Chef:** "No — it comes in as a Proposal. I review it and decide whether it belongs in our library."
> **Dev:** "What about the Chef's personal Restaurant — does that also use Proposals?"
> **Head Chef:** "No, on a personal Restaurant the Chef is the Head Chef, so they publish directly."

## Flagged ambiguities

- "User" was proposed early — resolved: **Chef** for individuals, **Restaurant** for organizations. "User" is reserved for auth/identity concepts only.
- "Share a recipe" was used loosely — resolved: a Chef submits a **Proposal**; the Head Chef approves it into the **Shared Library**.
