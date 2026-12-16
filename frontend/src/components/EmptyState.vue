<script setup lang="ts">
const { message } = defineProps<{ message: string }>()
</script>

<template>
	<div class="flex flex-col items-start gap-4 py-6">
		<p class="max-w-[70ch] text-text-muted">{{ message }}</p>
		<slot />
	</div>
</template>
