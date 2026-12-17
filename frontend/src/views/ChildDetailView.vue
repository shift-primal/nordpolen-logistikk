<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import PageHeader from '@/components/PageHeader.vue'
import StatusBadge from '@/components/StatusBadge.vue'
import { ApiError } from '@/services/api'
import { getChild } from '@/services/children'
import type { Child } from '@/types/child'

const route = useRoute()
const child = ref<Child>()
const notFound = ref(false)
const error = ref(false)
const loading = ref(true)

onMounted(async () => {
	try {
		child.value = await getChild(String(route.params.id))
	} catch (cause) {
		if (cause instanceof ApiError && cause.status === 404) notFound.value = true
		else error.value = true
	} finally {
		loading.value = false
	}
})
</script>

<template>
	<PageHeader :title="child?.name ?? (notFound ? 'Fant ikke barnet' : 'Barn')" />
	<p v-if="loading">Laster …</p>
	<p v-else-if="notFound">Barnet finnes ikke.</p>
	<p v-else-if="error">Kunne ikke hente barnet.</p>
	<div v-else-if="child">
		<p><strong>Fødselsdato:</strong> {{ child.birthDate }}</p>
		<p><strong>Alder:</strong> {{ child.age }}</p>
		<p><strong>Land:</strong> {{ child.country }}</p>
		<p><strong>Poeng:</strong> {{ child.score }}</p>
		<p><strong>Status:</strong> <StatusBadge :status="child.status" /></p>
	</div>
</template>
