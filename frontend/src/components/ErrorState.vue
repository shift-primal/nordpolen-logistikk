<script setup lang="ts">
const { message, retry = true } = defineProps<{ message: string; retry?: boolean }>()

const emit = defineEmits<{ retry: [] }>()
</script>

<template>
	<div role="alert" class="flex flex-col items-start gap-4 py-6">
		<p class="max-w-[70ch]">{{ message }}</p>
		<button v-if="retry" type="button" class="btn btn-secondary" @click="emit('retry')">
			Prøv igjen
		</button>
	</div>
</template>
