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
