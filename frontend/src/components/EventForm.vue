<script setup lang="ts">
import { nextTick, reactive, ref } from 'vue'
import FormField from '@/components/FormField.vue'
import { ApiError } from '@/services/api'
import { createEvent } from '@/services/events'
import type { ChildEvent } from '@/types/event'
import { announce } from '@/utils/announce'
import { todayIso } from '@/utils/format'

const { childId } = defineProps<{ childId: string }>()
const emit = defineEmits<{ created: [event: ChildEvent] }>()

type Field = 'description' | 'date' | 'points'

const fields: Field[] = ['description', 'date', 'points']

const fieldMessages: Record<Field, string> = {
	description: 'Beskriv hendelsen med høyst 500 tegn.',
	date: 'Velg en dato.',
	points: 'Skriv et helt tall fra -10 til 10.',
}

// v-model.number gives '' while the field is empty.
const form = reactive<{ description: string; date: string; points: number | '' }>({
	description: '',
	date: todayIso(),
	points: '',
})
const errors = reactive<Partial<Record<Field, string>>>({})
const error = ref('')
const submitting = ref(false)

function inputId(field: Field): string {
	return `event-${field}`
}

// The same rules as EventRequest in the backend.
function validate(): boolean {
	if (form.description === '' || form.description.length > 500) {
		errors.description = fieldMessages.description
	}
	if (form.date === '') errors.date = fieldMessages.date
	if (form.points === '' || !Number.isInteger(form.points) || Math.abs(form.points) > 10) {
		errors.points = fieldMessages.points
	}
	return !fields.some((f) => errors[f])
}

async function focusFirstError() {
	const first = fields.find((f) => errors[f])
	if (!first) return false
	await nextTick()
	document.getElementById(inputId(first))?.focus()
	return true
}

// The backend names fields in PascalCase (`Points`), the form in camelCase.
async function showErrors(e: unknown) {
	if (e instanceof ApiError && e.status === 404) {
		error.value = 'Barnet finnes ikke lenger.'
		return
	}
	if (e instanceof ApiError && e.status === 400 && e.errors) {
		for (const key of Object.keys(e.errors)) {
			const field = fields.find((f) => f === key.toLowerCase())
			if (field) errors[field] = fieldMessages[field]
		}
		if (await focusFirstError()) return
	}
	error.value = 'Kunne ikke lagre hendelsen akkurat nå. Prøv igjen senere.'
}

async function submit() {
	if (submitting.value) return
	error.value = ''
	for (const f of fields) delete errors[f]

	if (!validate()) {
		await focusFirstError()
		return
	}

	submitting.value = true
	try {
		const created = await createEvent(childId, {
			description: form.description,
			date: form.date,
			points: Number(form.points),
		})
		form.description = ''
		form.date = todayIso()
		form.points = ''
		announce('Hendelse lagt til')
		emit('created', created)
	} catch (e) {
		await showErrors(e)
	} finally {
		submitting.value = false
	}
}
</script>

<template>
	<form class="flex max-w-160 flex-col gap-6" novalidate @submit.prevent="submit">
		<FormField
			:id="inputId('description')"
			label="Hva skjedde?"
			:error="errors.description"
			v-slot="{ id, describedby, invalid }"
		>
			<textarea
				:id="id"
				v-model.trim="form.description"
				class="input py-2"
				rows="3"
				required
				maxlength="500"
				:readonly="submitting"
				:aria-describedby="describedby"
				:aria-invalid="invalid"
			></textarea>
		</FormField>

		<div class="grid grid-cols-1 gap-6 md:grid-cols-2">
			<FormField
				:id="inputId('date')"
				label="Dato"
				:error="errors.date"
				v-slot="{ id, describedby, invalid }"
			>
				<input
					:id="id"
					v-model="form.date"
					class="input"
					type="date"
					required
					:readonly="submitting"
					:aria-describedby="describedby"
					:aria-invalid="invalid"
				/>
			</FormField>

			<FormField
				:id="inputId('points')"
				label="Poeng (-10 til 10)"
				:error="errors.points"
				v-slot="{ id, describedby, invalid }"
			>
				<input
					:id="id"
					v-model.number="form.points"
					class="input"
					type="number"
					required
					min="-10"
					max="10"
					step="1"
					:readonly="submitting"
					:aria-describedby="describedby"
					:aria-invalid="invalid"
				/>
			</FormField>
		</div>

		<p v-if="error" role="alert">{{ error }}</p>

		<div>
			<!-- aria-disabled, not disabled: a disabled button drops keyboard focus. -->
			<button type="submit" class="btn btn-primary" :aria-disabled="submitting">
				Legg til hendelse
			</button>
		</div>
	</form>
</template>
