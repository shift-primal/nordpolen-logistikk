<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import PageHeader from '@/components/PageHeader.vue'
import { createChild } from '@/services/children'
import { announce } from '@/utils/announce'

const router = useRouter()
const form = reactive({ name: '', birthDate: '', country: '' })
const error = ref('')
const submitting = ref(false)

async function submit() {
	if (submitting.value) return
	submitting.value = true
	error.value = ''

	let child
	try {
		child = await createChild(form)
	} catch {
		error.value = 'Kunne ikke registrere barnet. Kontroller opplysningene og prøv igjen.'
		submitting.value = false
		return
	}

	announce(`${child.name} er registrert`)
	try {
		await router.push({ name: 'child', params: { id: child.id } })
	} finally {
		submitting.value = false
	}
}
</script>

<template>
	<PageHeader title="Registrer barn" />

	<form @submit.prevent="submit">
		<div>
			<label for="name">Navn</label>
			<input id="name" v-model="form.name" type="text" required />
		</div>
		<div>
			<label for="birthDate">Fødselsdato</label>
			<input id="birthDate" v-model="form.birthDate" type="date" required />
		</div>
		<div>
			<label for="country">Land</label>
			<input id="country" v-model="form.country" type="text" required />
		</div>
		<p v-if="error" role="alert">{{ error }}</p>
		<button type="submit" :disabled="submitting">Registrer barn</button>
	</form>
</template>

<style scoped>
	form {
		display: flex;
		flex-direction: column;
		gap: 2rem;
	}
	div{
		display: flex;
		flex-direction: column;
		gap: 0.5rem;
	}

	label {
		font-weight: bold;
	}

	input {
		padding: 0.5rem;
		border: 1px solid var(--color-border-strong);
		border-radius: var(--radius-md);
	}

	button {
		padding: 0.75rem;
		background-color: var(--color-accent);
		color: var(--color-bg);
		border: none;
		border-radius: var(--radius-md);
		cursor: pointer;
	}

	button:disabled {
		opacity: 0.6;
		cursor: not-allowed;
	}
</style>
