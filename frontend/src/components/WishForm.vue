<script setup lang="ts">
import { nextTick, reactive, ref } from 'vue'
import FormField from '@/components/FormField.vue'
import { ApiError } from '@/services/api'
import { createWish } from '@/services/wishes'
import type { Wish } from '@/types/wish'
import { announce } from '@/utils/announce'

const { childId } = defineProps<{ childId: string }>()
const emit = defineEmits<{ created: [wish: Wish] }>()

type Field = 'title' | 'description' | 'priority'

const fields: Field[] = ['title', 'description', 'priority']

const fieldMessages: Record<Field, string> = {
	title: 'Skriv hva barnet ønsker seg.',
	description: 'Sjekk beskrivelsen.',
	priority: 'Velg en prioritet fra 1 til 3.',
}

const priorities = [
	{ value: 1, label: '1 (ønsker seg mest)' },
	{ value: 2, label: '2' },
	{ value: 3, label: '3 (ønsker seg minst)' },
]

// The select gives '' until a priority is chosen.
const form = reactive<{ title: string; description: string; priority: number | '' }>({
	title: '',
	description: '',
	priority: '',
})
const errors = reactive<Partial<Record<Field, string>>>({})
const error = ref('')
const submitting = ref(false)

function inputId(field: Field): string {
	return `wish-${field}`
}

// The same rules as WishRequest in the backend.
function validate(): boolean {
	if (form.title === '') errors.title = fieldMessages.title
	if (form.priority === '' || ![1, 2, 3].includes(form.priority)) {
		errors.priority = fieldMessages.priority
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

// The backend names fields in PascalCase (`Title`), the form in camelCase.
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
	error.value = 'Kunne ikke lagre ønsket akkurat nå. Prøv igjen senere.'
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
		const created = await createWish(childId, {
			title: form.title,
			description: form.description === '' ? null : form.description,
			priority: Number(form.priority),
		})
		form.title = ''
		form.description = ''
		form.priority = ''
		announce('Ønske lagt til')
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
		<div class="grid grid-cols-1 gap-6 md:grid-cols-[minmax(0,2fr)_minmax(0,1fr)]">
			<FormField
				:id="inputId('title')"
				label="Ønske"
				:error="errors.title"
				v-slot="{ id, describedby, invalid }"
			>
				<input
					:id="id"
					v-model.trim="form.title"
					class="input"
					type="text"
					required
					:readonly="submitting"
					:aria-describedby="describedby"
					:aria-invalid="invalid"
				/>
			</FormField>

			<FormField
				:id="inputId('priority')"
				label="Prioritet"
				:error="errors.priority"
				v-slot="{ id, describedby, invalid }"
			>
				<!-- A select ignores readonly, so it is disabled while saving instead. -->
				<select
					:id="id"
					v-model.number="form.priority"
					class="input"
					required
					:disabled="submitting"
					:aria-describedby="describedby"
					:aria-invalid="invalid"
				>
					<option value="" disabled>Velg …</option>
					<option v-for="p in priorities" :key="p.value" :value="p.value">
						{{ p.label }}
					</option>
				</select>
			</FormField>
		</div>

		<FormField
			:id="inputId('description')"
			label="Beskrivelse (valgfri)"
			:error="errors.description"
			v-slot="{ id, describedby, invalid }"
		>
			<textarea
				:id="id"
				v-model.trim="form.description"
				class="input py-2"
				rows="2"
				:readonly="submitting"
				:aria-describedby="describedby"
				:aria-invalid="invalid"
			></textarea>
		</FormField>

		<p v-if="error" role="alert">{{ error }}</p>

		<div>
			<!-- aria-disabled, not disabled: a disabled button drops keyboard focus. -->
			<button type="submit" class="btn btn-primary" :aria-disabled="submitting">
				Legg til ønske
			</button>
		</div>
	</form>
</template>
