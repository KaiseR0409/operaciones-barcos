<script setup>
defineProps({
  modelValue: {
    type: Object,
    required: true,
  },
  touched: {
    type: Boolean,
    default: false,
  },
})
</script>

<template>
  <section>
    <div class="flex flex-col gap-2 sm:flex-row sm:items-end sm:justify-between">
      <div>
        <h2 class="text-xl font-semibold text-white">Informacion de la nave</h2>
        <p class="mt-1 text-sm text-slate-300">El numero de viaje debe ser unico.</p>
      </div>

      <label
        class="flex items-center gap-3 rounded-full border border-white/10 bg-slate-950/35 px-4 py-2 text-sm text-slate-100">
        <input v-model="modelValue.activo" class="h-4 w-4 accent-cyan-300" type="checkbox" />
        Activa
      </label>
    </div>

    <div class="mt-6 grid gap-5 md:grid-cols-3">
      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">N viaje</span>
        <input v-model="modelValue.nViaje"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          type="text" placeholder="Ej: VIAJE-2026-001" />
        <span v-if="touched && !modelValue.nViaje.trim()" class="mt-2 block text-sm text-cyan-100">
          El numero de viaje es obligatorio.
        </span>
      </label>

      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Nombre</span>
        <input v-model="modelValue.nombre"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          type="text" placeholder="Nombre de la nave" />
      </label>

      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Tipo de carga</span>
        <input v-model="modelValue.tipoCarga"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          type="text" placeholder="Ej: Granel, salmon, general" />
      </label>
    </div>
  </section>
</template>
