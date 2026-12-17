<script setup lang="ts">
import { nextTick, onMounted, reactive, ref } from 'vue'
import EmptyState from '@/components/EmptyState.vue'
import ErrorState from '@/components/ErrorState.vue'
import LoadingState from '@/components/LoadingState.vue'
import WishForm from '@/components/WishForm.vue'
import { ApiError } from '@/services/api'
import { approveWish, getWishes, rejectWish } from '@/services/wishes'
import type { Wish, WishStatus } from '@/types/wish'
import { announce } from '@/utils/announce'

const { childId } = defineProps<{ childId: string }>()

const wishes = ref<Wish[]>([])
const loading = ref(true)
const error = ref('')

// Per wish: the action that is running, and the last refused action's message.
const busy = reactive<Record<string, boolean>>({})
const actionErrors = reactive<Record<string, string>>({})

const statusDetails: Record<WishStatus, { label: string; textClass: string }> = {
	Pending: { label: 'Venter', textClass: 'text-review' },
	Approved: { label: 'Godkjent', textClass: 'text-nice' },
	Rejected: { label: 'Avvist', textClass: 'text-naughty' },
}

async function load() {
	loading.value = true
	error.value = ''
	try {
		wishes.value = await getWishes(childId)
	} catch {
		error.value = 'Kunne ikke hente ønskene.'
	} finally {
		loading.value = false
	}
}

onMounted(load)

function onCreated(wish: Wish) {
	// The backend lists the newest wish first.
	wishes.value = [wish, ...wishes.value]
}

function titleId(wish: Wish): string {
	return `wish-${wish.id}-title`
}

// The backend writes the refusal for the user (`detail`), so show it as it is.
function actionMessage(e: unknown): string {
	if (e instanceof ApiError && e.status === 409 && e.detail) return e.detail
	if (e instanceof ApiError && e.status === 404) return 'Ønsket finnes ikke lenger.'
	return 'Kunne ikke lagre valget akkurat nå. Prøv igjen senere.'
}

async function decide(wish: Wish, action: 'approve' | 'reject') {
	if (busy[wish.id]) return
	busy[wish.id] = true
	delete actionErrors[wish.id]
	try {
		const updated =
			action === 'approve' ? await approveWish(wish.id) : await rejectWish(wish.id)
		wishes.value = wishes.value.map((w) => (w.id === updated.id ? updated : w))
		announce(action === 'approve' ? 'Ønsket er godkjent' : 'Ønsket er avvist')
		// The buttons are gone now, so move focus to the wish instead of losing it.
		await nextTick()
		document.getElementById(titleId(wish))?.focus()
	} catch (e) {
		actionErrors[wish.id] = actionMessage(e)
	} finally {
		delete busy[wish.id]
	}
}
</script>

<template>
	<LoadingState v-if="loading" label="Laster ønsker …" />
	<ErrorState v-else-if="error" :message="error" @retry="load" />
	<template v-else>
		<EmptyState v-if="wishes.length === 0" message="Ingen ønsker ennå." />
		<ul
			v-else
			role="list"
			class="grid grid-cols-1 gap-4 md:grid-cols-2 min-[100rem]:grid-cols-3"
		>
			<li
				v-for="wish in wishes"
				:key="wish.id"
				class="flex min-w-0 flex-col gap-2 rounded-md border border-border bg-surface p-4"
			>
				<div class="flex items-baseline justify-between gap-4">
					<h3 :id="titleId(wish)" tabindex="-1" class="min-w-0 font-semibold break-words">
						{{ wish.title }}
					</h3>
					<span
						class="shrink-0 rounded-full border border-current bg-surface px-2.5 py-0.5 text-sm font-medium"
						:class="statusDetails[wish.status].textClass"
					>
						{{ statusDetails[wish.status].label }}
					</span>
				</div>
				<p v-if="wish.description" class="break-words">{{ wish.description }}</p>
				<dl class="flex gap-1.5 text-sm">
					<dt class="text-text-muted">Prioritet</dt>
					<dd class="font-semibold tabular-nums">{{ wish.priority }}</dd>
				</dl>

				<div v-if="wish.status === 'Pending'" class="mt-auto flex flex-wrap gap-3 pt-2">
					<!-- aria-disabled, not disabled: a disabled button drops keyboard focus. -->
					<button
						type="button"
						class="btn btn-secondary"
						:aria-disabled="Boolean(busy[wish.id])"
						@click="decide(wish, 'approve')"
					>
						Godkjenn<span class="sr-only"> {{ wish.title }}</span>
					</button>
					<button
						type="button"
						class="btn btn-secondary"
						:aria-disabled="Boolean(busy[wish.id])"
						@click="decide(wish, 'reject')"
					>
						Avvis<span class="sr-only"> {{ wish.title }}</span>
					</button>
				</div>
				<p v-if="actionErrors[wish.id]" role="alert" class="text-naughty">
					{{ actionErrors[wish.id] }}
				</p>
			</li>
		</ul>

		<h3 class="mt-8 mb-4 font-semibold">Nytt ønske</h3>
		<WishForm :child-id="childId" @created="onCreated" />
	</template>
</template>
