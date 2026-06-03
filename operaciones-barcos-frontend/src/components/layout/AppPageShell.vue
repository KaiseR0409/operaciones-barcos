<script setup>
defineProps({
  contentClass: {
    type: String,
    default: '',
  },
})
</script>

<template>
  <main class="relative min-h-screen overflow-hidden bg-[#051225] text-white">
    <div class="absolute inset-0 bg-[linear-gradient(135deg,#051225_0%,#08203f_48%,#020817_100%)]"></div>
    <div
      class="absolute inset-0 bg-[linear-gradient(rgba(255,255,255,0.045)_1px,transparent_1px),linear-gradient(90deg,rgba(255,255,255,0.045)_1px,transparent_1px)] bg-[size:48px_48px] opacity-25"
    ></div>
    <div class="absolute inset-x-0 top-0 h-1 bg-cyan-300/70"></div>

    <section class="relative z-10 mx-auto min-h-screen w-full px-4 py-8 sm:px-6 lg:px-8" :class="contentClass">
      <slot />
    </section>
  </main>
</template>
