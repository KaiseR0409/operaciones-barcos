<script setup>
defineProps({
  operaciones: {
    type: Array,
    required: true,
  },
})

defineEmits(['toggle-estado'])

function formatDate(value) {
  if (!value) return 'Sin fecha'

  return new Intl.DateTimeFormat('es-CL', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  }).format(new Date(value))
}

function formatTonelaje(value) {
  return new Intl.NumberFormat('es-CL', {
    maximumFractionDigits: 2,
  }).format(value ?? 0)
}

function estadoClass(estado) {
  return estado === 'Terminado'
    ? 'bg-red-400/15 text-red-100 ring-1 ring-red-300/20'
    : 'bg-emerald-400/15 text-emerald-100 ring-1 ring-emerald-300/20'
}

function estadoButtonClass(estado) {
  return estado === 'Terminado'
    ? 'border-emerald-300/25 bg-emerald-400/10 text-emerald-100 hover:bg-emerald-400/20'
    : 'border-red-300/25 bg-red-400/10 text-red-100 hover:bg-red-400/20'
}
</script>

<template>
  <section
    class="animate-fade-up rounded-[2rem] border border-white/10 bg-white/8 shadow-2xl shadow-sky-950/30 backdrop-blur-xl">
    <div class="border-b border-white/10 p-5">
      <h2 class="text-xl font-semibold text-white">Operaciones registradas</h2>
      <p class="mt-1 text-sm text-slate-300">Detalle de movimientos asociados a la nave.</p>
    </div>

    <div v-if="operaciones.length === 0" class="p-8 text-center text-slate-300">
      No hay operaciones registradas para esta nave.
    </div>

    <div v-else class="overflow-x-auto">
      <table class="w-full min-w-[1080px] border-collapse text-left">
        <thead class="bg-slate-950/35 text-xs uppercase tracking-[0.18em] text-cyan-100">
          <tr>
            <th class="px-5 py-4 font-semibold">Operacion</th>
            <th class="px-5 py-4 font-semibold">Estado</th>
            <th class="px-5 py-4 font-semibold">Turno</th>
            <th class="px-5 py-4 font-semibold">Bodega</th>
            <th class="px-5 py-4 font-semibold">Tonelaje</th>
            <th class="px-5 py-4 font-semibold">Usuario</th>
            <th class="px-5 py-4 font-semibold">Formulario</th>
            <th class="px-5 py-4 font-semibold">Fecha</th>
            <th class="px-5 py-4 font-semibold">Observaciones</th>
            <th class="px-5 py-4 font-semibold"> Cambiar estado de operación</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-white/10">
          <tr v-for="operacion in operaciones" :key="operacion.idOperacion"
            class="transition duration-300 hover:bg-white/8">
            <td class="px-5 py-4 font-semibold text-white">
              {{ operacion.idTipoOperacionNavigation?.nombre || `#${operacion.idTipoOperacion}` }}
            </td>
            <td class="px-5 py-4">
              <div class="flex items-center gap-2">
                <span class="rounded-full px-3 py-1 text-xs font-bold" :class="estadoClass(operacion.estado)">
                  {{ operacion.estado || 'Sin estado' }}
                </span>
              </div>
            </td>
            <td class="px-5 py-4 text-slate-200">{{ operacion.turno || 'Sin turno' }}</td>
            <td class="px-5 py-4 text-slate-200">
              {{ operacion.idBodegaNavigation?.nombre || `#${operacion.idBodega}` }}
            </td>
            <td class="px-5 py-4 text-slate-200">{{ formatTonelaje(operacion.tonelaje) }}</td>
            <td class="px-5 py-4 text-slate-200">
              {{ operacion.idUsuarioNavigation?.nombre || operacion.idUsuarioNavigation?.email || 'Sin usuario' }}
            </td>
            <td class="px-5 py-4 text-slate-200">#{{ operacion.idFormulario }}</td>
            <td class="px-5 py-4 text-slate-200">{{ formatDate(operacion.fechaOperacion) }}</td>
            <td class="px-5 py-4 text-slate-200">{{ operacion.observaciones || 'Sin observaciones' }}</td>
            <td> <button
                class="rounded-full border px-2.5 py-0.5 text-[11px] font-bold leading-5 transition duration-300"
                :class="estadoButtonClass(operacion.estado)" type="button" @click="$emit('toggle-estado', operacion)">
                {{ operacion.estado === 'Terminado' ? 'En progreso' : 'Terminar' }}
              </button></td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>
