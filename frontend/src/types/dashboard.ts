// The parts of GET /api/dashboard that the start page uses.
// The endpoint also sends byCountry and topChildren, which we don't show yet.
export interface Dashboard {
	totals: {
		children: number
		events: number
		approvedWishes: number
	}
	byStatus: {
		nice: number
		underReview: number
		naughty: number
	}
	recentEvents: RecentEvent[]
}

export interface RecentEvent {
	id: string
	childId: string
	childName: string
	description: string
	date: string
	points: number
}
