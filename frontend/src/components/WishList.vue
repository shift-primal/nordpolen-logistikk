<script setup lang="ts">
import { nextTick, onMounted, reactive, ref } from 'vue'
import EmptyState from '@/components/EmptyState.vue'
import ErrorState from '@/components/ErrorState.vue'
import LoadingState from '@/components/LoadingState.vue'
import WishForm from '@/components/WishForm.vue'
import { ApiError } from '@/services/api'
import { approveWish, getWish, getWishes, rejectWish } from '@/services/wishes'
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
		const fresh = await getWishes(childId)
		// The form stays usable while the list loads. A wish saved in the meantime may be
		// missing from this answer, so keep it at the top instead of dropping it.
		const savedMeanwhile = wishes.value.filter((w) => !fresh.some((f) => f.id === w.id))
		wishes.value = [...savedMeanwhile, ...fresh]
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

function titleId(id: string): string {
	return `wish-${id}-title`
}

function replaceWish(updated: Wish) {
	wishes.value = wishes.value.map((w) => (w.id === updated.id ? updated : w))
}

function removeWish(id: string) {
	wishes.value = wishes.value.filter((w) => w.id !== id)
	delete actionErrors[id]
	announce('Ønsket finnes ikke lenger')
}

// A 409 can mean someone else decided first, so show the wish as it is now.
async function refreshWish(id: string) {
	try {
		replaceWish(await getWish(id))
	} catch (e) {
		if (e instanceof ApiError && e.status === 404) removeWish(id)
	}
}

// Keep focus where the user is. Only when the clicked button is gone (focus fell to
// body), move it to the wish, or to the form heading when the wish is gone too.
async function keepFocus(id: string) {
	await nextTick()
	if (document.activeElement && document.activeElement !== document.body) return
	const target =
		document.getElementById(titleId(id)) ?? document.getElementById('wish-form-heading')
	target?.focus()
}

async function decide(wish: Wish, action: 'approve' | 'reject') {
	if (busy[wish.id]) return
	busy[wish.id] = true
	delete actionErrors[wish.id]
	try {
		replaceWish(action === 'approve' ? await approveWish(wish.id) : await rejectWish(wish.id))
		announce(action === 'approve' ? 'Ønsket er godkjent' : 'Ønsket er avvist')
	} catch (e) {
		if (e instanceof ApiError && e.status === 404) {
			removeWish(wish.id)
		} else if (e instanceof ApiError && e.status === 409) {
			// The backend writes the refusal for the user (`detail`), so show it as it is.
			actionErrors[wish.id] = e.detail ?? 'Valget ble avvist.'
			await refreshWish(wish.id)
		} else {
			actionErrors[wish.id] = 'Kunne ikke lagre valget akkurat nå. Prøv igjen senere.'
		}
	} finally {
		delete busy[wish.id]
	}
	await keepFocus(wish.id)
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
			class="grid grid-cols-1 gap-3 md:grid-cols-2 lg:grid-cols-1 min-[100rem]:grid-cols-2"
		>
			<li
				v-for="wish in wishes"
				:key="wish.id"
				class="flex min-w-0 flex-col gap-2 rounded-md border border-border px-4 py-3"
			>
				<div class="flex items-baseline justify-between gap-4">
					<h3
						:id="titleId(wish.id)"
						tabindex="-1"
						class="min-w-0 font-semibold break-words"
					>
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
						Godkjenn<span class="sr-only">{{ ' ' + wish.title }}</span>
					</button>
					<button
						type="button"
						class="btn btn-secondary"
						:aria-disabled="Boolean(busy[wish.id])"
						@click="decide(wish, 'reject')"
					>
						Avvis<span class="sr-only">{{ ' ' + wish.title }}</span>
					</button>
				</div>
				<p v-if="actionErrors[wish.id]" role="alert" class="text-naughty">
					{{ actionErrors[wish.id] }}
				</p>
			</li>
		</ul>
	</template>

	<div class="mt-6 border-t border-border pt-6">
		<h3 id="wish-form-heading" tabindex="-1" class="mb-4 font-semibold">Nytt ønske</h3>
		<WishForm :child-id="childId" @created="onCreated" />
	</div>
</template>
