export class ApiError extends Error {
	status: number
	errors?: Record<string, string[]>

	constructor(status: number, message: string, errors?: Record<string, string[]>) {
		super(message)
		this.name = 'ApiError'
		this.status = status
		this.errors = errors
	}
}

export async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
	const headers = new Headers(init.headers)
	headers.set('Accept', 'application/json')
	if (init.body !== undefined) {
		headers.set('Content-Type', 'application/json')
	}

	let res: Response
	try {
		res = await fetch(`/api${path}`, { ...init, headers })
	} catch {
		throw new ApiError(0, 'Network error')
	}

	if (!res.ok) {
		let errors: Record<string, string[]> | undefined
		if (res.headers.get('content-type')?.includes('json')) {
			try {
				const body = await res.json()
				errors = body?.errors
			} catch {
				// An empty or cut-off JSON body: keep errors undefined.
			}
		}
		throw new ApiError(res.status, `HTTP ${res.status}`, errors)
	}

	if (res.status === 204) {
		return undefined as T
	}

	return res.json()
}
