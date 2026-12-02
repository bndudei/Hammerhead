<template>
  <section
    class="mx-auto flex min-h-[65vh] w-full max-w-(--container-page) items-center justify-center px-6 py-16 md:px-10"
  >
    <div class="w-full border-y border-line py-12 text-center md:py-16">
      <p class="mb-4 text-sm font-bold tracking-wide text-bad">403</p>
      <h1 class="text-[clamp(2.5rem,5vw,4rem)]">Access denied</h1>
      <p class="mx-auto mt-5 max-w-[36rem] text-lg text-muted">
        You don't have permission to view this page.
      </p>
      <div class="mt-8 flex justify-center">
        <RouterLink to="/" class="return-home-button sm:inline-flex"> Return home </RouterLink>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { RouterLink } from "vue-router";

defineOptions({ name: "ForbiddenPage" });
</script>

<style scoped>
.return-home-button {
  box-sizing: border-box;
  height: 44px;
  min-height: 44px;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-accent);
  border-radius: 4px;
  background: var(--color-accent);
  padding: 0 18px;
  color: var(--color-on-accent);
  font-size: 15px;
  font-weight: 700;
  line-height: 1;
  text-decoration: none;
  cursor: pointer;
  transition:
    background-color 150ms ease-out,
    border-color 150ms ease-out;
}

.return-home-button:hover {
  border-color: var(--color-accent-hover);
  background: var(--color-accent-hover);
  color: var(--color-on-accent);
}
</style>
