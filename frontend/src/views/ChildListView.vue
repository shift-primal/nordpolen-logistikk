<script setup lang="ts">
import { onMounted, ref } from 'vue'
import EmptyState from '@/components/EmptyState.vue'
import ErrorState from '@/components/ErrorState.vue'
import LoadingState from '@/components/LoadingState.vue'
import PageHeader from '@/components/PageHeader.vue'
import StatusBadge from '@/components/StatusBadge.vue'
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

// The retry button unmounts while the list reloads, so move focus to the
// page heading first. Otherwise focus falls back to <body>.
function retry() {
	document.querySelector<HTMLElement>('main h1')?.focus()
	load()
}

onMounted(load)
</script>

<template>
	<PageHeader title="Barn">
		<RouterLink :to="{ name: 'child-new' }" class="btn btn-primary">Registrer barn</RouterLink>
	</PageHeader>
	<LoadingState v-if="loading" />
	<ErrorState v-else-if="error" :message="error" @retry="retry" />
	<EmptyState v-else-if="children.length === 0" message="Ingen barn registrert ennå." />
	<ul
		v-else
		role="list"
		class="grid grid-cols-1 gap-4 pb-6 md:grid-cols-2 lg:grid-cols-3 min-[100rem]:grid-cols-4 min-[120rem]:grid-cols-5"
	>
		<li
			v-for="child in children"
			:key="child.id"
			class="min-w-0 rounded-md border border-border bg-surface px-4 pb-3"
		>
			<RouterLink
				:to="{ name: 'child', params: { id: child.id } }"
				class="block py-2.5 font-semibold break-words text-accent underline-offset-4 hover:underline"
			>
				{{ child.name }}
			</RouterLink>
			<p class="text-text-muted">{{ child.age }} år, {{ child.country }}</p>
			<StatusBadge :status="child.status" class="mt-2" />
		</li>
	</ul>
</template>
