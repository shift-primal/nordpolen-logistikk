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
