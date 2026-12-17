import { request } from '@/services/api'
import type { ChildEvent, EventInput } from '@/types/event'

export function getEvents(childId: string): Promise<ChildEvent[]> {
	return request<ChildEvent[]>(`/children/${encodeURIComponent(childId)}/events`)
}

export function createEvent(childId: string, input: EventInput): Promise<ChildEvent> {
	return request<ChildEvent>(`/children/${encodeURIComponent(childId)}/events`, {
		method: 'POST',
		body: JSON.stringify(input),
	})
}
