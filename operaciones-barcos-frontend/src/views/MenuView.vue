<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AppPageShell from '@/components/layout/AppPageShell.vue'
import NavesTable from '@/components/naves/NavesTable.vue'
import { API_BASE_URL, useAuthStore } from '@/stores/auth'

const router = useRouter()
const auth = useAuthStore()
const naves = ref([])
const loading = ref(false)
const error = ref('')

const displayName = computed(() => auth.user?.nombre || auth.user?.email || 'usuario')

async function loadNaves() {
  loading.value = true
  error.value = ''

  try {
    const response = await fetch(`${API_BASE_URL}/api/Naves`, {
      headers: {
        Authorization: `Bearer ${auth.token}`,
      },
    })

    if (response.status === 401) {
      auth.logout()
      router.push({ name: 'login' })
      return
    }

    if (!response.ok) {
      error.value = 'No se pudieron cargar las naves.'
      return
    }

    naves.value = await response.json()
  } catch {
    error.value = 'No hay conexion con el servidor.'
  } finally {
    loading.value = false
  }
}

function logout() {
  auth.logout()
  router.push({ name: 'login' })
}

function irAgregarOperacion(nave) {
  router.push({
    name: 'agregar-operacion',
    params: {
      idNave: nave.idNave,
    },
  })
}

function irVerOperaciones(nave) {
  router.push({
    name: 'ver-operacion',
    params: {
      idNave: nave.idNave,
    },
  })
}

onMounted(loadNaves)
</script>

<template>
  <AppPageShell content-class="flex max-w-7xl flex-col">
    <header
      class="animate-fade-up flex flex-col gap-5 border-b border-white/10 pb-6 sm:flex-row sm:items-center sm:justify-between">
      <div>
        <p class="text-sm font-semibold uppercase tracking-[0.24em] text-cyan-200/80">Panel operativo</p>
        <h1 class="mt-3 text-3xl font-semibold text-white sm:text-4xl">
          Bienvenido! <span class="text-cyan-200">{{ displayName }}</span>
        </h1>
      </div>

      <button
        class="h-11 rounded-full border border-white/15 px-5 text-sm font-semibold text-white transition duration-300 hover:-translate-y-0.5 hover:border-cyan-200 hover:bg-white/10"
        type="button" @click="logout">
        Cerrar sesion
      </button>
    </header>

    <section
      class="animate-fade-up mt-8 rounded-[2rem] border border-white/10 bg-white/8 shadow-2xl shadow-sky-950/30 backdrop-blur-xl">
      <div class="flex flex-col gap-3 border-b border-white/10 p-5 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 class="text-xl font-semibold text-white">Naves registradas</h2>
          <p class="mt-1 text-sm text-slate-300">Informacion principal para gestionar operaciones.</p>
        </div>

        <div class="flex gap-3">
          <button
            class="h-11 rounded-full bg-cyan-300 px-5 text-sm font-bold text-slate-950 transition duration-300 hover:-translate-y-0.5 hover:bg-white"
            type="button" @click="loadNaves">
            Actualizar
          </button>
          <button
            class="h-11 rounded-full border border-white/15 px-5 text-sm font-bold text-white transition duration-300 hover:-translate-y-0.5 hover:border-cyan-200 hover:bg-white/10"
            type="button" @click="router.push({ name: 'agregar-nave' })">
            Agregar nave
          </button>
        </div>
      </div>

      <div v-if="loading" class="flex min-h-64 items-center justify-center p-8">
        <span class="h-8 w-8 animate-spin rounded-full border-2 border-cyan-200/25 border-t-cyan-200"></span>
      </div>

      <div v-else-if="error" class="p-5">
        <p class="rounded-3xl border border-red-200/20 bg-red-500/15 px-5 py-4 text-sm text-red-50">
          {{ error }}
        </p>
      </div>

      <div v-else-if="naves.length === 0" class="p-8 text-center text-slate-300">
        No hay naves registradas.
      </div>

      <NavesTable
        v-else
        :naves="naves"
        @agregar-operacion="irAgregarOperacion"
        @ver-operaciones="irVerOperaciones"
      />
    </section>
  </AppPageShell>
</template>
