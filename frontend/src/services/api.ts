export class ApiError extends Error {
	status: number
	errors?: Record<string, string[]>
	// The `detail` of a problem response: the backend's own message to the user.
	detail?: string

	constructor(
		status: number,
		message: string,
		errors?: Record<string, string[]>,
		detail?: string,
	) {
		super(message)
		this.name = 'ApiError'
		this.status = status
		this.errors = errors
		this.detail = detail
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
		let detail: string | undefined
		if (res.headers.get('content-type')?.includes('json')) {
			try {
				const body = await res.json()
				errors = body?.errors
				if (typeof body?.detail === 'string') detail = body.detail
			} catch {
				// An empty or cut-off JSON body: keep errors and detail undefined.
			}
		}
		throw new ApiError(res.status, `HTTP ${res.status}`, errors, detail)
	}

	if (res.status === 204) {
		return undefined as T
	}

	return res.json()
}
