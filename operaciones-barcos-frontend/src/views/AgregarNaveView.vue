<script setup>
import { computed, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import AppPageShell from '@/components/layout/AppPageShell.vue'
import PageHeader from '@/components/layout/PageHeader.vue'
import BodegaFormList from '@/components/naves/BodegaFormList.vue'
import NaveForm from '@/components/naves/NaveForm.vue'
import { API_BASE_URL, useAuthStore } from '@/stores/auth'

const router = useRouter()
const auth = useAuthStore()
const loading = ref(false)
const error = ref('')
const success = ref('')
const touched = ref(false)

const form = reactive({
  nViaje: '',
  nombre: '',
  tipoCarga: '',
  activo: true,
  bodegas: [createBodega()],
})

const formInvalid = computed(() => {
  return (
    !form.nViaje.trim() ||
    form.bodegas.some(
      (bodega) =>
        !bodega.nombre.trim() ||
        Number(bodega.cargaMaxima) <= 0 ||
        Number(bodega.cargaActual || 0) < 0 ||
        Number(bodega.cargaActual || 0) > Number(bodega.cargaMaxima || 0),
    )
  )
})

function createBodega() {
  return {
    nombre: '',
    cargaMaxima: '',
    cargaActual: 0,
    activo: true,
  }
}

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

async function submitNave() {
  touched.value = true
  error.value = ''
  success.value = ''

  if (formInvalid.value || loading.value) {
    error.value = 'Revisa los campos antes de guardar.'
    return
  }

  loading.value = true

  try {
    const naveResponse = await fetch(`${API_BASE_URL}/api/Naves/con-bodegas`, {
      method: 'POST',
      headers: authHeaders(),
      body: JSON.stringify({
        nViaje: form.nViaje.trim(),
        nombre: form.nombre.trim() || null,
        tipoCarga: form.tipoCarga.trim() || null,
        activo: form.activo,
        bodegas: form.bodegas.map((bodega) => ({
          nombre: bodega.nombre.trim(),
          cargaMaxima: Number(bodega.cargaMaxima),
          cargaActual: Number(bodega.cargaActual || 0),
          activo: bodega.activo,
        })),
      }),
    })

    if (await handleUnauthorized(naveResponse)) return

    if (!naveResponse.ok) {
      error.value = await readError(naveResponse, 'No se pudo crear la nave.')
      return
    }

    success.value = 'Nave y bodegas creadas correctamente.'
    router.push({ name: 'menu' })
  } catch {
    error.value = 'No hay conexion con el servidor.'
  } finally {
    loading.value = false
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
</script>

<template>
  <AppPageShell content-class="max-w-6xl">
    <PageHeader
      eyebrow="Nueva nave"
      title="Agregar nave"
      subtitle="Completa la informacion principal y sus bodegas."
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

    <form
      class="animate-fade-up mt-8 rounded-[2rem] border border-white/10 bg-white/8 p-5 shadow-2xl shadow-sky-950/30 backdrop-blur-xl sm:p-7"
      @submit.prevent="submitNave"
    >
      <NaveForm :model-value="form" :touched="touched" />
      <BodegaFormList :model-value="form.bodegas" :touched="touched" />

      <p v-if="error" class="mt-6 rounded-3xl border border-red-200/20 bg-red-500/15 px-5 py-4 text-sm text-red-50">
        {{ error }}
      </p>

      <p v-if="success" class="mt-6 rounded-3xl border border-cyan-200/20 bg-cyan-300/15 px-5 py-4 text-sm text-cyan-50">
        {{ success }}
      </p>

      <div class="mt-8 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
        <button
          class="h-12 rounded-full border border-white/15 px-6 text-sm font-bold text-white transition duration-300 hover:-translate-y-0.5 hover:border-cyan-200 hover:bg-white/10"
          type="button"
          @click="router.push({ name: 'menu' })"
        >
          Cancelar
        </button>

        <button
          class="flex h-12 items-center justify-center rounded-full bg-cyan-300 px-7 text-sm font-bold text-slate-950 transition duration-300 hover:-translate-y-0.5 hover:bg-white disabled:cursor-not-allowed disabled:opacity-60 disabled:hover:translate-y-0"
          type="submit"
          :disabled="loading"
        >
          <span v-if="loading" class="h-5 w-5 animate-spin rounded-full border-2 border-slate-950/25 border-t-slate-950"></span>
          <span v-else>Guardar nave</span>
        </button>
      </div>
    </form>
  </AppPageShell>
</template>
