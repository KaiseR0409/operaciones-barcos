<script setup>
defineProps({
  bodegas: {
    type: Array,
    required: true,
  },
})

function porcentajeCarga(bodega) {
  if (!bodega.cargaMaxima || bodega.cargaMaxima <= 0) return 0

  return Math.min(100, Math.round((Number(bodega.cargaActual || 0) / Number(bodega.cargaMaxima)) * 100))
}

function formatTonelaje(value) {
  return new Intl.NumberFormat('es-CL', {
    maximumFractionDigits: 2,
  }).format(value ?? 0)
}
</script>

<template>
  <section
    class="animate-fade-up rounded-[2rem] border border-white/10 bg-white/8 p-5 shadow-2xl shadow-sky-950/30 backdrop-blur-xl sm:p-7">
    <div class="mb-6">
      <h2 class="text-xl font-semibold text-white">Carga por bodega</h2>
      <p class="mt-1 text-sm text-slate-300">Estado actual de capacidad disponible por bodega.</p>
    </div>

    <div v-if="bodegas.length === 0"
      class="rounded-3xl border border-cyan-200/15 bg-cyan-300/10 px-5 py-4 text-sm text-cyan-50">
      Esta nave no tiene bodegas registradas.
    </div>

    <div v-else class="space-y-5">
      <article v-for="bodega in bodegas" :key="bodega.idBodega">
        <div class="mb-2 flex flex-col gap-1 sm:flex-row sm:items-end sm:justify-between">
          <div>
            <h3 class="font-semibold text-white">{{ bodega.nombre }}</h3>
            <p class="text-sm text-slate-300">
              {{ formatTonelaje(bodega.cargaActual) }} / {{ formatTonelaje(bodega.cargaMaxima) }} toneladas
            </p>
          </div>
          <span class="text-sm font-semibold text-cyan-100">{{ porcentajeCarga(bodega) }}%</span>
        </div>

        <div class="h-4 overflow-hidden rounded-full border border-white/10 bg-slate-950/55">
          <div class="h-full rounded-full bg-cyan-300 transition-all duration-700"
            :style="{ width: `${porcentajeCarga(bodega)}%` }"></div>
        </div>
      </article>
    </div>
  </section>
</template>
