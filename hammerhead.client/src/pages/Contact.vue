<template>
  <div class="mx-auto w-full max-w-4xl px-6 py-10 md:px-10">
    <header>
      <p class="max-w-3xl text-xl leading-9 text-ink md:text-2xl md:leading-10">
        <strong>Questions about a project, a commission, a collaboration or sponsorship?</strong>
        Reach out by email or on Instagram.
      </p>
    </header>

    <section aria-label="Contact methods" class="mt-10 space-y-5">
      <article
        class="grid min-h-36 content-center items-center gap-5 rounded-md border border-line bg-panel p-5 shadow-card md:grid-cols-[12rem_1fr] md:p-6"
      >
        <div class="flex items-center gap-3">
          <i class="pi pi-envelope text-xl text-accent" aria-hidden="true"></i>
          <h2 class="text-xl">Email</h2>
        </div>
        <div class="flex flex-nowrap items-center justify-center gap-1">
          <a
            :href="`mailto:${CONTACT_EMAIL}`"
            class="flex min-w-0 items-center gap-1 text-sm font-semibold sm:text-lg"
          >
            <span class="break-all">{{ CONTACT_EMAIL }}</span>
            <i class="pi pi-external-link shrink-0 text-sm" aria-hidden="true"></i>
          </a>
          <button
            type="button"
            class="flex h-11 w-11 shrink-0 items-center justify-center bg-transparent text-accent transition-colors hover:text-accent-hover disabled:cursor-not-allowed disabled:opacity-50"
            :disabled="!canCopy"
            aria-label="Copy email address to clipboard"
            @click="copyAddress"
          >
            <i class="pi pi-copy" aria-hidden="true"></i>
          </button>
        </div>
      </article>

      <article
        class="grid min-h-36 content-center items-center gap-5 rounded-md border border-line bg-panel p-5 shadow-card md:grid-cols-[12rem_1fr] md:p-6"
      >
        <div class="flex items-center gap-3">
          <i class="pi pi-instagram text-xl text-accent" aria-hidden="true"></i>
          <h2 class="text-xl">Instagram</h2>
        </div>
        <div class="flex justify-center">
          <a
            :href="INSTAGRAM_URL"
            target="_blank"
            rel="noopener noreferrer"
            class="inline-flex items-center gap-1 text-lg font-semibold"
          >
            {{ INSTAGRAM_HANDLE }}
            <i class="pi pi-external-link text-sm" aria-hidden="true"></i>
            <span class="sr-only">(opens in a new tab)</span>
          </a>
        </div>
      </article>
    </section>
  </div>
</template>

<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref } from "vue";
import { useToast } from "primevue/usetoast";
import { CONTACT_EMAIL, INSTAGRAM_HANDLE, INSTAGRAM_URL } from "@/config/site";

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
