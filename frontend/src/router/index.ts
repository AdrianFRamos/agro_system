import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  {
    path: '/',
    name: 'Dashboard',
    component: () => import("../views/DashboardView.vue")
  },
  {
    path: '/fazendas',
    name: 'Fazendas',
    component: () => import("../views/HomeView.vue")
  },
  {
    path: '/safras',
    name: 'Safras',
    component: () => import("../views/HomeView.vue")
  },
  {
    path: '/atividades',
    name: 'Atividades',
    component: () => import("../views/HomeView.vue")
  },
  {
    path: '/fiscal',
    name: 'Fiscal',
    component: () => import("../views/HomeView.vue")
  },
  {
    path: '/about',
    name: 'About',
    component: () => import("../views/AboutView.vue")
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router

