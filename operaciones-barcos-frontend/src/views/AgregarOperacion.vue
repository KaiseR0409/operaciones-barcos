<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppPageShell from '@/components/layout/AppPageShell.vue'
import PageHeader from '@/components/layout/PageHeader.vue'
import OperacionForm from '@/components/operaciones/OperacionForm.vue'
import { API_BASE_URL, useAuthStore } from '@/stores/auth'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const nave = ref(null)
const tiposOperacion = ref([])
const loading = ref(false)
const saving = ref(false)
const error = ref('')
const success = ref('')

const idNave = computed(() => Number(route.params.idNave))

const props = defineProps({
    nave: {
        type: Object,
        required: true
    }
    
})

function authHeaders() {
  return {
    Authorization: `Bearer ${auth.token}`,
    'Content-Type': 'application/json',
  }
}

async function handleUnauthorized(response) {
  if (response.status !== 401) return false

  auth.logout()
  router.push({ name: 'login' })
  return true
}

async function loadData() {
  loading.value = true
  error.value = ''

  try {
    const [naveResponse, tiposResponse] = await Promise.all([
      fetch(`${API_BASE_URL}/api/Naves/${idNave.value}`, { headers: authHeaders() }),
      fetch(`${API_BASE_URL}/api/TiposOperacion`, { headers: authHeaders() }),
    ])

    if ((await handleUnauthorized(naveResponse)) || (await handleUnauthorized(tiposResponse))) {
      return
    }

    if (!naveResponse.ok) {
      error.value = 'No se pudo cargar la nave seleccionada.'
      return
    }

    if (!tiposResponse.ok) {
      error.value = 'No se pudieron cargar los tipos de operacion.'
      return
    }

    nave.value = await naveResponse.json()
    tiposOperacion.value = await tiposResponse.json()
  } catch {
    error.value = 'No hay conexion con el servidor.'
  } finally {
    loading.value = false
  }
}

async function submitOperacion(payload) {
  saving.value = true
  error.value = ''
  success.value = ''

  try {
    const formularioResponse = await fetch(`${API_BASE_URL}/api/Formulario`, {
      method: 'POST',
      headers: authHeaders(),
      body: JSON.stringify({
        idNave: idNave.value,
        idUsuario: auth.user?.idUsuario ?? null,
        observaciones: payload.observaciones,
        estado: 'Abierto',
      }),
    })

    if (await handleUnauthorized(formularioResponse)) return

    if (!formularioResponse.ok) {
      error.value = await readError(formularioResponse, 'No se pudo crear el formulario de la operacion.')
      return
    }

    const formulario = await formularioResponse.json()

    const response = await fetch(`${API_BASE_URL}/api/Operacion`, {
      method: 'POST',
      headers: authHeaders(),
      body: JSON.stringify({
        ...payload,
        idFormulario: formulario.idFormulario,
        idNave: idNave.value,
        idUsuario: auth.user?.idUsuario ?? null,
      }),
    })

    if (await handleUnauthorized(response)) return

    if (!response.ok) {
      error.value = await readError(response, 'No se pudo guardar la operacion.')
      return
    }

    success.value = 'Operacion guardada correctamente.'
    router.push({ name: 'menu' })
  } catch {
    error.value = 'No hay conexion con el servidor.'
  } finally {
    saving.value = false
  }
}

async function readError(response, fallback) {
  try {
    const text = await response.text()
    return text || fallback
  } catch {
    return fallback
  }
}

onMounted(loadData)
</script>

<template>
  <AppPageShell content-class="max-w-6xl">
    <PageHeader
      eyebrow="Nueva operacion"
      :title="`Agregar operacion de nave: ${nave?.nViaje ?? ''}`"
      subtitle="Registra carga o descarga para una bodega de la nave seleccionada."
    >
      <template #actions>
        <button
          class="h-11 rounded-full border border-white/15 px-5 text-sm font-semibold text-white transition duration-300 hover:-translate-y-0.5 hover:border-cyan-200 hover:bg-white/10"
          type="button"
          @click="router.push({ name: 'menu' })"
        >
          Volver
        </button>
      </template>
    </PageHeader>

    <div v-if="loading" class="mt-8 flex min-h-64 items-center justify-center rounded-[2rem] border border-white/10 bg-white/8">
      <span class="h-8 w-8 animate-spin rounded-full border-2 border-cyan-200/25 border-t-cyan-200"></span>
    </div>

    <p v-else-if="error" class="mt-8 rounded-3xl border border-red-200/20 bg-red-500/15 px-5 py-4 text-sm text-red-50">
      {{ error }}
    </p>

    <p
      v-else-if="nave && (nave.bodegas?.length ?? 0) === 0"
      class="mt-8 rounded-3xl border border-cyan-200/15 bg-cyan-300/10 px-5 py-4 text-sm text-cyan-50"
    >
      Esta nave no tiene bodegas disponibles para registrar operaciones.
    </p>

    <OperacionForm
      v-else-if="nave"
      :nave="nave"
      :tipos-operacion="tiposOperacion"
      :loading="saving"
      @submit="submitOperacion"
    >
      <template #secondary-action>
        <button
          class="h-12 rounded-full border border-white/15 px-6 text-sm font-bold text-white transition duration-300 hover:-translate-y-0.5 hover:border-cyan-200 hover:bg-white/10"
          type="button"
          @click="router.push({ name: 'menu' })"
        >
          Cancelar
        </button>
      </template>
    </OperacionForm>

    <p v-if="success" class="mt-6 rounded-3xl border border-cyan-200/20 bg-cyan-300/15 px-5 py-4 text-sm text-cyan-50">
      {{ success }}
    </p>
  </AppPageShell>
</template>
