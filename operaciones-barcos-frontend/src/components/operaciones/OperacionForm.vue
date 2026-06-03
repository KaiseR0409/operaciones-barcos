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
  index: {
    type: Number,
    required: true,
  },
  removable: {
    type: Boolean,
    default: false,
  },
})

const emit = defineEmits(['update', 'remove'])
const touched = ref(false)

const form = reactive({
  turno: '',
  estado: 'En Progreso',
  idBodega: '',
  idTipoOperacion: '',
  tonelaje: '',
  observaciones: '',
})

const bodegaSeleccionada = computed(() =>
  props.nave.bodegas?.find((bodega) => bodega.idBodega === Number(form.idBodega)),
)

const valid = computed(
  () =>
    Boolean(form.turno.trim()) &&
    Boolean(form.estado) &&
    Boolean(Number(form.idBodega)) &&
    Boolean(Number(form.idTipoOperacion)) &&
    Number(form.tonelaje) > 0,
)

function buildPayload() {
  return {
    turno: form.turno.trim(),
    estado: form.estado,
    idBodega: Number(form.idBodega),
    idTipoOperacion: Number(form.idTipoOperacion),
    tonelaje: Number(form.tonelaje),
    observaciones: form.observaciones.trim() || null,
    valid: valid.value,
  }
}

function updateForm() {
  emit('update', buildPayload())
}

function touchAndUpdate() {
  touched.value = true
  updateForm()
}

defineExpose({
  touchAndUpdate,
})
</script>

<template>
  <section
    class="animate-fade-up rounded-[2rem] border border-white/10 bg-white/8 p-5 shadow-2xl shadow-sky-950/30 backdrop-blur-xl sm:p-7"
  >
    <div class="flex flex-col gap-2 border-b border-white/10 pb-6 sm:flex-row sm:items-end sm:justify-between">
      <div>
        <h2 class="text-xl font-semibold text-white">Operacion {{ index + 1 }}</h2>
        <p class="mt-1 text-sm text-slate-300">
          Nave {{ nave.nViaje }} - {{ nave.nombre || 'Sin nombre' }}
        </p>
      </div>

      <button
        class="rounded-full border border-white/15 px-4 py-2 text-xs font-bold text-white transition duration-300 hover:border-red-200 hover:bg-red-500/15 disabled:cursor-not-allowed disabled:opacity-50"
        type="button"
        :disabled="!removable"
        @click="$emit('remove')"
      >
        Quitar
      </button>
    </div>

    <div class="mt-6 grid gap-5 md:grid-cols-2">
      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Turno</span>
        <input
          v-model="form.turno"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          type="text"
          placeholder="Ej: Dia, Noche, Turno A"
          @input="updateForm"
          @blur="touched = true"
        />
        <span v-if="touched && !form.turno.trim()" class="mt-2 block text-sm text-cyan-100">
          El turno es obligatorio.
        </span>
      </label>

      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Estado</span>
        <select
          v-model="form.estado"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          @change="updateForm"
          @blur="touched = true"
        >
          <option class="bg-slate-950" value="En Progreso">En Progreso</option>
          <option class="bg-slate-950" value="Terminado">Terminado</option>
        </select>
      </label>

      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Tipo de operacion</span>
        <select
          v-model="form.idTipoOperacion"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          @change="updateForm"
          @blur="touched = true"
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
          @change="updateForm"
          @blur="touched = true"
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
          @input="updateForm"
          @blur="touched = true"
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
        @input="updateForm"
      ></textarea>
    </label>
  </section>
</template>
