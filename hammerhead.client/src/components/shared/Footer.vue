<template>
  <div class="flex flex-wrap mt-2">
    <div class="flex-1" />
    <div
      class="flex flex-col items-center justify-center gap-4 border-t border-line bg-bg py-4 text-center text-sm text-ink w-4/5"
    >
      <h3 class="text-sm">Custom Woodworking, Central Wisconsin</h3>
      <nav class="flex flex-wrap items-center justify-center gap-4">
        <RouterLink to="/" class="site-button footer-nav-button hidden sm:inline-flex">
          Home
        </RouterLink>
        <RouterLink
          to="/portfolio"
          class="site-button footer-nav-button hidden sm:inline-flex"
        >
          Portfolio
        </RouterLink>
        <RouterLink
          to="/contact"
          class="site-button footer-nav-button hidden sm:inline-flex"
        >
          Contact
        </RouterLink>
      </nav>
      <div class="flex flex-wrap items-center justify-center gap-4">
        <!-- <a href="https://x.com/hammerhead63869?s=21" class="pi pi-twitter"></a>  -->
        <a
          :href="INSTAGRAM_URL"
          class="pi pi-instagram footer-social-icon"
          target="_blank"
          rel="noopener noreferrer"
          aria-label="Hammerhead on Instagram"
        ></a>
        <a
          :href="`mailto:${CONTACT_EMAIL}`"
          class="pi pi-envelope footer-social-icon"
          aria-label="Email Hammerhead"
        ></a>
      </div>
    </div>
    <div class="flex-1" />
  </div>
</template>

<script setup lang="ts">
import { CONTACT_EMAIL, INSTAGRAM_URL } from "@/config/site";

defineOptions({ name: "SiteFooter" });
</script>

<style scoped>
.footer-nav-button {
  min-height: 36px;
  padding: 0 12px;
  font-size: 13px;
}

.footer-social-icon {
  font-size: 1.5rem;
}
</style>
