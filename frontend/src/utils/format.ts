export function formatDate(iso: string): string {
	const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(iso)
	if (!match) return iso
	const [, year, month, day] = match
	return `${day}.${month}.${year}`
}

export function todayIso(): string {
	const now = new Date()
	const year = now.getFullYear()
	const month = String(now.getMonth() + 1).padStart(2, '0')
	const day = String(now.getDate()).padStart(2, '0')
	return `${year}-${month}-${day}`
}

export function formatPoints(points: number): string {
	return points > 0 ? `+${points}` : String(points)
}

// Text color for a points value: the same colors as the status badge.
export function pointsClass(points: number): string {
	if (points > 0) return 'text-nice'
	if (points < 0) return 'text-naughty'
	return 'text-review'
}
