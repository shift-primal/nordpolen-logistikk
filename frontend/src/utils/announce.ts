import { ref } from 'vue'

export const statusMessage = ref('')

let timer: ReturnType<typeof setTimeout> | undefined

export function announce(message: string): void {
	statusMessage.value = ''
	clearTimeout(timer)
	timer = setTimeout(() => {
		statusMessage.value = message
	}, 100)
}
