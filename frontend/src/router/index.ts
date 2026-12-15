import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
	history: createWebHistory(import.meta.env.BASE_URL),
	routes: [
		{
			path: '/child/:id',
			name: 'ChildPage',
			component: () => import('../components/ChildPage.vue')
		}
	],

})

export default router
