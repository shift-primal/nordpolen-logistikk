import { request } from '@/services/api'
import type { Dashboard } from '@/types/dashboard'

export function getDashboard(): Promise<Dashboard> {
	return request<Dashboard>('/dashboard')
}
