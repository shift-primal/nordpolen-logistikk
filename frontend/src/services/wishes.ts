import { request } from '@/services/api'
import type { Wish, WishInput } from '@/types/wish'

export function getWishes(childId: string): Promise<Wish[]> {
	return request<Wish[]>(`/children/${encodeURIComponent(childId)}/wishes`)
}

export function getWish(id: string): Promise<Wish> {
	return request<Wish>(`/wishes/${encodeURIComponent(id)}`)
}

export function createWish(childId: string, input: WishInput): Promise<Wish> {
	return request<Wish>(`/children/${encodeURIComponent(childId)}/wishes`, {
		method: 'POST',
		body: JSON.stringify(input),
	})
}

export function approveWish(id: string): Promise<Wish> {
	return request<Wish>(`/wishes/${encodeURIComponent(id)}/approve`, { method: 'POST' })
}

export function rejectWish(id: string): Promise<Wish> {
	return request<Wish>(`/wishes/${encodeURIComponent(id)}/reject`, { method: 'POST' })
}
