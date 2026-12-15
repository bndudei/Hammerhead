<template>
  <div class="mx-auto w-full max-w-4xl px-6 py-10 md:px-10">
    <header>
      <h1>Contact</h1>
      <p class="mt-5 max-w-2xl text-lg leading-8 text-muted">
        Questions about a project, a commission, a collaboration or sponsorship?
        Reach out by email or on Instagram.
      </p>
    </header>

    <section aria-label="Contact methods" class="mt-10 space-y-5">
      <article
        class="grid gap-5 rounded-md border border-line bg-panel p-6 shadow-card md:grid-cols-[12rem_1fr] md:items-start md:p-8"
      >
        <div class="flex items-center gap-3">
          <i class="pi pi-envelope text-xl text-accent" aria-hidden="true"></i>
          <h2 class="text-xl">Email</h2>
        </div>
        <div>
          <a
            :href="`mailto:${CONTACT_EMAIL}`"
            class="text-lg font-semibold"
          >
            {{ CONTACT_EMAIL }}
          </a>
          <div class="mt-4">
            <button
              type="button"
              class="site-button-outline"
              :disabled="!canCopy"
              aria-label="Copy email address"
              @click="copyAddress"
            >
              Copy address
            </button>
          </div>
        </div>
      </article>

      <article
        class="grid gap-5 rounded-md border border-line bg-panel p-6 shadow-card md:grid-cols-[12rem_1fr] md:items-start md:p-8"
      >
        <div class="flex items-center gap-3">
          <i class="pi pi-instagram text-xl text-accent" aria-hidden="true"></i>
          <h2 class="text-xl">Instagram</h2>
        </div>
        <div>
          <a
            :href="INSTAGRAM_URL"
            target="_blank"
            rel="noopener noreferrer"
            class="text-lg font-semibold"
          >
            {{ INSTAGRAM_HANDLE }}
            <span class="sr-only">(opens in a new tab)</span>
          </a>
        </div>
      </article>
    </section>

    <section
      aria-labelledby="portfolio-next-title"
      class="mt-10 rounded-md border border-line bg-panel p-6 text-center shadow-card md:p-8"
    >
      <h2 id="portfolio-next-title" class="text-xl">Want to see the work first?</h2>
      <RouterLink to="/portfolio" class="site-button-outline mt-4">
        View the portfolio
      </RouterLink>
    </section>
  </div>
</template>

<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref } from "vue";
import { RouterLink } from "vue-router";
import { useToast } from "primevue/usetoast";
import {
  CONTACT_EMAIL,
  INSTAGRAM_HANDLE,
  INSTAGRAM_URL,
} from "@/config/site";

defineOptions({ name: "ContactPage" });

const toast = useToast();
const canCopy = ref(false);

function copyAddress() {
  if (!navigator.clipboard) return;
  void navigator.clipboard.writeText(CONTACT_EMAIL).then(
    () => {
      toast.add({
        severity: "success",
        summary: "Address copied",
        detail: CONTACT_EMAIL,
        life: 3000,
      });
    },
    () => {
      toast.add({
        severity: "error",
        summary: "Could not copy address",
        detail: "Select the email address and copy it manually.",
        life: 5000,
      });
    },
  );
}

onMounted(() => {
  document.title = "Contact · Hammerhead";
  canCopy.value = typeof navigator.clipboard?.writeText === "function";
});

onBeforeUnmount(() => {
  document.title = "Hammerhead";
});
</script>
