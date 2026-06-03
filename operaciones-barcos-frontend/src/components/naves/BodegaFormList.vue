<script setup>
import { computed } from 'vue'

const props = defineProps({
  modelValue: {
    type: Array,
    required: true,
  },
  touched: {
    type: Boolean,
    default: false,
  },
})

const totalCargaMaxima = computed(() =>
  props.modelValue.reduce((total, bodega) => total + Number(bodega.cargaMaxima || 0), 0),
)

function addBodega() {
  props.modelValue.push({
    nombre: '',
    cargaMaxima: '',
    cargaActual: 0,
    activo: true,
  })
}

function removeBodega(index) {
  if (props.modelValue.length === 1) return

  props.modelValue.splice(index, 1)
}
</script>

<template>
  <section class="mt-8 border-t border-white/10 pt-8">
    <div class="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
      <div>
        <h2 class="text-xl font-semibold text-white">Bodegas</h2>
        <p class="mt-1 text-sm text-slate-300">
          Capacidad total configurada: {{ totalCargaMaxima }} toneladas.
        </p>
      </div>

      <button
        class="h-11 rounded-full bg-cyan-300 px-5 text-sm font-bold text-slate-950 transition duration-300 hover:-translate-y-0.5 hover:bg-white"
        type="button"
        @click="addBodega"
      >
        Agregar bodega
      </button>
    </div>

    <div class="mt-5 space-y-4">
      <article
        v-for="(bodega, index) in modelValue"
        :key="index"
        class="rounded-[1.5rem] border border-white/10 bg-slate-950/30 p-4"
      >
        <div class="mb-4 flex items-center justify-between gap-3">
          <h3 class="font-semibold text-cyan-100">Bodega {{ index + 1 }}</h3>
          <button
            class="rounded-full border border-white/15 px-4 py-2 text-xs font-bold text-white transition duration-300 hover:border-red-200 hover:bg-red-500/15 disabled:cursor-not-allowed disabled:opacity-50"
            type="button"
            :disabled="modelValue.length === 1"
            @click="removeBodega(index)"
          >
            Quitar
          </button>
        </div>

        <div class="grid gap-4 md:grid-cols-[minmax(0,1.2fr)_minmax(0,1fr)_minmax(0,1fr)_auto] md:items-start">
          <label class="block">
            <span class="mb-2 block text-sm font-medium text-slate-100">Nombre</span>
            <input
              v-model="bodega.nombre"
              class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
              type="text"
              placeholder="Bodega 01"
            />
            <span v-if="touched && !bodega.nombre.trim()" class="mt-2 block text-sm text-cyan-100">
              El nombre es obligatorio.
            </span>
          </label>

          <label class="block">
            <span class="mb-2 block text-sm font-medium text-slate-100">Carga maxima</span>
            <input
              v-model="bodega.cargaMaxima"
              class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
              type="number"
              min="0"
              step="0.01"
              placeholder="0"
            />
            <span v-if="touched && Number(bodega.cargaMaxima) <= 0" class="mt-2 block text-sm text-cyan-100">
              Debe ser mayor a 0.
            </span>
          </label>

          <label class="block">
            <span class="mb-2 block text-sm font-medium text-slate-100">Carga actual</span>
            <input
              v-model="bodega.cargaActual"
              class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
              type="number"
              min="0"
              step="0.01"
              placeholder="0"
            />
            <span
              v-if="
                touched &&
                (Number(bodega.cargaActual || 0) < 0 ||
                  Number(bodega.cargaActual || 0) > Number(bodega.cargaMaxima || 0))
              "
              class="mt-2 block text-sm text-cyan-100"
            >
              No puede superar la carga maxima.
            </span>
          </label>

          <label class="mt-8 flex h-12 items-center gap-3 rounded-full border border-white/10 bg-slate-950/35 px-4 text-sm text-slate-100 md:mt-8">
            <input v-model="bodega.activo" class="h-4 w-4 accent-cyan-300" type="checkbox" />
            Activa
          </label>
        </div>
      </article>
    </div>
  </section>
</template>
