<script setup lang="ts">
import AppHeader from '@/components/AppHeader.vue'
import { statusMessage } from '@/utils/announce'
</script>

<template>
	<a
		href="#main"
		class="sr-only focus:not-sr-only focus:fixed focus:top-2 focus:left-2 focus:z-50 focus:rounded-md focus:bg-surface focus:px-4 focus:py-3"
	>
		Hopp til innhold
	</a>
	<AppHeader />
	<main id="main" tabindex="-1" class="px-4 pb-12 focus:outline-none md:px-6 lg:px-8">
		<RouterView />
	</main>
	<div role="status" class="sr-only">{{ statusMessage }}</div>
</template>
