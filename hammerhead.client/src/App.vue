<script setup lang="ts">
import Toast from "primevue/toast";
import ConfirmDialog from "primevue/confirmdialog";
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
  <Toast position="bottom-right" />
  <ConfirmDialog />
</template>

<style scoped></style>
