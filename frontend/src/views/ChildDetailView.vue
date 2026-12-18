<script setup lang="ts">
import { ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import EmptyState from '@/components/EmptyState.vue'
import ErrorState from '@/components/ErrorState.vue'
import EventForm from '@/components/EventForm.vue'
import LoadingState from '@/components/LoadingState.vue'
import PageHeader from '@/components/PageHeader.vue'
import StatusBadge from '@/components/StatusBadge.vue'
import WishList from '@/components/WishList.vue'
import { ApiError } from '@/services/api'
import { getChild } from '@/services/children'
import { getEvents } from '@/services/events'
import type { Child } from '@/types/child'
import type { ChildEvent } from '@/types/event'
import { formatDate, formatPoints, pointsClass } from '@/utils/format'

const route = useRoute()
const child = ref<Child>()
const state = ref<'loading' | 'ready' | 'not-found' | 'error'>('loading')
const refreshError = ref(false)
const events = ref<ChildEvent[]>([])
const eventsState = ref<'loading' | 'ready' | 'error'>('loading')

let latestRequest = 0
let latestEventsRequest = 0

async function load() {
	const id = String(route.params.id)
	const request = ++latestRequest
	latestEventsRequest++

	child.value = undefined
	events.value = []
	eventsState.value = 'loading'
	refreshError.value = false
	state.value = 'loading'

	try {
		const result = await getChild(id)
		if (request !== latestRequest || route.params.id !== id) return
		child.value = result
		state.value = 'ready'
		loadEvents()
	} catch (cause) {
		if (request !== latestRequest || route.params.id !== id) return
		state.value = cause instanceof ApiError && cause.status === 404 ? 'not-found' : 'error'
	}
}

function retry() {
	document.querySelector<HTMLElement>('main h1')?.focus()
	load()
}

watch(() => route.params.id, load, { immediate: true })

async function loadEvents() {
	const id = String(route.params.id)
	const request = ++latestEventsRequest
	// Keep the current list on screen while it refreshes after a save, so the form doesn't jump.
	if (eventsState.value !== 'ready') eventsState.value = 'loading'
	try {
		const result = await getEvents(id)
		if (request !== latestEventsRequest || route.params.id !== id) return
		events.value = result
		eventsState.value = 'ready'
	} catch {
		if (request === latestEventsRequest && route.params.id === id) eventsState.value = 'error'
	}
}

function retryEvents() {
	document.querySelector<HTMLElement>('main h1')?.focus()
	loadEvents()
}

async function onEventCreated(event: ChildEvent) {
	// Compare with the loaded child, not the route: the API sends the id in lowercase,
	// but a typed or pasted URL may use capitals.
	const id = child.value?.id
	if (!id || event.childId !== id) return
	loadEvents()
	const request = ++latestRequest
	refreshError.value = false
	try {
		const fresh = await getChild(id)
		if (request === latestRequest) child.value = fresh
	} catch {
		if (request === latestRequest) refreshError.value = true
	}
}
</script>

<template>
	<PageHeader :title="child?.name ?? (state === 'not-found' ? 'Fant ikke barnet' : 'Barn')" />
	<LoadingState v-if="state === 'loading'" />
	<div v-else-if="state === 'not-found'">
		<ErrorState message="Fant ikke barnet" :retry="false" />
		<RouterLink :to="{ name: 'children' }" class="text-accent underline">
			Til barnelisten
		</RouterLink>
	</div>
	<ErrorState v-else-if="state === 'error'" message="Kunne ikke hente barnet." @retry="retry" />
	<div v-else-if="child" class="flex flex-col gap-6 pb-6">
		<!-- The facts as one strip: two columns on a phone, three from 768 px, all five from 1024 px. -->
		<section aria-label="Om barnet" class="panel">
			<dl class="grid grid-cols-2 gap-x-6 gap-y-4 md:grid-cols-3 lg:grid-cols-5">
				<div class="min-w-0">
					<dt class="text-sm text-text-muted">Fødselsdato</dt>
					<dd class="mt-1 text-lg font-semibold tabular-nums">
						<time :datetime="child.birthDate">{{ formatDate(child.birthDate) }}</time>
					</dd>
				</div>
				<div class="min-w-0">
					<dt class="text-sm text-text-muted">Alder</dt>
					<dd class="mt-1 text-lg font-semibold tabular-nums">{{ child.age }} år</dd>
				</div>
				<div class="min-w-0">
					<dt class="text-sm text-text-muted">Land</dt>
					<dd class="mt-1 text-lg font-semibold break-words">{{ child.country }}</dd>
				</div>
				<div class="min-w-0">
					<dt class="text-sm text-text-muted">Poeng</dt>
					<dd
						class="mt-1 text-lg font-semibold tabular-nums"
						:class="pointsClass(child.score)"
					>
						{{ formatPoints(child.score) }}
					</dd>
				</div>
				<div class="min-w-0">
					<dt class="text-sm text-text-muted">Status</dt>
					<dd class="mt-1"><StatusBadge :status="child.status" /></dd>
				</div>
			</dl>
		</section>

		<!-- Events and wishes side by side from 1024 px, each with its list first and its form under it. -->
		<div class="grid grid-cols-1 gap-6 lg:grid-cols-2 lg:items-start">
			<section aria-labelledby="events-heading" class="panel min-w-0">
				<h2 id="events-heading" class="mb-4 text-lg font-semibold">Hendelser</h2>
				<LoadingState v-if="eventsState === 'loading'" />
				<ErrorState
					v-else-if="eventsState === 'error'"
					message="Kunne ikke hente hendelsene."
					@retry="retryEvents"
				/>
				<EmptyState
					v-else-if="events.length === 0"
					message="Ingen hendelser registrert ennå."
				/>
				<!-- Laid out like the latest events on the dashboard: what happened, points, then the date. -->
				<ul v-else role="list" class="grid grid-cols-1 gap-3 min-[120rem]:grid-cols-2">
					<li
						v-for="event in events"
						:key="event.id"
						class="min-w-0 rounded-md border border-border bg-bg px-4 py-3"
					>
						<div class="flex items-baseline justify-between gap-4">
							<p class="min-w-0 break-words">{{ event.description }}</p>
							<span
								class="shrink-0 font-semibold tabular-nums"
								:class="pointsClass(event.points)"
							>
								{{ formatPoints(event.points) }} poeng
							</span>
						</div>
						<p class="mt-1 text-sm text-text-muted">
							<time :datetime="event.date">{{ formatDate(event.date) }}</time>
						</p>
					</li>
				</ul>

				<div class="mt-6 border-t border-border pt-6">
					<h3 class="mb-4 font-semibold">Ny hendelse</h3>
					<EventForm :child-id="child.id" @created="onEventCreated" />
					<!-- Next to the form, so the user sees it where they just saved. -->
					<p v-if="refreshError" role="alert" class="mt-4">
						Hendelsen er lagret, men poeng og status kunne ikke oppdateres.
					</p>
				</div>
			</section>

			<section aria-labelledby="wishes-heading" class="panel min-w-0">
				<h2 id="wishes-heading" class="mb-4 text-lg font-semibold">Ønsker</h2>
				<WishList :child-id="child.id" />
			</section>
		</div>
	</div>
</template>
