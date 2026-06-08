<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppPageShell from '@/components/layout/AppPageShell.vue'
import PageHeader from '@/components/layout/PageHeader.vue'
import BodegasProgress from '@/components/operaciones/BodegasProgress.vue'
import OperacionesTable from '@/components/operaciones/OperacionesTable.vue'
import { API_BASE_URL, useAuthStore } from '@/stores/auth'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const nave = ref(null)
const operaciones = ref([])
const loading = ref(false)
const error = ref('')

const idNave = computed(() => Number(route.params.idNave))
const operacionesNave = computed(() =>
    operaciones.value
        .filter((operacion) => operacion.idNave === idNave.value)
        .sort((a, b) => new Date(b.fechaOperacion) - new Date(a.fechaOperacion)),
)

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
        const [naveResponse, operacionesResponse] = await Promise.all([
            fetch(`${API_BASE_URL}/api/Naves/${idNave.value}`, { headers: authHeaders() }),
            fetch(`${API_BASE_URL}/api/Operacion`, { headers: authHeaders() }),
        ])

        if ((await handleUnauthorized(naveResponse)) || (await handleUnauthorized(operacionesResponse))) {
            return
        }

        if (!naveResponse.ok) {
            error.value = 'No se pudo cargar la nave seleccionada.'
            return
        }

        if (!operacionesResponse.ok) {
            error.value = 'No se pudieron cargar las operaciones.'
            return
        }

        nave.value = await naveResponse.json()
        operaciones.value = await operacionesResponse.json()
    } catch {
        error.value = 'No hay conexion con el servidor.'
    } finally {
        loading.value = false
    }
}

async function toggleEstadoOperacion(operacion) {
    error.value = ''

    const nuevoEstado = operacion.estado === 'Terminado' ? 'En Progreso' : 'Terminado'

    try {
        const response = await fetch(`${API_BASE_URL}/api/Operacion/${operacion.idOperacion}/estado`, {
            method: 'PATCH',
            headers: authHeaders(),
            body: JSON.stringify({
                estado: nuevoEstado,
            }),
        })

        if (await handleUnauthorized(response)) return

        if (!response.ok) {
            error.value = await readError(response, 'No se pudo actualizar el estado de la operacion.')
            return
        }

        operaciones.value = operaciones.value.map((item) =>
            item.idOperacion === operacion.idOperacion
                ? {
                    ...item,
                    estado: nuevoEstado,
                    idFormularioNavigation: item.idFormularioNavigation
                        ? {
                            ...item.idFormularioNavigation,
                            estado: nuevoEstado,
                        }
                        : item.idFormularioNavigation,
                }
                : item,
        )

        const operacionesActuales = operaciones.value.filter((item) => item.idNave === idNave.value)
        const viajeFinalizado =
            operacionesActuales.length > 0 &&
            operacionesActuales.every((item) => item.estado === 'Terminado')

        nave.value = {
            ...nave.value,
            activo: !viajeFinalizado,
            estado: viajeFinalizado ? 'Viaje finalizado' : 'Activo',
        }
    } catch {
        error.value = 'No hay conexion con el servidor.'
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
    <AppPageShell content-class="max-w-7xl">
        <PageHeader eyebrow="Operaciones" :title="`Operaciones de nave: ${nave?.nViaje ?? ''}`"
            :subtitle="nave?.nombre || 'Detalle operativo de la nave seleccionada.'">
            <template #actions>
                <div class="flex flex-col gap-3 sm:flex-row">
                    <button
                        class="h-11 rounded-full bg-cyan-300 px-5 text-sm font-bold text-slate-950 transition duration-300 hover:-translate-y-0.5 hover:bg-white"
                        type="button" @click="router.push({ name: 'agregar-operacion', params: { idNave } })">
                        Agregar operacion
                    </button>
                    <button
                        class="h-11 rounded-full border border-white/15 px-5 text-sm font-semibold text-white transition duration-300 hover:-translate-y-0.5 hover:border-cyan-200 hover:bg-white/10"
                        type="button" @click="router.push({ name: 'menu' })">
                        Volver
                    </button>
                </div>
            </template>
        </PageHeader>

        <div v-if="loading"
            class="mt-8 flex min-h-64 items-center justify-center rounded-[2rem] border border-white/10 bg-white/8">
            <span class="h-8 w-8 animate-spin rounded-full border-2 border-cyan-200/25 border-t-cyan-200"></span>
        </div>

        <p v-else-if="error"
            class="mt-8 rounded-3xl border border-red-200/20 bg-red-500/15 px-5 py-4 text-sm text-red-50">
            {{ error }}
        </p>

        <div v-else-if="nave" class="mt-8 space-y-6">
            <BodegasProgress :bodegas="nave.bodegas ?? []" />
            <OperacionesTable :operaciones="operacionesNave" @toggle-estado="toggleEstadoOperacion" />
        </div>
    </AppPageShell>
</template>
