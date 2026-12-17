<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import EmptyState from '@/components/EmptyState.vue'
import ErrorState from '@/components/ErrorState.vue'
import LoadingState from '@/components/LoadingState.vue'
import PageHeader from '@/components/PageHeader.vue'
import StatusBadge from '@/components/StatusBadge.vue'
import { getDashboard } from '@/services/dashboard'
import type { ChildStatus } from '@/types/child'
import type { Dashboard } from '@/types/dashboard'
import { formatDate } from '@/utils/format'

const dashboard = ref<Dashboard>()
const loading = ref(true)
const error = ref<string | null>(null)

async function load() {
	loading.value = true
	error.value = null
	try {
		dashboard.value = await getDashboard()
	} catch {
		error.value = 'Kunne ikke hente oversikten.'
	} finally {
		loading.value = false
	}
}

// The retry button unmounts while the page reloads, so move focus to the
// page heading first. Otherwise focus falls back to <body>.
function retry() {
	document.querySelector<HTMLElement>('main h1')?.focus()
	load()
}

onMounted(load)

const totals = computed(() => {
	if (!dashboard.value) return []
	const { children, events, approvedWishes } = dashboard.value.totals
	return [
		{ label: 'Barn', value: children },
		{ label: 'Hendelser', value: events },
		{ label: 'Godkjente ønsker', value: approvedWishes },
	]
})

const statusCounts = computed<{ status: ChildStatus; count: number }[]>(() => {
	if (!dashboard.value) return []
	const { nice, underReview, naughty } = dashboard.value.byStatus
	return [
		{ status: 'Nice', count: nice },
		{ status: 'UnderReview', count: underReview },
		{ status: 'Naughty', count: naughty },
	]
})

function formatPoints(points: number): string {
	return points > 0 ? `+${points}` : String(points)
}

function pointsClass(points: number): string {
	if (points > 0) return 'text-nice'
	if (points < 0) return 'text-naughty'
	return 'text-review'
}
</script>

<template>
	<PageHeader title="Oversikt" />
	<LoadingState v-if="loading" />
	<ErrorState v-else-if="error" :message="error" @retry="retry" />
	<EmptyState
		v-else-if="dashboard && dashboard.totals.children === 0"
		message="Ingen barn registrert ennå."
	>
		<RouterLink :to="{ name: 'child-new' }" class="btn btn-primary">Registrer barn</RouterLink>
	</EmptyState>
	<!-- 1024 px: totals on a full row, status beside the events.
	     1600 px and up: totals, status and events side by side. -->
	<div
		v-else-if="dashboard"
		class="grid grid-cols-1 gap-6 pb-6 lg:grid-cols-[minmax(0,1fr)_minmax(0,2fr)] min-[100rem]:grid-cols-[minmax(0,1fr)_minmax(0,1fr)_minmax(0,3fr)]"
	>
		<section aria-labelledby="totals-heading" class="lg:col-span-2 min-[100rem]:col-span-1">
			<h2 id="totals-heading" class="mb-4 text-lg font-semibold">Totalt</h2>
			<dl class="grid grid-cols-1 gap-4 sm:grid-cols-3 min-[100rem]:grid-cols-1">
				<div
					v-for="total in totals"
					:key="total.label"
					class="rounded-md border border-border bg-surface px-4 py-3"
				>
					<dt class="text-sm text-text-muted">{{ total.label }}</dt>
					<dd class="text-3xl font-semibold tabular-nums">{{ total.value }}</dd>
				</div>
			</dl>
		</section>

		<section aria-labelledby="status-heading">
			<h2 id="status-heading" class="mb-4 text-lg font-semibold">Status</h2>
			<dl
				class="grid grid-cols-[auto_1fr] items-center gap-x-4 gap-y-3 rounded-md border border-border bg-surface p-4"
			>
				<div v-for="row in statusCounts" :key="row.status" class="contents">
					<dt><StatusBadge :status="row.status" /></dt>
					<dd class="font-semibold tabular-nums">{{ row.count }} barn</dd>
				</div>
			</dl>
		</section>

		<section aria-labelledby="events-heading">
			<h2 id="events-heading" class="mb-4 text-lg font-semibold">Siste hendelser</h2>
			<p v-if="dashboard.recentEvents.length === 0" class="text-text-muted">
				Ingen hendelser ennå.
			</p>
			<ul
				v-else
				role="list"
				class="grid grid-cols-1 gap-4 min-[100rem]:grid-cols-2 min-[120rem]:grid-cols-3"
			>
				<li
					v-for="recent in dashboard.recentEvents"
					:key="recent.id"
					class="min-w-0 rounded-md border border-border bg-surface px-4 pb-3"
				>
					<div class="flex items-baseline justify-between gap-4">
						<RouterLink
							:to="{ name: 'child', params: { id: recent.childId } }"
							class="block min-w-0 py-2.5 font-semibold break-words text-accent underline-offset-4 hover:underline"
						>
							{{ recent.childName }}
						</RouterLink>
						<span
							class="shrink-0 font-semibold tabular-nums"
							:class="pointsClass(recent.points)"
						>
							{{ formatPoints(recent.points) }} poeng
						</span>
					</div>
					<p class="break-words">{{ recent.description }}</p>
					<p class="mt-1 text-sm text-text-muted">
						<time :datetime="recent.date">{{ formatDate(recent.date) }}</time>
					</p>
				</li>
			</ul>
		</section>
	</div>
</template>
