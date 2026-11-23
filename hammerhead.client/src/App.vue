<script setup lang="ts">
import Button from "primevue/button";
import Toast from "primevue/toast";
import { RouterView } from "vue-router";
import NavBar from "./components/shared/NavBar.vue";
import Footer from "./components/shared/Footer.vue";
</script>

<template>
  <header>
    <NavBar />
  </header>

  <main>
    <RouterView />
  </main>

  <footer>
    <Footer />
  </footer>
  <Toast />
</template>

<style scoped></style>
