<script setup>
import { computed, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const router = useRouter()
const form = reactive({
  email: '',
  password: '',
})
const touched = ref(false)
const success = ref(false)

const emailInvalid = computed(() => touched.value && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email))
const passwordInvalid = computed(() => touched.value && form.password.length < 6)
const canSubmit = computed(() => form.email.trim() && form.password.length >= 6 && !auth.loading)

async function submitLogin() {
  touched.value = true
  success.value = false

  if (!canSubmit.value) return

  const logged = await auth.login({
    email: form.email.trim(),
    password: form.password,
  })

  if (logged) {
    success.value = true
    router.push({ name: 'menu' })
  }
}
</script>

<template>
  <form
    class="animate-fade-up w-full max-w-md rounded-[2rem] border border-white/12 bg-white/10 p-6 text-white shadow-2xl shadow-sky-950/40 backdrop-blur-xl sm:p-8"
    @submit.prevent="submitLogin">
    <div class="mb-8">
      <p class="text-sm font-semibold uppercase tracking-[0.24em] text-cyan-200/80">Operaciones</p>
      <h1 class="mt-3 text-3xl font-semibold tracking-normal text-white sm:text-4xl">Iniciar sesion</h1>
      <p class="mt-3 text-sm leading-6 text-slate-200">
        Acceso al panel de gestion de naves, bodegas y operaciones.
      </p>
    </div>

    <div class="space-y-5">
      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Correo</span>
        <input v-model="form.email"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          type="email" autocomplete="email" placeholder="usuario@empresa.cl" />
        <span v-if="emailInvalid" class="mt-2 block text-sm text-cyan-100">
          Ingresa un correo válido.
        </span>
      </label>

      <label class="block">
        <span class="mb-2 block text-sm font-medium text-slate-100">Contraseña</span>
        <input v-model="form.password"
          class="h-12 w-full rounded-full border border-white/15 bg-slate-950/45 px-5 text-white outline-none transition duration-300 placeholder:text-slate-400 focus:border-cyan-300 focus:bg-slate-950/65 focus:ring-4 focus:ring-cyan-300/15"
          type="password" autocomplete="current-password" placeholder="Minimo 6 caracteres" />
        <span v-if="passwordInvalid" class="mt-2 block text-sm text-cyan-100">
          La contraseña debe tener al menos 6 caracteres.
        </span>
      </label>
    </div>

    <button
      class="mt-8 flex h-12 w-full items-center justify-center rounded-full bg-cyan-300 px-6 text-sm font-bold text-slate-950 shadow-lg shadow-cyan-950/30 transition duration-300 hover:-translate-y-0.5 hover:bg-white hover:shadow-cyan-300/20 disabled:cursor-not-allowed disabled:opacity-60 disabled:hover:translate-y-0"
      type="submit" :disabled="!canSubmit">
      <span v-if="auth.loading"
        class="h-5 w-5 animate-spin rounded-full border-2 border-slate-950/25 border-t-slate-950"></span>
      <span v-else>Ingresar</span>
    </button>

    <p v-if="auth.error" class="mt-5 rounded-2xl border border-red-200/20 bg-red-500/15 px-4 py-3 text-sm text-red-50">
      {{ auth.error }}
    </p>

    <p v-if="success" class="mt-5 rounded-2xl border border-cyan-200/20 bg-cyan-300/15 px-4 py-3 text-sm text-cyan-50">
      Sesion iniciada correctamente.
    </p>
  </form>
</template>
