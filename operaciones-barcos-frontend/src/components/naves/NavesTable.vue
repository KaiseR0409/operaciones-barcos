<script setup>
defineProps({
  naves: {
    type: Array,
    required: true,
  },
})

defineEmits(['agregar-operacion', 'ver-operaciones'])

function formatDate(value) {
  if (!value) return 'Sin fecha'

  return new Intl.DateTimeFormat('es-CL', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  }).format(new Date(value))
}

function formatTonelaje(value) {
  return new Intl.NumberFormat('es-CL', {
    maximumFractionDigits: 2,
  }).format(value ?? 0)
}

function estadoNave(nave) {
  return nave.estado || (nave.activo ? 'Activo' : 'Viaje finalizado')
}

function estadoNaveClass(nave) {
  return estadoNave(nave) === 'Viaje finalizado'
    ? 'bg-red-400/15 text-red-100 ring-1 ring-red-300/20'
    : 'bg-emerald-400/15 text-emerald-100 ring-1 ring-emerald-300/20'
}
</script>

<template>
  <div class="overflow-x-auto">
    <table class="w-full min-w-[920px] border-collapse text-left">
      <thead class="bg-slate-950/35 text-xs uppercase tracking-[0.18em] text-cyan-100">
        <tr>
          <th class="px-5 py-4 font-semibold">N viaje</th>
          <th class="px-5 py-4 font-semibold">Nombre</th>
          <th class="px-5 py-4 font-semibold">Tipo carga</th>
          <th class="px-5 py-4 font-semibold">Tonelaje max.</th>
          <th class="px-5 py-4 font-semibold">Bodegas</th>
          <th class="px-5 py-4 font-semibold">Estado</th>
          <th class="px-5 py-4 font-semibold">Creacion</th>
          <th class="px-5 py-4 text-right font-semibold">Acciones</th>
        </tr>
      </thead>
      <tbody class="divide-y divide-white/10">
        <tr v-for="nave in naves" :key="nave.idNave" class="transition duration-300 hover:bg-white/8">
          <td class="px-5 py-4 font-semibold text-white">{{ nave.nViaje }}</td>
          <td class="px-5 py-4 text-slate-200">{{ nave.nombre || 'Sin nombre' }}</td>
          <td class="px-5 py-4 text-slate-200">{{ nave.tipoCarga || 'Sin tipo' }}</td>
          <td class="px-5 py-4 text-slate-200">{{ formatTonelaje(nave.tonelajeMaximo) }}</td>
          <td class="px-5 py-4 text-slate-200">{{ nave.bodegas?.length ?? 0 }}</td>
          <td class="px-5 py-4">
            <span
              class="rounded-full px-3 py-1 text-xs font-bold"
              :class="estadoNaveClass(nave)"
            >
              {{ estadoNave(nave) }}
            </span>
          </td>
          <td class="px-5 py-4 text-slate-200">{{ formatDate(nave.fechaCreacion) }}</td>
          <td class="px-5 py-4">
            <div class="flex justify-end gap-2">
              <button
                class="rounded-full bg-cyan-300 px-4 py-2 text-xs font-bold text-slate-950 transition duration-300 hover:-translate-y-0.5 hover:bg-white"
                type="button"
                @click="$emit('agregar-operacion', nave)"
              >
                Agregar operacion
              </button>
              <button
                class="rounded-full border border-white/15 px-4 py-2 text-xs font-bold text-white transition duration-300 hover:-translate-y-0.5 hover:border-cyan-200 hover:bg-white/10"
                type="button"
                @click="$emit('ver-operaciones', nave)"
              >
                Ver operaciones
              </button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
