export function formatDate(iso: string): string {
	const [year, month, day, ...rest] = iso.split('-')
	if (!year || !month || !day || rest.length > 0) return iso
	return `${day}.${month}.${year}`
}

export function todayIso(): string {
	const now = new Date()
	const year = now.getFullYear()
	const month = String(now.getMonth() + 1).padStart(2, '0')
	const day = String(now.getDate()).padStart(2, '0')
	return `${year}-${month}-${day}`
}
