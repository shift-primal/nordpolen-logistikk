<script setup lang="ts">
const { label = 'Laster …' } = defineProps<{ label?: string }>()
</script>

<template>
	<p class="py-6 text-text-muted">{{ label }}</p>
</template>
