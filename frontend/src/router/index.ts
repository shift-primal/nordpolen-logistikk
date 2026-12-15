import { createRouter, createWebHistory } from 'vue-router'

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
		},
	],
})

export default router
