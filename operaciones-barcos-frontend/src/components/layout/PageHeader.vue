<script setup>
defineProps({
  eyebrow: {
    type: String,
    required: true,
  },
  title: {
    type: String,
    required: true,
  },
  subtitle: {
    type: String,
    default: '',
  },
})
</script>

<template>
  <header
    class="animate-fade-up flex flex-col gap-5 border-b border-white/10 pb-6 sm:flex-row sm:items-center sm:justify-between"
  >
    <div>
      <p class="text-sm font-semibold uppercase tracking-[0.24em] text-cyan-200/80">{{ eyebrow }}</p>
      <h1 class="mt-3 text-3xl font-semibold text-white sm:text-4xl">
        {{ title }}
      </h1>
      <p v-if="subtitle" class="mt-2 text-sm text-slate-300">{{ subtitle }}</p>
    </div>

    <div v-if="$slots.actions">
      <slot name="actions" />
    </div>
  </header>
</template>
