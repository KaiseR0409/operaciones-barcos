import { createRouter, createWebHistory } from 'vue-router'
import LoginView from '@/views/LoginView.vue'
import MenuView from '@/views/MenuView.vue'
import CrearNave from '@/views/AgregarNaveView.vue'
import AgregarOperacion from '@/views/AgregarOperacion.vue'
import VerOperacion from '@/views/VerOperacion.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'login',
      component: LoginView,
    },
    {
      path: '/menu',
      name: 'menu',
      component: MenuView,
      meta: {
        requiresAuth: true,
      },
    },
    {
      path: '/menu/agregar-nave',
      name: 'agregar-nave',
      component: CrearNave,
      meta: {
        requiresAuth: true,
      },
    },
    {
      path: '/naves/:idNave/agregar-operacion',
      name: 'agregar-operacion',
      component: AgregarOperacion,
      meta: {
        requiresAuth: true,
      },
    },
    {
      path: '/naves/:idNave/ver-operacion',
      name: 'ver-operacion',
      component: VerOperacion,
      meta: {
        requiresAuth: true,
      }
    },
  ],
})

router.beforeEach((to) => {
  const hasToken = Boolean(localStorage.getItem('auth_token'))

  if (to.meta.requiresAuth && !hasToken) {
    return { name: 'login' }
  }

  if (to.name === 'login' && hasToken) {
    return { name: 'menu' }
  }
})

export default router
