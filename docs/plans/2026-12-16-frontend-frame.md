# Frontend frame implementation plan

I build the frame in seven tasks, one commit each. Every task lists its files, the finished code, the checks and the commit.

**Goal:** the shared frame from the spec, so #3, #4 and #5 can each be built in their own view file without touching layout, router or fetch code.

**Architecture:** Tailwind tokens and button and input classes in `main.css`. `App.vue` holds the skip link, the header, `<main>` and one status region. Every route exists with a placeholder view, and a router hook sets the page title and moves focus. A thin `api.ts` plus one service file per feature is the only place that calls `fetch`.

**Tech stack:** Vue 3.5 with `<script setup lang="ts">`, Vue Router 5, Tailwind 4.3.5 (`@tailwindcss/vite`), TypeScript 6 (`strict`, `noUncheckedIndexedAccess`, `verbatimModuleSyntax`), oxlint and oxfmt. No new dependencies.

**Spec:** `docs/specs/2026-12-15-frontend-frame.md` (merged in #19). The plan follows it section by section.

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
git merge main
npm run dev
```

Expected: the API and Vite both start, and http://localhost:5173/children shows "Barn".

- [ ] **Step 2: Write `main.css`**

The `@theme inline` block is copied exactly from the spec's "Colors and tokens" section (a team decision; `--color-brand` is `red-800`). `:focus-visible` shows the outline on keyboard focus but not on mouse clicks. `.btn` has a transparent border because Windows contrast themes paint it, so a primary button keeps its outline there. Primary button text is `--color-bg`, because white text on sky-400 fails contrast. Egidijus uses `.input` in the register form, so it belongs in the frame.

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

@layer base {
	body {
		background-color: var(--color-bg);
		color: var(--color-text);
	}

	:focus-visible {
		outline: 2px solid var(--color-accent);
		outline-offset: 2px;
	}
}

@layer components {
	.btn {
		display: inline-flex;
		align-items: center;
		justify-content: center;
		gap: --spacing(2);
		min-height: 2.75rem;
		padding-inline: --spacing(4);
		border: 1px solid transparent;
		border-radius: var(--radius-md);
		font-weight: var(--font-weight-medium);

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

	.btn-secondary {
		background-color: transparent;
		border-color: var(--color-border-strong);
		color: var(--color-text);
	}

	.input {
		width: 100%;
		min-height: 2.75rem;
		padding-inline: --spacing(3);
		border: 1px solid var(--color-border-strong);
		border-radius: var(--radius-md);
		background-color: var(--color-bg);
		color: var(--color-text);
	}
}
```

- [ ] **Step 3: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`
Expected: all green.

In the browser: `/children` now has a dark background with light text. In DevTools, `body` has `background-color` from `--color-bg`. Put `class="text-text-muted"` on a temporary element: its computed color is slate-400, not slate-100. Remove it.

- [ ] **Step 4: Commit**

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
- Produces: `PageHeader` with prop `title: string` and a default slot for actions. Route names `children`, `child-new`, `child` (param `id`) and `not-found`. `RouteMeta.title`. The routes come before the header because `RouterLink` throws "No match for" on a route name that doesn't exist yet.

- [ ] **Step 1: Write `PageHeader.vue`**

`tabindex="-1"` lets the router hook in Task 3 focus the `<h1>`. `min-w-0` lets it shrink inside the flex row, and `break-words` breaks a long word.

```vue
<script setup lang="ts">
const { title } = defineProps<{ title: string }>()
</script>

<template>
	<div class="flex flex-wrap items-center justify-between gap-4 py-6">
		<h1 tabindex="-1" class="min-w-0 text-2xl font-semibold break-words focus:outline-none">
			{{ title }}
		</h1>
		<slot />
	</div>
</template>
```

- [ ] **Step 2: Write the four views**

Three are placeholders with just the `PageHeader`. `NotFoundView.vue` is finished.

`frontend/src/views/ChildListView.vue`:

```vue
<script setup lang="ts">
import PageHeader from '@/components/PageHeader.vue'
</script>

<template>
	<PageHeader title="Barn" />
</template>
```

`frontend/src/views/ChildCreateView.vue`:

```vue
<script setup lang="ts">
import PageHeader from '@/components/PageHeader.vue'
</script>

<template>
	<PageHeader title="Registrer barn" />
</template>
```

`frontend/src/views/ChildDetailView.vue`:

```vue
<script setup lang="ts">
import PageHeader from '@/components/PageHeader.vue'
</script>

<template>
	<PageHeader title="Barn" />
</template>
```

`frontend/src/views/NotFoundView.vue`:

```vue
<script setup lang="ts">
import PageHeader from '@/components/PageHeader.vue'
</script>

<template>
	<PageHeader title="Fant ikke siden" />
	<p class="max-w-[70ch] text-text-muted">Siden du leter etter finnes ikke.</p>
	<p class="mt-4">
		<RouterLink :to="{ name: 'children' }" class="text-accent underline">
			Til barnelisten
		</RouterLink>
	</p>
</template>
```

- [ ] **Step 3: Write `router/index.ts`**

Every route from the spec's route table, lazy-loaded, with `meta.title`. The `RouteMeta` augmentation types the meta field (Vue Router docs, "Route Meta Fields > TypeScript"). Task 3 adds the focus part to the same `afterEach`.

```ts
import { createRouter, createWebHistory } from 'vue-router'

declare module 'vue-router' {
	interface RouteMeta {
		title?: string
	}
}

const router = createRouter({
	history: createWebHistory(import.meta.env.BASE_URL),
	routes: [
		{
			path: '/',
			redirect: { name: 'children' },
		},
		{
			path: '/children',
			name: 'children',
			component: () => import('@/views/ChildListView.vue'),
			meta: { title: 'Barn' },
		},
		{
			path: '/children/new',
			name: 'child-new',
			component: () => import('@/views/ChildCreateView.vue'),
			meta: { title: 'Registrer barn' },
		},
		{
			path: '/children/:id',
			name: 'child',
			component: () => import('@/views/ChildDetailView.vue'),
			meta: { title: 'Barn' },
		},
		{
			path: '/:pathMatch(.*)*',
			name: 'not-found',
			component: () => import('@/views/NotFoundView.vue'),
			meta: { title: 'Fant ikke siden' },
		},
	],
})

router.afterEach((to) => {
	document.title = to.meta.title
		? `${to.meta.title} | Nordpolen Logistikk`
		: 'Nordpolen Logistikk'
})

export default router
```

- [ ] **Step 4: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`. Expected: green.

In the browser, by typing the URLs:
- `/` lands on `/children`. Tab titles: `/children` "Barn | Nordpolen Logistikk", `/children/new` "Registrer barn | …", `/children/abc` "Barn | …", `/foo/bar` "Fant ikke siden | …" with a working link back.
- Review focus 1: temporarily set `title` in `ChildDetailView.vue` to 200 `x`s. At 320 px the title wraps and the page doesn't scroll sideways. Put the title back.

- [ ] **Step 5: Commit**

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

`announce` empties the region first, then sets the message after about 100 ms. The same text twice is no change, so without the empty step a screen reader would stay silent on the second "Emma er registrert" (review focus 4). `nextTick` is too fast: both changes land before the browser updates its accessibility tree. One timer handle, cleared before each new one, keeps two quick calls from interleaving.

```ts
import { ref } from 'vue'

export const statusMessage = ref('')

let timer: ReturnType<typeof setTimeout> | undefined

export function announce(message: string): void {
	statusMessage.value = ''
	clearTimeout(timer)
	timer = setTimeout(() => {
		statusMessage.value = message
	}, 100)
}
```

- [ ] **Step 2: Write `AppHeader.vue`**

The header has a 4 px red band on top and a thin divider below. At 320 px the brand sits on row 1 and the nav wraps below it; from 768 px they share one row. Nav links are at least 44 by 44 px, so even "Barn" is wide enough. `RouterLink` sets `aria-current="page"` on an exact match. The brand also gets it on `/children`, so the active style (color plus underline, so color isn't the only signal) goes on the nav links only. The snowflake is our own SVG, hidden from screen readers.

```vue
<script setup lang="ts"></script>

<template>
	<header class="border-t-4 border-b border-brand border-b-border bg-surface">
		<div
			class="flex flex-wrap items-center gap-x-4 px-4 py-2 md:flex-nowrap md:justify-between md:px-6 lg:px-8"
		>
			<RouterLink
				:to="{ name: 'children' }"
				class="inline-flex min-h-11 items-center gap-2 font-semibold"
			>
				<span
					class="inline-flex size-8 items-center justify-center rounded bg-brand text-text"
				>
					<svg
						viewBox="0 0 24 24"
						class="size-5"
						fill="none"
						stroke="currentColor"
						stroke-width="2"
						stroke-linecap="round"
						aria-hidden="true"
					>
						<path d="M12 2v20M3.3 7l17.4 10M3.3 17l17.4-10" />
					</svg>
				</span>
				Nordpolen Logistikk
			</RouterLink>
			<nav aria-label="Hovedmeny" class="flex flex-wrap">
				<RouterLink
					:to="{ name: 'children' }"
					class="inline-flex min-h-11 min-w-11 items-center justify-center px-3 aria-[current=page]:text-accent aria-[current=page]:underline aria-[current=page]:underline-offset-4"
				>
					Barn
				</RouterLink>
				<RouterLink
					:to="{ name: 'child-new' }"
					class="inline-flex min-h-11 min-w-11 items-center justify-center px-3 aria-[current=page]:text-accent aria-[current=page]:underline aria-[current=page]:underline-offset-4"
				>
					Registrer barn
				</RouterLink>
			</nav>
		</div>
	</header>
</template>
```

- [ ] **Step 3: Write `App.vue`**

`tabindex="-1"` on `<main>` lets the skip link actually move focus into it. The status region stays in the DOM from the first render, outside `<RouterView>`, so screen readers pick up its changes.

```vue
<script setup lang="ts">
import AppHeader from '@/components/AppHeader.vue'
import { statusMessage } from '@/utils/announce'
</script>

<template>
	<a
		href="#main"
		class="sr-only focus:not-sr-only focus:fixed focus:top-2 focus:left-2 focus:z-50 focus:rounded-md focus:bg-surface focus:px-4 focus:py-3"
	>
		Hopp til innhold
	</a>
	<AppHeader />
	<main id="main" tabindex="-1" class="px-4 pb-12 focus:outline-none md:px-6 lg:px-8">
		<RouterView />
	</main>
	<div role="status" class="sr-only">{{ statusMessage }}</div>
</template>
```

- [ ] **Step 4: Add focus on navigation to `router/index.ts`**

The hook skips failed navigations, such as clicking the link to the page you're already on (review focus 3). It sets the title, then stops on the first page load, because moving focus there would skip the skip link. It also stops when only the hash or query changes, so the skip link's jump to `#main` keeps focus in `<main>`. On every other navigation it focuses the page's `<h1>` after `nextTick`.

```ts
import { nextTick } from 'vue'
import { createRouter, createWebHistory, START_LOCATION } from 'vue-router'

declare module 'vue-router' {
	interface RouteMeta {
		title?: string
	}
}

const router = createRouter({
	history: createWebHistory(import.meta.env.BASE_URL),
	routes: [
		{
			path: '/',
			redirect: { name: 'children' },
		},
		{
			path: '/children',
			name: 'children',
			component: () => import('@/views/ChildListView.vue'),
			meta: { title: 'Barn' },
		},
		{
			path: '/children/new',
			name: 'child-new',
			component: () => import('@/views/ChildCreateView.vue'),
			meta: { title: 'Registrer barn' },
		},
		{
			path: '/children/:id',
			name: 'child',
			component: () => import('@/views/ChildDetailView.vue'),
			meta: { title: 'Barn' },
		},
		{
			path: '/:pathMatch(.*)*',
			name: 'not-found',
			component: () => import('@/views/NotFoundView.vue'),
			meta: { title: 'Fant ikke siden' },
		},
	],
})

router.afterEach((to, from, failure) => {
	if (failure) return

	document.title = to.meta.title
		? `${to.meta.title} | Nordpolen Logistikk`
		: 'Nordpolen Logistikk'

	if (from === START_LOCATION || to.path === from.path) return

	nextTick(() => {
		document.querySelector<HTMLElement>('main h1')?.focus()
	})
})

export default router
```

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

- [ ] **Step 6: Commit**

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

- [ ] **Step 1: Write `LoadingState.vue`**

Visual only, with no `role`: announcing "Laster …" on every fetch is noise.

```vue
<script setup lang="ts">
const { label = 'Laster …' } = defineProps<{ label?: string }>()
</script>

<template>
	<p class="py-6 text-text-muted">{{ label }}</p>
</template>
```

- [ ] **Step 2: Write `ErrorState.vue`**

`role="alert"` makes a screen reader read the error once when it appears. Vue turns a missing boolean prop into `false`, so the destructure default `retry = true` is what keeps the button when the parent leaves the prop out.

```vue
<script setup lang="ts">
const { message, retry = true } = defineProps<{ message: string; retry?: boolean }>()

const emit = defineEmits<{ retry: [] }>()
</script>

<template>
	<div role="alert" class="flex flex-col items-start gap-4 py-6">
		<p class="max-w-[70ch]">{{ message }}</p>
		<button v-if="retry" type="button" class="btn btn-secondary" @click="emit('retry')">
			Prøv igjen
		</button>
	</div>
</template>
```

- [ ] **Step 3: Write `EmptyState.vue`**

The list page puts a "Registrer barn" link in the slot.

```vue
<script setup lang="ts">
const { message } = defineProps<{ message: string }>()
</script>

<template>
	<div class="flex flex-col items-start gap-4 py-6">
		<p class="max-w-[70ch] text-text-muted">{{ message }}</p>
		<slot />
	</div>
</template>
```

- [ ] **Step 4: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`. Expected: green.

Temporarily put all three in `ChildListView.vue` under the `PageHeader`: `<LoadingState />`, `<ErrorState message="Kunne ikke hente barna. Prøv igjen." @retry="console.log('retry')" />`, `<ErrorState message="Fant ikke barnet" :retry="false" />` and `<EmptyState message="Ingen barn registrert ennå." />`. Check:
- `LoadingState`'s computed color is slate-400.
- The first `ErrorState` has the button, and clicking it logs `retry`. The second has no button.
- With NVDA on: render the first `ErrorState` behind `v-if="showError"`, set to `true` by a `setTimeout` of about 2 s after mount, and don't move focus. NVDA reads the message when it appears. Removing `role="alert"` makes it silent.
- 320 px: nothing overflows.

Then restore the view: `git checkout frontend/src/views/ChildListView.vue`.

- [ ] **Step 5: Commit**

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

- [ ] **Step 1: Write `FormField.vue`**

`describedby` is `undefined` when there is no error, so Vue leaves the attribute out. `defineSlots` types the slot props, so the caller gets them type-checked.

```vue
<script setup lang="ts">
import { computed } from 'vue'

const { label, id, error } = defineProps<{ label: string; id: string; error?: string }>()

defineSlots<{
	default(props: { id: string; describedby: string | undefined; invalid: boolean }): unknown
}>()

const describedby = computed(() => (error ? `${id}-error` : undefined))
</script>

<template>
	<div class="flex flex-col gap-2">
		<label :for="id" class="font-medium text-text-muted">{{ label }}</label>
		<slot :id="id" :describedby="describedby" :invalid="Boolean(error)" />
		<p v-if="error" :id="`${id}-error`" class="text-naughty">{{ error }}</p>
	</div>
</template>
```

How a view uses it (from the spec):

```vue
<FormField v-slot="{ id, describedby, invalid }" label="Navn" id="name" :error="errors.name">
	<input :id="id" class="input" :aria-describedby="describedby" :aria-invalid="invalid" required />
</FormField>
```

- [ ] **Step 2: Check**

Run: `npm run build`, `npm run lint`, `npm run format:check`. Expected: green.

Temporarily add the usage example to `ChildCreateView.vue`, with `:error="'Navn må fylles ut'"` and a `<button class="btn btn-primary">Lagre</button>` in one row beside the input. Check:
- Clicking the label focuses the input.
- In DevTools, the input's `aria-describedby` matches the `<p>`'s `id`, and `aria-invalid="true"`.
- NVDA reads the label, then the error.
- Control row rule, measured with no `error` set: input and button are both 44 px tall and share one bottom edge (measure both in DevTools). In an inline row, the error goes below the whole row, not inside the column.
- With no `error`: no `<p>`, no `aria-describedby`.

Then restore the view: `git checkout frontend/src/views/ChildCreateView.vue`.

- [ ] **Step 3: Commit**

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

- [ ] **Step 1: Write `types/child.ts`**

`score` and `status` come from #22, with the status names from issue #7. #7 owns how they are shown.

```ts
export type ChildStatus = 'Nice' | 'UnderReview' | 'Naughty'

export interface Child {
	id: string
	name: string
	birthDate: string
	country: string
	age: number
	score: number
	status: ChildStatus
}

export interface ChildInput {
	name: string
	birthDate: string
	country: string
}
```

- [ ] **Step 2: Write `services/api.ts`**

A failed `fetch` (network down) becomes `ApiError` with status 0. On an error response, the body is parsed only when `content-type` contains `json`, and inside `try/catch`, because with the backend stopped Vite's proxy answers 502 with an empty text body (review focus 2). The message is a fixed `HTTP <status>`, never response text, so a backend stack trace can't reach the UI. `ApiError` uses plain fields assigned in the constructor rather than TypeScript parameter properties, so it reads the same for everyone on the team.

```ts
export class ApiError extends Error {
	status: number
	errors?: Record<string, string[]>

	constructor(status: number, message: string, errors?: Record<string, string[]>) {
		super(message)
		this.name = 'ApiError'
		this.status = status
		this.errors = errors
	}
}

export async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
	const headers = new Headers(init.headers)
	headers.set('Accept', 'application/json')
	if (init.body !== undefined) {
		headers.set('Content-Type', 'application/json')
	}

	let res: Response
	try {
		res = await fetch(`/api${path}`, { ...init, headers })
	} catch {
		throw new ApiError(0, 'Network error')
	}

	if (!res.ok) {
		let errors: Record<string, string[]> | undefined
		if (res.headers.get('content-type')?.includes('json')) {
			try {
				const body = await res.json()
				errors = body?.errors
			} catch {
				// An empty or cut-off JSON body: keep errors undefined.
			}
		}
		throw new ApiError(res.status, `HTTP ${res.status}`, errors)
	}

	if (res.status === 204) {
		return undefined as T
	}

	return res.json()
}
```

- [ ] **Step 3: Write `services/children.ts`**

```ts
import { request } from '@/services/api'
import type { Child, ChildInput } from '@/types/child'

export function getChildren(): Promise<Child[]> {
	return request<Child[]>('/children')
}

export function getChild(id: string): Promise<Child> {
	return request<Child>(`/children/${encodeURIComponent(id)}`)
}

export function createChild(input: ChildInput): Promise<Child> {
	return request<Child>('/children', { method: 'POST', body: JSON.stringify(input) })
}
```

- [ ] **Step 4: Write `utils/format.ts`**

`formatDate` splits the string instead of using `new Date(iso)`, which reads it as UTC midnight and can show the wrong day. A string that isn't exactly `YYYY-MM-DD` (a datetime, say) comes back unchanged. `todayIso` uses local time, because `toISOString()` gives the UTC date, which is still yesterday between midnight and 01:00.

```ts
export function formatDate(iso: string): string {
	const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(iso)
	if (!match) return iso
	const [, year, month, day] = match
	return `${day}.${month}.${year}`
}

export function todayIso(): string {
	const now = new Date()
	const year = now.getFullYear()
	const month = String(now.getMonth() + 1).padStart(2, '0')
	const day = String(now.getDate()).padStart(2, '0')
	return `${year}-${month}-${day}`
}
```

- [ ] **Step 5: Update the spec**

In the spec's "Data fetching" section, the "Types" bullet becomes:

```markdown
- **Types** mirror the backend DTOs. `Child` is `{ id: string; name: string; birthDate: string; country: string; age: number; score: number; status: 'Nice' | 'UnderReview' | 'Naughty' }`; `ChildInput` is `{ name: string; birthDate: string; country: string }`. `birthDate` stays an ISO string (`2018-03-05`) all the way.
```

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
- With the API running: `05.03.2018`, today's date, and an array of children with `age`, `score` and `status`.
- Review focus 2: stop the API (stop `npm run dev` and start only `npm run web`), reload: `true 502`, no JSON error in the console.
- Offline: load `/children` online and visit `/children/new` once. Then set DevTools Network to Offline, click "Registrer barn", then "Barn". The view remounts from cached modules and logs `true 0`.
- Swap in `getChild('abc')`: `true 404`.
- Swap in `createChild({ name: '', birthDate: '2030-01-01', country: '' })`: `true 400`, and log `(e as ApiError).errors` to see the keys. The backend rejects this one, so nothing is written to the shared database.

Then restore the view: `git checkout frontend/src/views/ChildListView.vue`.

- [ ] **Step 7: Commit**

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
- NVDA: a nav click reads the new heading. NVDA doesn't read `document.title` changes in a single-page app, so the tab title is checked visually in Task 2.

- [ ] **Step 2: Code review**

`/code-review high` runs on the branch diff. Bugs and security findings are fixed before the PR.

- [ ] **Step 3: Push and open the PR**

The PR text covers what the frame adds, how to use it in a view (the four-state pattern from the spec), and "Part of #4". The owners of #3 and #5 can start once it is merged. The plan file goes in the same PR.

> Stress-tested 2026-12-16 (skill 963c211): 14 applied, 0 adapted, 0 decided by me.
