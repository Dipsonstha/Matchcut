# MatchCut

**Stop searching. Start watching.**

MatchCut is a decision layer for movie streaming — a fast, calm way to decide
what to watch, solo or with a group, across every service you already
subscribe to. This repo is the frontend, built from a PRD, a UI/UX design
spec, and Figma mockups.

## Stack

- **Next.js 15** (App Router) + **TypeScript** (strict)
- **Tailwind CSS v4** — design tokens defined once in `src/app/globals.css`
- **shadcn/ui** (Radix primitives + CVA variants)
- **Framer Motion** — wipe-reveal splash, staggered list entrances, accordion
  expand, countdown depletion, spring pop-ins
- **Zustand** — persisted stores for onboarding/user state, watchlist, and
  settings; an ephemeral store for the simulated group session

## Getting started

```bash
npm install
npm run dev
```

Open [http://localhost:3000](http://localhost:3000). The app starts at the
Splash screen and routes to onboarding or Home depending on persisted state
(clear site data / localStorage to see onboarding again).

Other scripts:

```bash
npm run build         # production build
npm run lint          # ESLint
npm run format        # Prettier (writes)
npm run format:check  # Prettier (check only)
```

## Data layer: mock today, TMDb-ready by design

The app currently runs entirely on local mock data shaped to match TMDb's
real API responses, so swapping in the live API later is a small, contained
change rather than a rewrite:

- `src/types/tmdb.ts` — raw TMDb response shapes (snake_case, matching the
  real API docs).
- `src/lib/mock/catalog.ts` — a curated set of real, well-known films,
  hand-entered in that exact raw shape (this is what a real
  `fetch("https://api.themoviedb.org/3/...")` would return).
- `src/lib/mock/signals.ts` — MatchCut-only signals no TMDb response would
  ever contain (baseline taste affinity, completion rate, content
  descriptors, streaming availability). In a real backend these would come
  from your own recommendation service, not TMDb.
- `src/lib/adapters/tmdb.ts` — maps the raw TMDb shape to the app's internal
  camelCase domain model (`src/types/movie.ts`).
- `src/lib/data/movies.ts` — the repository every screen actually calls
  (`getRecommendations`, `getMovieById`, ...). **This is the one file that
  changes** when swapping to the real API — replace the in-memory join over
  the mock catalog with real `fetch` calls; every calling component keeps
  working unchanged.

To go live: get a free API key at
[themoviedb.org](https://www.themoviedb.org/settings/api), add
`images.remotePatterns` for `image.tmdb.org` to `next.config.ts`, and point
`lib/data/movies.ts` at the real endpoints.

### Watch Confidence Score

A movie's score is computed, not hardcoded — see
`src/lib/matchcut/confidence.ts`. It blends taste match (50%, adjusted by
genre overlap with your chosen favorites and the selected mood), completion
rate (30%), and runtime fit (20%, a soft bias toward your time budget rather
than a hard filter — so a tight time budget narrows the shortlist without
ever emptying it).

## Screens

Every screen from the PRD (Section 9, wireframe descriptions) is implemented:

| Screen                                  | Route                   |
| --------------------------------------- | ----------------------- |
| Splash                                  | `/`                     |
| Onboarding — Streaming Services         | `/onboarding/services`  |
| Onboarding — Favorite Movies            | `/onboarding/favorites` |
| Home / Quick Filter                     | `/home`                 |
| Recommendation Results                  | `/results`              |
| Movie Detail                            | `/movie/[id]`           |
| Group Quick Pick (lobby/voting/results) | `/group`                |
| Post-Watch Feedback (FR-7)              | bottom sheet, any tab   |
| Watchlist                               | `/watchlist`            |
| Profile                                 | `/profile`              |

The Streaming Services and Taste Profile onboarding screens double as their
own "edit" screens when reopened from Profile. Post-Watch Feedback isn't a
route — it's a dismissible bottom sheet (`components/matchcut/post-watch-feedback-sheet.tsx`)
that surfaces the next time you land on a tab screen after tapping "Watch on
[Service]," per the PRD's trigger description. It wasn't in the Figma
mockups (only in the PRD's wireframe list), so it's built directly against
the existing design tokens rather than a specific mock.

## Notable implementation decisions

- **Responsive shell, not a phone mockup.** The Figma frames are fixed at
  390×844. `src/components/layout/app-shell.tsx` renders full-bleed on mobile
  (pixel-matching the design) and becomes a centered, bordered column on
  larger viewports, rather than faking a literal phone bezel.
- **Group Quick Pick is simulated**, single-browser multiplayer: a join code
  is generated locally, two simulated participants "join" and vote on
  staggered timers, and tie-breaks resolve via Watch Confidence Score — all
  client-side, since there's no backend in this phase.
- **Dark-only theme.** MatchCut's visual direction is dark-first by design;
  there's a single token set in `globals.css`, no light-mode toggle.
