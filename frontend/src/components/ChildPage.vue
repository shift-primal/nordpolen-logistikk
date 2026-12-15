	<script lang="ts" setup>
	import { useRoute } from 'vue-router'
	import type { Child } from '../types/types'
	import { ref, onMounted } from 'vue'

	const childDetails = ref<Child | null>(null)
	const loading = ref(true)
	const error = ref<Error | null>(null)
	const route = useRoute()

	const child = route.params as {
			id: string
			name: string
			birth_date: string
			country: string
	}

	onMounted(async () => {
			try {
				const response = await fetch(`http://localhost:5257/api/children/${child.id}`)
				if (!response.ok) {
					throw new Error('Children not found')
				}
				childDetails.value = await response.json()
			} catch (err) {
				error.value = err as Error
			} finally {
				loading.value = false
			}

			}
		)

	</script>


<template>
	<p v-if="loading">Loading...</p>
	<p v-if="error">{{ error.message }}</p>
  <div class="child-details" v-if="childDetails">
    <p>Child ID: {{ childDetails.id }}</p>
    <p>Child Name: {{ childDetails.name }}</p>
    <p>Child Birth Date: {{ childDetails.birth_date }}</p>
    <p>Child Country: {{ childDetails.country }}</p>
  </div>
 

</template>

<style>

</style>
