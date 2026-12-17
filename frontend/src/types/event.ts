// Named ChildEvent, not Event, so it doesn't shadow the DOM's global Event type.
export interface ChildEvent {
	id: string
	childId: string
	description: string
	date: string
	points: number
}

export interface EventInput {
	description: string
	date: string
	points: number
}
