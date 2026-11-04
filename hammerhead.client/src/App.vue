<script setup lang="ts">
import Button from "primevue/button";
import Toast from "primevue/toast";
</script>

<template>
  <main class="min-h-screen bg-slate-950 px-6 py-16 text-slate-50">
    <div class="mx-auto max-w-3xl rounded-2xl border border-slate-800 bg-slate-900 p-8 shadow-2xl">
      <p class="mb-3 text-sm uppercase tracking-[0.2em] text-cyan-400">Hammerhead</p>
      <h1 class="text-4xl font-bold tracking-tight">Vue + .NET 10 app ready</h1>
      <p class="mt-4 text-lg text-slate-300">
        This frontend includes PrimeVue, PrimeIcons, Pinia, and Tailwind styling, and is configured
        to proxy API requests through the ASP.NET backend.
      </p>
      <img :src="`/api/projects/2/images/1/content`" :alt="`Image for proj`" loading="lazy" />
      <div class="mt-8 flex gap-4">
        <Button label="Primary action" class="p-button-success" />
        <Button label="Secondary" severity="secondary" outlined />
      </div>
    </div>
  </main>
  <Toast />
</template>

<style scoped></style>
