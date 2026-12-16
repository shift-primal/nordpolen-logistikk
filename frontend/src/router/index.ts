import { createRouter, createWebHistory } from 'vue-router'

declare module 'vue-router' {
	interface RouteMeta {
		title?: string
	}
}

const router = createRouter({
	history: createWebHistory(import.meta.env.BASE_URL),
	routes: [
		{
			path: '/',
			redirect: { name: 'children' },
		},
		{
			path: '/children',
			name: 'children',
			component: () => import('@/views/ChildListView.vue'),
			meta: { title: 'Barn' },
		},
		{
			path: '/children/new',
			name: 'child-new',
			component: () => import('@/views/ChildCreateView.vue'),
			meta: { title: 'Registrer barn' },
		},
		{
			path: '/children/:id',
			name: 'child',
			component: () => import('@/views/ChildDetailView.vue'),
			meta: { title: 'Barn' },
		},
		{
			path: '/:pathMatch(.*)*',
			name: 'not-found',
			component: () => import('@/views/NotFoundView.vue'),
			meta: { title: 'Fant ikke siden' },
		},
	],
})

router.afterEach((to) => {
	document.title = to.meta.title
		? `${to.meta.title} | Nordpolen Logistikk`
		: 'Nordpolen Logistikk'
})

export default router
