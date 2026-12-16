export type ChildStatus = 'Nice' | 'UnderReview' | 'Naughty'

export interface Child {
	id: string
	name: string
	birthDate: string
	country: string
	age: number
	score: number
	status: ChildStatus
}

export interface ChildInput {
	name: string
	birthDate: string
	country: string
}
