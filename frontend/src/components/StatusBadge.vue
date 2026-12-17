<script setup lang="ts">
import type { ChildStatus } from '@/types/child'

const { status } = defineProps<{ status: ChildStatus }>()

const statusDetails: Record<ChildStatus, { label: string; textClass: string }> = {
	Nice: { label: 'Snill', textClass: 'text-nice' },
	UnderReview: { label: 'Under vurdering', textClass: 'text-review' },
	Naughty: { label: 'Slem', textClass: 'text-naughty' },
}
</script>

<template>
	<span
		class="inline-block rounded-full border border-current bg-surface px-2.5 py-0.5 text-sm font-medium"
		:class="statusDetails[status].textClass"
	>
		{{ statusDetails[status].label }}
	</span>
</template>
