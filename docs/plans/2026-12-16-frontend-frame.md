# Frontend frame implementation plan

> **How this plan is used:** I write the code myself and get each task's diff reviewed before I commit. So every task gives the contract (file, names, props), the checks, and hints. The tricky parts also have a reference snippet inside a collapsed "Stuck?" block: I try first and open it only if I'm stuck. Steps use checkboxes (`- [ ]`).

**Goal:** the shared frame from the spec, so #3, #4 and #5 can each be built in their own view file without touching layout, router or fetch code.

**Architecture:** Tailwind tokens and button and input classes in `main.css`. `App.vue` holds the skip link, the header, `<main>` and one status region. Every route exists with a placeholder view, and a router hook sets the page title and moves focus. A thin `api.ts` plus one service file per feature is the only place that calls `fetch`.

**Tech stack:** Vue 3.5 with `<script setup lang="ts">`, Vue Router 5, Tailwind 4.3.5 (`@tailwindcss/vite`), TypeScript 6 (`strict`, `noUncheckedIndexedAccess`, `verbatimModuleSyntax`), oxlint and oxfmt. No new dependencies.

**Spec:** `docs/specs/2026-12-15-frontend-frame.md` (merged in #19). Read it next to this plan; the plan follows it section by section.

## Global constraints

- UI text is Norwegian; code, file names and comments are English.
- Works from 320 px to 3440 px. Checked at 320, 768, 1024, 1280, 1600 and 1920 px, and at 320 px with 200 % text-only zoom.
- `<main>` has no max width. Text blocks and forms carry their own caps (forms about 40rem, running text about 70ch).
- Components use the semantic tokens (`bg-surface`, `text-text-muted`, `border-border-strong`, …), never raw palette classes like `bg-slate-900`.
- Frost blue (`accent`) is only for clickable things. Deep red (`brand`) is only in the header, and only as a filled surface.
- Controls (buttons, inputs, selects, nav links) are 44 px tall (`min-h-11`). Controls side by side share one height and one bottom edge.
- Focus is a visible `outline`, never a `ring`.
- API data is rendered with `{{ }}`, never `v-html`.
- Dates show as `05.03.2018`. ISO strings (`2018-03-05`) stay ISO everywhere else.
- No frontend test runner. Every task is checked with `npm run build`, `npm run lint`, `npm run format:check` and the browser checks it lists.
- Run every `npm` command from the repo root (the root workspace from #16).

## Review focus

These are the inputs and conditions most likely to break the frame for a real user, even though the spec doesn't spell them out. Each one has a check in the task that owns the code.

1. **A very long name with no spaces** (200 characters) in a page title must wrap inside the screen at 320 px, not push the page sideways. Check in Task 2.
2. **The backend is stopped.** Vite's proxy then answers 502 with an empty text body, and `api.ts` must throw an `ApiError` with `status: 502` instead of crashing on `res.json()`. Check in Task 6.
3. **Clicking the link to the page you're already on** ("Barn" while on `/children`) must not move focus to the `<h1>`. The router reports that as a failed navigation, and the hook has to skip failures. Check in Task 3.
4. **The same confirmation twice in a row** (two children both named "Emma") must be read twice. A status region that gets the same text again doesn't change, so screen readers stay silent. Check in Task 3.
5. **200 % text zoom at 320 px:** the header wraps without overlapping, and nothing is clipped (320 CSS px plus 200 % text-only zoom). Check in Task 3.

---

### Task 1: Tokens, base styles, button and input classes

**Files:**
- Modify: `frontend/src/assets/main.css`

**Interfaces:**
- Produces: color utilities `bg-bg`, `bg-surface`, `border-border`, `border-border-strong` (from `--color-border-strong`), `text-text`, `text-text-muted` (from `--color-text-muted`), `text-accent`, `bg-accent`, `bg-brand`, `border-brand`, `text-nice`, `text-review`, `text-naughty`. Classes `.btn`, `.btn-primary`, `.btn-secondary` and `.input`. Tailwind names a class after the whole token (`--color-text-muted` gives `text-text-muted`), and a class whose token doesn't exist builds green and does nothing.

- [ ] **Step 1: Get `main` and the root workspace in place**

Close VS Code first: its Oxc extension locks files in `frontend/node_modules`, and `npm install` then fails with EPERM.

```bash
git switch main
git pull
npm install
git switch feature/frontend-frame
git merge --ff-only main
npm run dev
```

Expected: the API and Vite both start, and http://localhost:5173/children shows "Barn". `git log --oneline -1` on the branch matches `origin/main`.

- [ ] **Step 2: Add the tokens**

Copy the `@theme inline` block from the spec's "Colors and tokens" section into `main.css`, under `@import 'tailwindcss';`. It is a team decision, so take it exactly as written (`--color-brand` is `red-800`).

- [ ] **Step 3: Add base styles**

In `@layer base`, give `body` the page background and text color, and give every focused control a visible outline.

Hints: use `var(--color-bg)` and `var(--color-text)`. For focus, style `:focus-visible` with `outline: 2px solid var(--color-accent)` and `outline-offset: 2px`. Then mouse clicks don't show the outline, but keyboard focus always does.

- [ ] **Step 4: Add `.btn`, `.btn-primary`, `.btn-secondary` and `.input`**

In `@layer components`, write plain CSS using the theme variables (the Tailwind docs show this pattern under "Adding component classes").

What each class needs:
- `.btn`: `display: inline-flex`, centered content, `border: 1px solid transparent` (Windows contrast themes paint it, so a primary button keeps its outline), `min-height: 2.75rem` (44 px), horizontal padding, rounded corners, medium font weight. When disabled: lower opacity and `cursor: not-allowed`.
- `.btn-primary`: background `--color-accent`, text `--color-bg` (white text on sky-400 fails contrast), hover background `--color-accent-hover`.
- `.btn-secondary`: transparent background, `1px solid var(--color-border-strong)` border, text `--color-text`.
- `.input`: the same `min-height` as `.btn`, full width, background `--color-bg`, `1px solid var(--color-border-strong)` border, same corner radius as `.btn`, horizontal padding. (Egidijus uses this in the register form, so it belongs in the frame.)

<details><summary>Stuck? Reference for .btn</summary>

```css
@layer components {
	.btn {
		display: inline-flex;
		align-items: center;
		justify-content: center;
		gap: --spacing(2);
		min-height: 2.75rem;
		padding-inline: --spacing(4);
		border-radius: var(--radius-md);
		font-weight: var(--font-weight-medium);
		border: 1px solid transparent;

		&:disabled {
			opacity: 0.6;
			cursor: not-allowed;
		}
	}

	.btn-primary {
		background-color: var(--color-accent);
		color: var(--color-bg);

		&:hover:not(:disabled) {
			background-color: var(--color-accent-hover);
		}
	}
}
```

</details>

- [ ] **Step 5: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`
Expected: all green.

In the browser: `/children` now has a dark background with light text. In DevTools, `body` has `background-color` from `--color-bg`. Put `class="text-text-muted"` on a temporary element: its computed color is slate-400, not slate-100. Remove it.

- [ ] **Step 6: Get the diff reviewed, then commit**

```bash
git add frontend/src/assets/main.css
git commit -m "Add the color tokens, base styles and button and input classes"
```

---

### Task 2: Page header, all routes and page titles

**Files:**
- Create: `frontend/src/components/PageHeader.vue`
- Create: `frontend/src/views/ChildCreateView.vue`
- Create: `frontend/src/views/ChildDetailView.vue`
- Create: `frontend/src/views/NotFoundView.vue`
- Modify: `frontend/src/views/ChildListView.vue`
- Modify: `frontend/src/router/index.ts`

**Interfaces:**
- Produces: `PageHeader` with prop `title: string` and a default slot for actions. Route names `children`, `child-new`, `child` (param `id`) and `not-found`. `RouteMeta.title`. (The routes come before the header because `RouterLink` throws "No match for" on a route name that doesn't exist yet.)

- [ ] **Step 1: Write `PageHeader.vue`**

- A row `flex flex-wrap items-center justify-between gap-4 py-6`.
- `<h1 tabindex="-1">` showing `title`, with `min-w-0 break-words text-2xl font-semibold focus:outline-none`. `tabindex="-1"` lets the router hook in Task 3 focus it. `min-w-0` lets it shrink inside the flex row, and `break-words` breaks a long word.
- `<slot />` after the `<h1>`, for an action like "Registrer barn".

- [ ] **Step 2: The four views**

Each view is just `<PageHeader title="…" />` for now:
- `ChildListView.vue`: "Barn" (replace the bare `<h1>`)
- `ChildCreateView.vue`: "Registrer barn"
- `ChildDetailView.vue`: "Barn"
- `NotFoundView.vue`: "Fant ikke siden", plus a sentence and a `RouterLink` to `{ name: 'children' }` with the text "Til barnelisten". This one is finished, not a placeholder.

- [ ] **Step 3: Routes and `RouteMeta`**

In `router/index.ts`:
- Type the meta field (Vue Router docs, "Route Meta Fields > TypeScript"): `declare module 'vue-router' { interface RouteMeta { title?: string } }`.
- Add every route from the spec's route table, lazy-loaded, with `meta: { title: '…' }`. The catch-all path is `'/:pathMatch(.*)*'`.
- Add `router.afterEach` that sets `document.title` to `<meta.title> | Nordpolen Logistikk`, or just `Nordpolen Logistikk` if the route has no title. (Task 3 adds the focus part to the same hook.)

- [ ] **Step 4: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`. Expected: green.

In the browser, by typing the URLs:
- `/` lands on `/children`. Tab titles: `/children` "Barn | Nordpolen Logistikk", `/children/new` "Registrer barn | …", `/children/abc` "Barn | …", `/foo/bar` "Fant ikke siden | …" with a working link back.
- Review focus 1: temporarily set `title` in `ChildDetailView.vue` to 200 `x`s. At 320 px the title wraps and the page doesn't scroll sideways. Put the title back.

- [ ] **Step 5: Get the diff reviewed, then commit**

```bash
git add frontend/src/components/PageHeader.vue frontend/src/views frontend/src/router/index.ts
git commit -m "Add every route with a placeholder view and page titles"
```

---

### Task 3: App shell, header, status region and focus on navigation

**Files:**
- Create: `frontend/src/utils/announce.ts`
- Create: `frontend/src/components/AppHeader.vue`
- Modify: `frontend/src/App.vue`
- Modify: `frontend/src/router/index.ts`

**Interfaces:**
- Consumes: tokens and classes from Task 1. Route names `children` and `child-new` from Task 2.
- Produces: `announce(message: string): void` and `statusMessage` (a `Ref<string>`) from `@/utils/announce`. `<main id="main">` as the page container.

- [ ] **Step 1: Write `announce.ts`**

Contract: export a `ref` called `statusMessage` (starts as `''`) and a function `announce(message: string): void`. `announce` empties `statusMessage` at once, then sets the new message in a `setTimeout` of about 100 ms. Keep one timer handle and `clearTimeout` it before scheduling, so two quick calls don't interleave.

Check question: why empty it first, and why a timeout instead of `nextTick`? (Review focus 4: the same text twice is no change, so a screen reader wouldn't read the second "Emma er registrert". With `nextTick` both changes land before the browser updates its accessibility tree, so the screen reader never sees the empty state.)

- [ ] **Step 2: Write `AppHeader.vue`**

What it renders:
- `<header>` with `bg-surface`, a 4 px red band on top (`border-t-4 border-brand`) and a thin `border-b border-border` below.
- Inside, a row with side padding matching `<main>` (`px-4 md:px-6 lg:px-8`). It wraps at 320 px (`flex flex-wrap`), and from 768 px brand and nav share one row (`md:flex-nowrap md:justify-between`).
- The brand: a `RouterLink` to `{ name: 'children' }` with the red tile and the text "Nordpolen Logistikk". At least 44 px tall (`min-h-11 inline-flex items-center gap-2`).
- The red tile: a small square `bg-brand text-text rounded` with the snowflake SVG below inside it.
- `<nav aria-label="Hovedmeny">` with two `RouterLink`s, "Barn" (`{ name: 'children' }`) and "Registrer barn" (`{ name: 'child-new' }`), each `min-h-11 min-w-11 px-3 inline-flex items-center justify-center`, so even "Barn" is 44 px wide.
- Active link: `RouterLink` sets `aria-current="page"` on an exact match. Style it on the nav links only, with the variant `aria-[current=page]:text-accent` (plus an underline or weight, so the color isn't the only signal). The brand also gets `aria-current` on `/children`, which is why the style goes on the nav links and not on every `[aria-current]`.

The snowflake (our own SVG, hidden from screen readers):

```html
<svg viewBox="0 0 24 24" class="size-5" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
	<path d="M12 2v20M3.3 7l17.4 10M3.3 17l17.4-10" />
</svg>
```

- [ ] **Step 3: Write `App.vue`**

Order in the template:
1. Skip link: `<a href="#main">Hopp til innhold</a>` with `sr-only focus:not-sr-only` plus a position and background so it shows top left when focused.
2. `<AppHeader />`
3. `<main id="main" tabindex="-1">` with `px-4 md:px-6 lg:px-8 pb-12` and `focus:outline-none`, containing `<RouterView />`. (`tabindex="-1"` lets the skip link actually move focus into `<main>`.)
4. `<div role="status" class="sr-only">{{ statusMessage }}</div>`. It stays in the DOM from the first render, outside `<RouterView>`.

- [ ] **Step 4: Focus on navigation**

Extend the `afterEach` hook from Task 2. In this order:
1. If the navigation failed (third argument `failure`), do nothing. (Review focus 3.)
2. Set `document.title` (already there).
3. On the first page load (`from === START_LOCATION`, imported from `vue-router`), stop here. Moving focus on page load would skip the skip link.
4. Otherwise, after `nextTick()`, focus the `<h1>` inside `<main>`.

<details><summary>Stuck? Reference</summary>

```ts
import { nextTick } from 'vue'
import { createRouter, createWebHistory, START_LOCATION } from 'vue-router'

// ...routes...

router.afterEach((to, from, failure) => {
	if (failure) return

	document.title = to.meta.title ? `${to.meta.title} | Nordpolen Logistikk` : 'Nordpolen Logistikk'

	if (from === START_LOCATION) return

	nextTick(() => {
		document.querySelector<HTMLElement>('main h1')?.focus()
	})
})
```

</details>

- [ ] **Step 5: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`. Expected: green. The console has no "No match for" error.

In the browser:
- Click the address bar, then press Tab. The first stop is "Hopp til innhold", visible at the top left. Enter moves focus into the page.
- Tab on: brand, "Barn", "Registrer barn", each with a visible blue outline.
- DevTools at 320 px: brand on row 1, nav wraps to row 2, nothing overflows. At 768 px and wider: one row.
- Review focus 5: DevTools at 320 px plus text-only zoom at 200 % (Firefox: View > Zoom > Zoom Text Only, or the browser font size set to 32 px). The header wraps cleanly and no text overlaps or gets clipped.
- Measure: brand and nav links are at least 44 px tall, and "Barn" is at least 44 px wide (DevTools box model).
- Load `/children` fresh: `document.activeElement` in the console is `body` (focus not moved).
- Click "Registrer barn": `document.activeElement` is the `<h1>`.
- Review focus 3: on `/children`, click "Barn". Focus stays on the link.
- Review focus 4, with NVDA on: temporarily add `onMounted(() => { announce('Test'); setTimeout(() => announce('Test'), 1500) })` to `ChildListView.vue`. NVDA says "Test" twice. Then, in a temporary button handler, call `announce('Test er registrert')` followed by `router.push({ name: 'child-new' })`: NVDA reads both the heading and the confirmation. If the confirmation is cut off, lengthen `announce`'s delay. Remove the test code.
- Windows contrast theme (Settings > Accessibility > Contrast themes): the focus outline is still visible.

- [ ] **Step 6: Get the diff reviewed, then commit**

```bash
git add frontend/src/utils/announce.ts frontend/src/components/AppHeader.vue frontend/src/App.vue frontend/src/router/index.ts
git commit -m "Add the app shell with the header, skip link, status region and focus on navigation"
```

---

### Task 4: Loading, error and empty states

**Files:**
- Create: `frontend/src/components/LoadingState.vue`
- Create: `frontend/src/components/ErrorState.vue`
- Create: `frontend/src/components/EmptyState.vue`

**Interfaces:**
- Produces: `LoadingState` (`label?: string`, default "Laster …"), `ErrorState` (`message: string`, `retry?: boolean` default `true`, emits `retry`), `EmptyState` (`message: string`, default slot for an action).

- [ ] **Step 1: `LoadingState.vue`**

Shows `label` in `text-text-muted` (check in DevTools that the computed color is slate-400). Visual only: no `role`, because announcing "Laster …" on every fetch is noise.

Props with a default in Vue 3.5: `const { label = 'Laster …' } = defineProps<{ label?: string }>()`.

- [ ] **Step 2: `ErrorState.vue`**

- The wrapper has `role="alert"`, so the error is read once when it appears.
- Shows `message`. When `retry` is true, also shows `<button type="button" class="btn btn-secondary">Prøv igjen</button>`, which emits `retry`.
- Trap: Vue turns a missing boolean prop into `false`. With a destructure default (`retry = true`) it stays `true` when the parent leaves it out. Check that.

- [ ] **Step 3: `EmptyState.vue`**

Shows `message` in `text-text-muted`, then `<slot />` (the list page puts a "Registrer barn" link there).

- [ ] **Step 4: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`. Expected: green.

Temporarily put all three in `ChildListView.vue` under the `PageHeader`: `<LoadingState />`, `<ErrorState message="Kunne ikke hente barna. Prøv igjen." @retry="console.log('retry')" />`, `<ErrorState message="Fant ikke barnet" :retry="false" />` and `<EmptyState message="Ingen barn registrert ennå." />`. Check:
- The first `ErrorState` has the button, and clicking it logs `retry`. The second has no button.
- With NVDA on: render the first `ErrorState` behind `v-if="showError"`, set to `true` by a `setTimeout` of about 2 s after mount, and don't move focus. NVDA reads the message when it appears. Removing `role="alert"` makes it silent.
- 320 px: nothing overflows.

Then restore the view: `git checkout frontend/src/views/ChildListView.vue`.

- [ ] **Step 5: Get the diff reviewed, then commit**

```bash
git add frontend/src/components/LoadingState.vue frontend/src/components/ErrorState.vue frontend/src/components/EmptyState.vue
git commit -m "Add the loading, error and empty state components"
```

---

### Task 5: FormField

**Files:**
- Create: `frontend/src/components/FormField.vue`

**Interfaces:**
- Consumes: `.input` from Task 1.
- Produces: `FormField` with props `label: string`, `id: string`, `error?: string`, and a scoped default slot that gets `{ id: string; describedby: string | undefined; invalid: boolean }`.

- [ ] **Step 1: Write it**

- `<label :for="id">` with the label text, set apart from the input (weight or `text-text-muted`, so it reads as a label).
- The slot, passing `id`, `describedby` and `invalid`.
- When `error` is set: `<p :id="`${id}-error`">` with the error text, in `text-naughty`.
- `describedby` is `${id}-error` when there is an error, otherwise `undefined` (Vue then leaves the attribute out). `invalid` is `true` when there is an error.
- Type the slot with `defineSlots`, so the caller gets type-checked props.

<details><summary>Stuck? Reference for the script</summary>

```ts
import { computed } from 'vue'

const { label, id, error } = defineProps<{ label: string; id: string; error?: string }>()

defineSlots<{
	default(props: { id: string; describedby: string | undefined; invalid: boolean }): unknown
}>()

const describedby = computed(() => (error ? `${id}-error` : undefined))
```

</details>

How the caller uses it (from the spec):

```vue
<FormField v-slot="{ id, describedby, invalid }" label="Navn" id="name" :error="errors.name">
	<input :id="id" class="input" :aria-describedby="describedby" :aria-invalid="invalid" required />
</FormField>
```

- [ ] **Step 2: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`. Expected: green.

Temporarily add the caller example to `ChildCreateView.vue`, with `:error="'Navn må fylles ut'"` and a `<button class="btn btn-primary">Lagre</button>` in one row beside the input. Check:
- Clicking the label focuses the input.
- In DevTools, the input's `aria-describedby` matches the `<p>`'s `id`, and `aria-invalid="true"`.
- NVDA reads the label, then the error.
- Control row rule, measured with no `error` set: input and button are both 44 px tall and share one bottom edge (measure both in DevTools). In an inline row, the error goes below the whole row, not inside the column.
- With no `error`: no `<p>`, no `aria-describedby`.

Then restore the view: `git checkout frontend/src/views/ChildCreateView.vue`.

- [ ] **Step 3: Get the diff reviewed, then commit**

```bash
git add frontend/src/components/FormField.vue
git commit -m "Add FormField, which links each input to its label and error"
```

---

### Task 6: Types, API wrapper, children service and date helpers

**Files:**
- Create: `frontend/src/types/child.ts`
- Create: `frontend/src/services/api.ts`
- Create: `frontend/src/services/children.ts`
- Create: `frontend/src/utils/format.ts`
- Modify: `docs/specs/2026-12-15-frontend-frame.md` (the `Child` type line in "Data fetching")

**Interfaces:**
- Produces:
  - `type ChildStatus = 'Nice' | 'UnderReview' | 'Naughty'`
  - `interface Child { id: string; name: string; birthDate: string; country: string; age: number; score: number; status: ChildStatus }`
  - `interface ChildInput { name: string; birthDate: string; country: string }`
  - `class ApiError extends Error` with `status: number` and `errors?: Record<string, string[]>`
  - `request<T>(path: string, init?: RequestInit): Promise<T>`
  - `getChildren(): Promise<Child[]>`, `getChild(id: string): Promise<Child>`, `createChild(input: ChildInput): Promise<Child>`
  - `formatDate(iso: string): string`, `todayIso(): string`

- [ ] **Step 1: `types/child.ts`**

The three types above. `score` and `status` come from #22 (status names as in issue #7). Until #22 is merged they are `undefined` at runtime; #7 owns how they are shown.

- [ ] **Step 2: `services/api.ts`**

What `request` does:
1. Calls `fetch('/api' + path, …)` with `Accept: application/json`, and `Content-Type: application/json` when there is a body.
2. If `fetch` itself throws (network down), throws `new ApiError(0, …)`.
3. If the response isn't `ok`: reads the body as JSON **only** if `content-type` contains `json`, inside `try/catch` (an empty or cut-off JSON body must not escape as a `SyntaxError`), and takes `errors` from it. Then throws `new ApiError(res.status, `HTTP ${res.status}`, errors)`. The message is a fixed string, never response text, so a backend stack trace can't reach the UI. (Review focus 2: with the backend stopped, the body is empty text.)
4. On 204, returns `undefined as T`.
5. Otherwise, returns `res.json()`.

Write `ApiError` with plain fields assigned in the constructor (`this.status = status`), not TypeScript parameter properties. That keeps it readable for the whole team.

- [ ] **Step 3: `services/children.ts`**

Three one-line functions that call `request`. Ids go into the path with `encodeURIComponent(id)`. `createChild` sends `method: 'POST'` and `body: JSON.stringify(input)`.

- [ ] **Step 4: `utils/format.ts`**

- `formatDate('2018-03-05')` returns `'05.03.2018'` by splitting on `-`. Never `new Date(iso)`: that reads it as UTC midnight and can show the wrong day.
- `todayIso()` builds `YYYY-MM-DD` from `getFullYear()`, `getMonth() + 1` and `getDate()`, padded with `padStart(2, '0')`. Never `toISOString()`: that gives the UTC date, which is still yesterday between midnight and 01:00.
- `noUncheckedIndexedAccess` is on, so the parts from `split` are `string | undefined`. Decide what `formatDate` returns for a string that isn't a date (for example, the input unchanged).

- [ ] **Step 5: Update the spec**

In the spec's "Data fetching" section, change the `Child` type to include `score: number; status: 'Nice' | 'UnderReview' | 'Naughty'`.

- [ ] **Step 6: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`. Expected: green.

Temporarily add this to `ChildListView.vue`:

```ts
onMounted(async () => {
	console.log(formatDate('2018-03-05'), todayIso())
	try {
		console.log(await getChildren())
	} catch (e) {
		console.log(e instanceof ApiError, (e as ApiError).status)
	}
})
```

Check:
- With the API running: `05.03.2018`, today's date, and an array of children with `age` (plus `score` and `status` once #22 is merged).
- Review focus 2: stop the API (stop `npm run dev` and start only `npm run web`), reload: `true 502`, no JSON error in the console.
- Offline: load `/children` online and visit `/children/new` once. Then set DevTools Network to Offline, click "Registrer barn", then "Barn". The view remounts from cached modules and logs `true 0`.
- Swap in `getChild('abc')`: `true 404`.
- Swap in `createChild({ name: '', birthDate: '2030-01-01', country: '' })`: `true 400`, and log `(e as ApiError).errors` to see the keys. This one is rejected by the backend, so nothing is written to the shared database.

Then restore the view: `git checkout frontend/src/views/ChildListView.vue`.

- [ ] **Step 7: Get the diff reviewed, then commit**

```bash
git add frontend/src/types frontend/src/services frontend/src/utils/format.ts docs/specs/2026-12-15-frontend-frame.md
git commit -m "Add the child types, the API wrapper, the children service and date helpers"
```

---

### Task 7: Full check and pull request

**Files:**
- No new files. Fixes from the checks go in the files they concern.

- [ ] **Step 1: Run the spec's test list against the frame**

- `npm run build`, `npm run lint`, `npm run format:check`: green.
- Every page (`/children`, `/children/new`, `/children/abc`, `/foo`) at 320, 768, 1024, 1280, 1600 and 1920 px, and at 320 px with 200 % text-only zoom: nothing overflows or gets clipped.
- Keyboard: Tab reaches the skip link first, then the nav, then the page. Every control shows the focus outline, and a primary button keeps a visible border, also in a Windows contrast theme. After a nav click, focus is on the `<h1>`.
- NVDA: a nav click reads the new heading. (NVDA doesn't read `document.title` changes in a single-page app; the tab title is checked visually in Task 2.)

- [ ] **Step 2: Code review**

`/code-review high` runs on the branch diff. Bugs and security findings are fixed before the PR.

- [ ] **Step 3: Push and open the PR**

The PR text covers what the frame adds, how to use it in a view (the four-state pattern from the spec), and "Part of #4". The owners of #3 and #5 can start once it is merged. The plan file goes in the same PR.

> Stress-tested 2026-12-16 (skill 963c211): 14 applied, 0 adapted, 0 decided by me.
