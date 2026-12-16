import { request } from '@/services/api'
import type { Child, ChildInput } from '@/types/child'

export function getChildren(): Promise<Child[]> {
	return request<Child[]>('/children')
}

export function getChild(id: string): Promise<Child> {
	return request<Child>(`/children/${encodeURIComponent(id)}`)
}

export function createChild(input: ChildInput): Promise<Child> {
	return request<Child>('/children', { method: 'POST', body: JSON.stringify(input) })
}
