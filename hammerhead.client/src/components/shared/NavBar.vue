<template>
  <nav>
    <div class="ml-auto">
      <div class="flex justify-center items-center gap-2">
        <label for="switch">User</label>
        <ToggleSwitch v-model="isAdmin" inputId="switch" />
        <label for="switch">Admin</label>
      </div>
    </div>
  </nav>
</template>

<script setup>
import ToggleSwitch from "primevue/toggleswitch";
import { computed } from "vue";
import { useDemoRoleStore } from "@/stores/demoRole";
const roleStore = useDemoRoleStore();

const isAdmin = computed({
  get: () => roleStore.role === "Admin",
  set: () => roleStore.toggleRole(),
});
</script>

<style scoped></style>
