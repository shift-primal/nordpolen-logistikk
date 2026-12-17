# Frontend frame

Status: agreed by the team 15.12.2026 (frost-blue accent, compact card grid, view owners). Christmas red added 16.12.2026.

The shared frame every page builds on: layout, navigation, colors, shared components and how pages fetch data. The goal is that each of us can build our own page without touching the others' files, and that every page looks like it belongs to the same app.

## Goal and limits

- **Done when:** a new page fits into the frame without its own layout styling, and all three of us can explain how the frame works.
- **Look:** a calm, dark admin tool. Frost blue marks everything clickable, and a deep Christmas red gives the header some Christmas feel. A fuller Christmas theme can come later if we have time.
- **Screens:** works from a 320 px phone to a 3440 px ultrawide. We test at 320, 768, 1024, 1280, 1600 and 1920 px, plus 3440 px if someone has the screen.
- **UI text** is Norwegian (`<html lang="nb">`, PR #18); code, file names and comments are English.
- **Out of scope:** light theme, search and filter, edit and delete in the UI. Each can be added later without changing the frame.

## Routes

| Path | Name | View | Title (`meta.title`) | Issue |
| --- | --- | --- | --- | --- |
| `/` | `dashboard` | `DashboardView.vue` | Oversikt | #40 |
| `/children` | `children` | `ChildListView.vue` | Barn | #4 |
| `/children/new` | `child-new` | `ChildCreateView.vue` | Registrer barn | #3 |
| `/children/:id` | `child` | `ChildDetailView.vue` | Barn | #5, later #6 and #7 |
| `/:pathMatch(.*)*` | `not-found` | `NotFoundView.vue` | Fant ikke siden | frame |

- All views are lazy-loaded. Vue Router ranks the static `/children/new` above the dynamic `/children/:id`, and the catch-all lowest, so the order in the array doesn't matter.
- The frame PR adds every route above with a placeholder view (just `PageHeader` with the title). After that, round 1 never needs to touch `router/index.ts`, and each of us only edits our own view file.
- **Route changes are announced:** `router.afterEach` sets `document.title` to `<meta.title> | Nordpolen Logistikk` and, on every navigation except the first page load, moves focus to the page's `<h1>` after `nextTick`. Without this, a screen reader user who clicks "Registrer barn" gets no sign that the page changed.

## Layout

```
App.vue
├── skip link "Hopp til innhold"
├── AppHeader      brand + nav
├── <main id="main">
│   └── <RouterView />
└── status region  (role="status", always in the DOM)
```

- **`App.vue`** holds the skip link, the header, `<main>` and one status region. `<main>` has side padding (`px-4`, `md:px-6`, `lg:px-8`) and **no max width**, so wide screens get more columns instead of empty gutters. Text blocks and forms carry their own caps (forms about 40rem, running text about 70ch).
- **Skip link** is `sr-only` until it gets focus (`focus:not-sr-only`), then shows at the top left.
- **`AppHeader.vue`** has a 4 px Christmas-red band along its top edge (`border-t-4 border-brand`) and shows the brand "Nordpolen Logistikk" (links to `/`, the dashboard) and the nav links "Oversikt", "Barn" and "Registrer barn". At 320 px the brand sits on the first row and the nav wraps below it; from 768 px they share one row. With two or three links we don't need a hamburger menu. Brand and nav links are at least 44 px tall (`min-h-11`).
- **Active link:** `RouterLink` sets `aria-current="page"` on the exact match, and we style `nav [aria-current="page"]`. The selector is scoped to the nav because the brand also links to `/` and gets the same attribute there.
- **Pages** start with `PageHeader` (the page's `<h1>` with `tabindex="-1"` so focus can land on it, plus an optional action like "Registrer barn" on the list page). `PageHeader` always renders above the loading, error and empty states, so the `<h1>` exists while data loads.

Column guidance for pages (each page owner decides the details):

- **Child list:** compact cards in a grid, so many children fit on one screen. 1 column on mobile, 2 from 768 px, 3 from 1024 px, 4 from 1600 px, 5 from 1920 px. Card text gets `min-w-0` and `break-words` so a long name can't overflow at 320 px. If the grid gets hard to scan with many children, we switch to a table.
- **Child detail:** one column on mobile; from 1024 px the child's info on the left and events on the right.
- **Forms:** one column, max width about 40rem.

## Colors and tokens

Semantic tokens live in `src/assets/main.css` and map to Tailwind's built-in palette, so we write `bg-surface` instead of `bg-slate-900` and can change a color in one place.

```css
@import 'tailwindcss';

@theme inline {
	--color-bg: var(--color-slate-950);
	--color-surface: var(--color-slate-900);
	--color-border: var(--color-slate-800);
	--color-border-strong: var(--color-slate-500);
	--color-text: var(--color-slate-100);
	--color-text-muted: var(--color-slate-400);
	--color-accent: var(--color-sky-400);
	--color-accent-hover: var(--color-sky-300);
	--color-brand: var(--color-red-800);
	--color-nice: var(--color-emerald-400);
	--color-review: var(--color-amber-400);
	--color-naughty: var(--color-rose-400);
}
```

- **Accent (frost blue)** is for everything clickable: primary buttons, links, focus rings. Text on a primary button is `text-bg` (dark on light blue). White text on `sky-400` fails contrast.
- **Borders:** `border` (slate-800) is for decorative dividers only. Inputs and secondary buttons use `border-strong` (slate-500), because a control's outline needs at least 3:1 against its background.
- **Brand (deep Christmas red)** lives only in the header: the red band along the top and the brand mark, a red tile with a light snowflake or star drawn in CSS or as our own inline SVG with `aria-hidden="true"`. No images from the web. Red is a filled surface with light text or icons on it, never text on the dark background (only 2.4:1 there). Red never appears inside `<main>` or on buttons, so on a page red always means "Slem" or an error.
- **Status colors:** green for Snill, amber for Under vurdering, red for Slem. The badge always shows the word too, never just the color.
- **Focus:** a visible `outline` (`outline-2 outline-offset-2 outline-accent`), not a `ring`. Rings are box shadows, which disappear in Windows high contrast mode.
- **Contrast (measured from Tailwind 4.3.5's palette):** text 18.4:1 on bg and 16.3:1 on surface, muted text 7.7 and 6.8, accent 9.2 and 8.2, text on brand 7.6, status colors on surface 6.2 to 10.4, button text on accent 9.2, `border-strong` 3.7 on surface. New color pairs get checked before use.

## Shared components

All in `src/components/`. Each one does one thing.

| Component | Props and slots | Used by |
| --- | --- | --- |
| `AppHeader.vue` | none | `App.vue` |
| `PageHeader.vue` | `title`; default slot for actions | every view |
| `LoadingState.vue` | `label` (default "Laster …") | views that fetch |
| `ErrorState.vue` | `message`, `retry` (boolean, default true); emits `retry` | views that fetch |
| `EmptyState.vue` | `message`; default slot for an action | list views |
| `FormField.vue` | `label`, `id`, `error`; scoped default slot for the input | register form, event form (#6) |
| `StatusBadge.vue` | `status` (`Nice`, `UnderReview`, `Naughty`) | list and detail (#7) |

- **Buttons** are CSS classes, not a component, so the same look works on both `<button>` and `RouterLink`: `.btn` plus `.btn-primary` or `.btn-secondary`, defined in `@layer components` in `main.css` so utilities can still override them.
- **Controls are 44 px tall**: buttons, inputs, selects and nav links. Controls side by side share one height and one bottom edge.
- **`LoadingState`** is visual only. Announcing "Laster …" on every fetch is noise.
- **`ErrorState`** has `role="alert"`, so the error is read once when it appears. With `retry` off it shows no "Prøv igjen" button (used for "Fant ikke barnet").
- **Confirmations** ("Emma er registrert") go to the status region in `App.vue` through a small `announce(message)` helper in `src/utils/announce.ts`. That region is in the DOM from page load, outside `<RouterView>`, so screen readers pick up the change. Regions that appear together with their text are often not read.
- **`FormField`** renders `<label :for="id">`, the error text as `<p :id="`${id}-error`">`, and passes `id`, `describedby` and `invalid` to its slot. The caller binds them on the input: `<FormField v-slot="{ id, describedby, invalid }" ...><input :id="id" :aria-describedby="describedby" :aria-invalid="invalid" required /></FormField>`. Then the link between field and error can't be forgotten.
- **`StatusBadge`** is built in #7; the frame only reserves the name and the props.

## Data fetching

```
src/
├── types/child.ts        Child, ChildInput
├── services/api.ts       request<T>() and ApiError
├── services/children.ts  getChildren(), getChild(id), createChild(input)
└── utils/
    ├── format.ts         formatDate(), todayIso()
    └── announce.ts       announce()
```

- **Types** mirror the backend DTOs. `Child` is `{ id: string; name: string; birthDate: string; country: string; age: number; score: number; status: 'Nice' | 'UnderReview' | 'Naughty' }`; `ChildInput` is `{ name: string; birthDate: string; country: string }`. `birthDate` stays an ISO string (`2018-03-05`) all the way.
- **`api.ts`** wraps `fetch` for `/api` (Vite proxies it to the backend). It sends and reads JSON and returns `undefined` on 204. On anything that isn't 2xx it throws an `ApiError` with `status` and, when present, the backend's validation `errors`. It only parses the error body when `content-type` contains `json`: with the backend stopped, Vite's proxy answers 502 with an empty text body. A `fetch` that fails outright (network down) becomes an `ApiError` with `status: 0`.
- **One service file per feature.** Views never call `fetch` directly; they call a service function. Events (#6) get `services/events.ts` the same way. Ids go into paths through `encodeURIComponent(id)`.
- **API data is rendered with `{{ }}` only, never `v-html`.** Vue escapes interpolation; `v-html` would let a child's name run as HTML.
- **`formatDate('2018-03-05')`** returns `05.03.2018` by splitting the string. We don't parse it with `new Date()`, because that reads it as UTC midnight and can show the wrong day.
- **`todayIso()`** builds today's date from `getFullYear()`, `getMonth()` and `getDate()` (local time). `toISOString()` gives the UTC date, which is still yesterday between midnight and 01:00 Norwegian time.
- **Age** comes from the backend (`age`); the frontend never computes it.

Every view that fetches handles four states in the same order, below its `PageHeader`:

```vue
<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { getChildren } from '@/services/children'
import type { Child } from '@/types/child'

const children = ref<Child[]>([])
const loading = ref(true)
const error = ref<string | null>(null)

async function load() {
	loading.value = true
	error.value = null
	try {
		children.value = await getChildren()
	} catch {
		error.value = 'Kunne ikke hente barna.'
	} finally {
		loading.value = false
	}
}

function retry() {
	document.querySelector<HTMLElement>('main h1')?.focus()
	load()
}

onMounted(load)
</script>

<template>
	<PageHeader title="Barn" />
	<LoadingState v-if="loading" />
	<ErrorState v-else-if="error" :message="error" @retry="retry" />
	<EmptyState v-else-if="children.length === 0" message="Ingen barn registrert ennå." />
	<!-- the list itself -->
</template>
```

`retry` moves focus to the page heading before it reloads. The retry button disappears while the view is loading, and without this, focus falls back to `<body>` and a keyboard or screen-reader user loses their place. The error message names the problem only, because the button already says "Prøv igjen". A list rendered as a `<ul>` gets `role="list"`, because Safari drops the list role when Tailwind removes the bullets.

We write this out in each view instead of hiding it in a composable. It's a few lines, and everyone can see the whole data flow from the button to the database in one file.

**Detail view (#5):**

- An `ApiError` with `status === 404` shows "Fant ikke barnet" with a link to the list and no retry button. Retrying a missing record can never work. Every other error keeps the retry.
- It loads with `watch(() => route.params.id, load, { immediate: true })` instead of `onMounted`. Vue reuses the component when only the id changes, so `onMounted` would keep showing the first child. A response for an id that is no longer in the route is ignored.

**Register form (#3):**

- **Before sending,** the form checks the same rules as the backend: name and country filled in, birth date not after `todayIso()`. Inputs have `required`, `maxlength="100"` on text, and `max` set to `todayIso()` on the date. One line above the form says "Alle felt må fylles ut".
- **On a failed check,** each field shows its own Norwegian message, and focus moves to the first invalid field.
- **If the backend still returns 400,** its `errors` keys are matched to the fields case-insensitively (the casing differs between `[Required]` and `IValidatableObject` errors). A 400 without a known key shows one form-level message. The backend messages are English, so the form always shows its own Norwegian text.
- **While the request runs,** a `submitting` ref disables the submit button and the handler returns early. POST isn't idempotent and `child` has no unique constraint, so a double click would otherwise create two rows.
- **On 201** the form calls `announce('<name> er registrert')` and navigates to `{ name: 'child', params: { id } }` from the response body.

## Testing

- `npm run build` (includes the type check), `npm run lint` and `npm run format:check` pass.
- **Screen sizes:** every page at 320, 768, 1024, 1280, 1600 and 1920 px, and 200 % text zoom at 320 px; nothing overflows or gets clipped. A 200-character name without spaces stays inside its card.
- **Keyboard:** Tab reaches the skip link first, then the nav, then the page. Every control shows a visible focus ring, also with Windows high contrast on. After a nav click, focus is on the new page's `<h1>`.
- **Screen reader (NVDA):** a nav click reads the new title and heading; a stopped backend reads the error once; a registered child reads the confirmation.
- **States:** stop the backend to see `ErrorState` (not a crash); empty the table to see `EmptyState`; open `/children/abc` and a random GUID to see "Fant ikke barnet".
- **Form:** submit empty; send a blank name and `birthDate: ""` past the client check (DevTools) and check each message; double-click submit on throttled Slow 3G and confirm only one new row.

There's no frontend test runner in the project, and the frame doesn't add one. Unit tests for score and status are a backend bonus in #7.

## Work order

1. **Frame PR (Malin):** tokens and button classes in `main.css`, `App.vue` with the status region, `AppHeader`, `PageHeader`, the three state components, `FormField`, `NotFoundView`, all routes with placeholder views and `meta.title`, the `afterEach` focus and title hook, `api.ts`, `types/child.ts`, `services/children.ts`, `utils/format.ts` and `utils/announce.ts`. About an afternoon.
2. **Then in parallel, one view each:** #4 list (Malin), #5 detail (Egidijus), #3 register form (Egidijus).
3. **Round 2:** #6 events and #7 score and status build on the detail page.

> Stress-tested 2026-12-15 (skill 963c211): 11 applied, 3 adapted, 0 decided by me.
