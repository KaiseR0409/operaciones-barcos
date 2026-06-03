<script setup>
import { computed, reactive, ref } from 'vue'

const props = defineProps({
  nave: {
    type: Object,
    required: true,
  },
  tiposOperacion: {
    type: Array,
    required: true,
  },
  loading: {
    type: Boolean,
    default: false,
  },
})

const emit = defineEmits(['submit'])
const touched = ref(false)

const form = reactive({
  idBodega: '',
  idTipoOperacion: '',
  tonelaje: '',
  observaciones: '',
})

const bodegaSeleccionada = computed(() =>
  props.nave.bodegas?.find((bodega) => bodega.idBodega === Number(form.idBodega)),
)

const formInvalid = computed(
  () => !Number(form.idBodega) || !Number(form.idTipoOperacion) || Number(form.tonelaje) <= 0,
)

function submitForm() {
  touched.value = true

  if (formInvalid.value || props.loading) return

  emit('submit', {
    idBodega: Number(form.idBodega),
    idTipoOperacion: Number(form.idTipoOperacion),
    tonelaje: Number(form.tonelaje),
    observaciones: form.observaciones.trim() || null,
  })
}
</script>

<template>
  <form
    class="animate-fade-up mt-8 rounded-[2rem] border border-white/10 bg-white/8 p-5 shadow-2xl shadow-sky-950/30 backdrop-blur-xl sm:p-7"
    @submit.prevent="submitForm"
  >
    <div class="flex flex-col gap-2 border-b border-white/10 pb-6 sm:flex-row sm:items-end sm:justify-between">
      <div>
        <h2 class="text-xl font-semibold text-white">Datos de la operacion</h2>
        <p class="mt-1 text-sm text-slate-300">
          Nave {{ nave.nViaje }} - {{ nave.nombre || 'Sin nombre' }}
        </p>
      </div>

      <span class="rounded-full bg-cyan-300/15 px-4 py-2 text-sm font-semibold text-cyan-100">
        {{ nave.bodegas?.length ?? 0 }} bodegas
      </span>
    </div>

    <div class="mt-6 grid gap-5 md:grid-cols-2">
      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Tipo de operacion</span>
        <select
          v-model="form.idTipoOperacion"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
        >
          <option class="bg-slate-950" value="">Seleccionar tipo</option>
          <option
            v-for="tipo in tiposOperacion"
            :key="tipo.idTipoOperacion"
            class="bg-slate-950"
            :value="tipo.idTipoOperacion"
          >
            {{ tipo.nombre }}
          </option>
        </select>
        <span v-if="touched && !Number(form.idTipoOperacion)" class="mt-2 block text-sm text-cyan-100">
          Selecciona un tipo de operacion.
        </span>
      </label>

      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Bodega</span>
        <select
          v-model="form.idBodega"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
        >
          <option class="bg-slate-950" value="">Seleccionar bodega</option>
          <option
            v-for="bodega in nave.bodegas"
            :key="bodega.idBodega"
            class="bg-slate-950"
            :value="bodega.idBodega"
          >
            {{ bodega.nombre }} - {{ bodega.cargaActual }}/{{ bodega.cargaMaxima }}
          </option>
        </select>
        <span v-if="touched && !Number(form.idBodega)" class="mt-2 block text-sm text-cyan-100">
          Selecciona una bodega.
        </span>
      </label>

      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Tonelaje</span>
        <input
          v-model="form.tonelaje"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          type="number"
          min="0"
          step="0.01"
          placeholder="0"
        />
        <span v-if="touched && Number(form.tonelaje) <= 0" class="mt-2 block text-sm text-cyan-100">
          El tonelaje debe ser mayor a 0.
        </span>
      </label>
    </div>

    <div
      v-if="bodegaSeleccionada"
      class="mt-5 rounded-3xl border border-cyan-200/15 bg-cyan-300/10 px-5 py-4 text-sm text-cyan-50"
    >
      Carga actual de {{ bodegaSeleccionada.nombre }}:
      {{ bodegaSeleccionada.cargaActual }} de {{ bodegaSeleccionada.cargaMaxima }} toneladas.
    </div>

    <label class="mt-5 block">
      <span class="mb-2 block text-sm font-medium text-slate-100">Observaciones</span>
      <textarea
        v-model="form.observaciones"
        class="min-h-32 w-full resize-y rounded-[1.5rem] border border-white/15 bg-slate-950/45 px-5 py-4 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
        placeholder="Detalle opcional de la operacion"
      ></textarea>
    </label>

    <div class="mt-8 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
      <slot name="secondary-action" />

      <button
        class="flex h-12 items-center justify-center rounded-full bg-cyan-300 px-7 text-sm font-bold text-slate-950 transition duration-300 hover:-translate-y-0.5 hover:bg-white disabled:cursor-not-allowed disabled:opacity-60 disabled:hover:translate-y-0"
        type="submit"
        :disabled="loading"
      >
        <span v-if="loading" class="h-5 w-5 animate-spin rounded-full border-2 border-slate-950/25 border-t-slate-950"></span>
        <span v-else>Agregar operacion</span>
      </button>
    </div>
  </form>
</template>
