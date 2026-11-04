<template>
  <NavBar />

  <main class="pageContent">
    <slot />
  </main>

  <Footer />
</template>

<script setup>
import Footer from "./Footer.vue";
import NavBar from "./NavBar.vue";
</script>

<style scoped>
.pageContent {
  flex: 1;
}
</style>
