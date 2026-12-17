export type WishStatus = 'Pending' | 'Approved' | 'Rejected'

export interface Wish {
	id: string
	childId: string
	title: string
	description: string | null
	// 1 is the wish the child wants most.
	priority: number
	status: WishStatus
}

export interface WishInput {
	title: string
	description: string | null
	priority: number
}
