<script setup lang="ts">
import { nextTick, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import FormField from '@/components/FormField.vue'
import PageHeader from '@/components/PageHeader.vue'
import { ApiError } from '@/services/api'
import { createChild } from '@/services/children'
import { announce } from '@/utils/announce'
import { todayIso } from '@/utils/format'

type Field = 'name' | 'birthDate' | 'country'

const fieldMessages: Record<Field, string> = {
	name: 'Skriv inn navnet.',
	birthDate: 'Velg en fødselsdato som ikke er frem i tid.',
	country: 'Skriv inn landet.',
}

const router = useRouter()
const form = reactive({ name: '', birthDate: '', country: '' })
const errors = reactive<Partial<Record<Field, string>>>({})
const error = ref('')
const submitting = ref(false)

// The backend names fields in PascalCase (`BirthDate`), the form in camelCase.
function fieldFor(key: string): Field | undefined {
	return (Object.keys(fieldMessages) as Field[]).find(
		(f) => f.toLowerCase() === key.toLowerCase(),
	)
}

async function showErrors(e: unknown) {
	if (e instanceof ApiError && e.status === 400 && e.errors) {
		for (const key of Object.keys(e.errors)) {
			const field = fieldFor(key)
			if (field) errors[field] = fieldMessages[field]
		}
		const first = (Object.keys(fieldMessages) as Field[]).find((f) => errors[f])
		if (first) {
			await nextTick()
			document.getElementById(first)?.focus()
			return
		}
	}
	error.value = 'Kunne ikke registrere barnet akkurat nå. Prøv igjen senere.'
}

async function submit() {
	if (submitting.value) return
	submitting.value = true
	error.value = ''
	for (const f of Object.keys(fieldMessages) as Field[]) delete errors[f]

	let child
	try {
		child = await createChild(form)
	} catch (e) {
		submitting.value = false
		await showErrors(e)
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

	<form class="panel flex max-w-160 flex-col gap-6" @submit.prevent="submit">
		<p class="text-text-muted">Alle felt må fylles ut.</p>

		<FormField
			id="name"
			label="Navn"
			:error="errors.name"
			v-slot="{ id, describedby, invalid }"
		>
			<input
				:id="id"
				v-model.trim="form.name"
				class="input"
				type="text"
				required
				maxlength="100"
				autocomplete="off"
				:aria-describedby="describedby"
				:aria-invalid="invalid"
			/>
		</FormField>

		<FormField
			id="birthDate"
			label="Fødselsdato"
			:error="errors.birthDate"
			v-slot="{ id, describedby, invalid }"
		>
			<input
				:id="id"
				v-model="form.birthDate"
				class="input"
				type="date"
				required
				:max="todayIso()"
				:aria-describedby="describedby"
				:aria-invalid="invalid"
			/>
		</FormField>

		<FormField
			id="country"
			label="Land"
			:error="errors.country"
			v-slot="{ id, describedby, invalid }"
		>
			<input
				:id="id"
				v-model.trim="form.country"
				class="input"
				type="text"
				required
				maxlength="100"
				autocomplete="country-name"
				:aria-describedby="describedby"
				:aria-invalid="invalid"
			/>
		</FormField>

		<p v-if="error" role="alert">{{ error }}</p>

		<div>
			<button type="submit" class="btn btn-primary" :disabled="submitting">
				Registrer barn
			</button>
		</div>
	</form>
</template>
