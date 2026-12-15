<template>
  <div class="flex flex-wrap mt-2">
    <div class="flex-1" />
    <div
      class="flex flex-col items-center justify-center gap-4 border-t border-line bg-bg py-4 text-center text-sm text-ink w-4/5"
    >
      <h3 class="text-sm">Custom Woodworking, Central Wisconsin</h3>
      <nav class="flex flex-wrap items-center justify-center gap-4">
        <RouterLink to="/" class="contact-button hidden sm:inline-flex"> Home </RouterLink>
        <RouterLink to="/portfolio" class="contact-button hidden sm:inline-flex">
          Portfolio
        </RouterLink>
        <RouterLink to="/contact" class="contact-button hidden sm:inline-flex">
          Contact
        </RouterLink>
      </nav>
      <div class="flex flex-wrap items-center justify-center gap-4">
        <!-- <a href="https://x.com/hammerhead63869?s=21" class="pi pi-twitter"></a>  -->
        <a
          href="https://www.instagram.com/hammerhead.woodworking?igsh=ZTAzczd6OHloemZn&utm_source=qr"
          class="pi pi-instagram"
          target="_blank"
          rel="noopener noreferrer"
        ></a>
        <a
          href="mailto:HammerhWoodworking@gmail.com"
          class="pi pi-envelope"
          target="_blank"
          rel="noopener noreferrer"
        ></a>
      </div>
    </div>
    <div class="flex-1" />
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "SiteFooter" });
</script>
