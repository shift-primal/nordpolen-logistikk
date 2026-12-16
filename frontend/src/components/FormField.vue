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
