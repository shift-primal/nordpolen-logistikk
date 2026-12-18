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
import { formatDate } from '@/utils/format'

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
	<div v-else-if="child" class="grid grid-cols-1 gap-8 pb-6 lg:grid-cols-2">
		<div class="min-w-0 break-words">
			<p>
				<strong>Fødselsdato:</strong> <time :datetime="child.birthDate">{{
					formatDate(child.birthDate)
				}}</time>
			</p>
			<p><strong>Alder:</strong> {{ child.age }}</p>
			<p><strong>Land:</strong> {{ child.country }}</p>
			<p><strong>Poeng:</strong> {{ child.score }}</p>
			<p><strong>Status:</strong> <StatusBadge :status="child.status" /></p>
			<p v-if="refreshError" role="alert">
				Hendelsen er lagret, men poeng og status kunne ikke oppdateres.
			</p>
		</div>

		<div class="min-w-0">
			<section aria-labelledby="events-heading">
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
				<ul v-else role="list" class="space-y-4">
					<li
						v-for="event in events"
						:key="event.id"
						class="rounded-md border border-border bg-surface p-4"
					>
						<div class="flex justify-between gap-4">
							<time :datetime="event.date">{{ formatDate(event.date) }}</time>
							<span class="shrink-0 font-semibold tabular-nums">
								{{ event.points > 0 ? `+${event.points}` : event.points }} poeng
							</span>
						</div>
						<p class="mt-2 break-words">{{ event.description }}</p>
					</li>
				</ul>
			</section>

			<section aria-labelledby="new-event-heading" class="mt-8">
				<h2 id="new-event-heading" class="mb-4 text-lg font-semibold">Ny hendelse</h2>
				<EventForm :child-id="child.id" @created="onEventCreated" />
			</section>
		</div>

		<!-- Spans both columns: the wish grid adds its own columns on wide screens. -->
		<section aria-labelledby="wishes-heading" class="min-w-0 lg:col-span-2">
			<h2 id="wishes-heading" class="mb-4 text-lg font-semibold">Ønsker</h2>
			<WishList :child-id="child.id" />
		</section>
	</div>
</template>
