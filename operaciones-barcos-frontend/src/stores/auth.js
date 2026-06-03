import { defineStore } from 'pinia'

export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'https://localhost:7169'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('auth_token'),
    user: JSON.parse(localStorage.getItem('auth_user') ?? 'null'),
    loading: false,
    error: '',
  }),
  actions: {
    async login(credentials) {
      this.loading = true
      this.error = ''

      try {
        const response = await fetch(`${API_BASE_URL}/api/Auth/login`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
          },
          body: JSON.stringify(credentials),
        })

        if (!response.ok) {
          this.error = response.status === 401 ? 'Credenciales invalidas.' : 'No se pudo iniciar sesion.'
          return false
        }

        const data = await response.json()
        this.token = data.token
        this.user = {
          idUsuario: data.idUsuario,
          email: data.email,
          nombre: data.nombre,
          expiration: data.expiration,
        }

        localStorage.setItem('auth_token', data.token)
        localStorage.setItem('auth_user', JSON.stringify(this.user))

        return true
      } catch {
        this.error = 'No hay conexion con el servidor.'
        return false
      } finally {
        this.loading = false
      }
    },
    logout() {
      this.token = null
      this.user = null
      this.error = ''
      localStorage.removeItem('auth_token')
      localStorage.removeItem('auth_user')
    },
  },
})
