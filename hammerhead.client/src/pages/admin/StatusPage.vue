<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-10 md:px-10">
    <div v-if="errorMessage" class="error-card" role="alert">
      <i class="pi pi-exclamation-circle" aria-hidden="true"></i>
      <p>{{ errorMessage }}</p>
      <Button label="Retry" icon="pi pi-refresh" outlined @click="loadStatuses" />
    </div>

    <CrudPage
      page-title="Project Statuses"
      item-label="status"
      item-label-plural="statuses"
      :items="items"
      :config="columns"
      :read-only="!isAdmin"
      :loading="isLoading"
      @save="onSave"
      @delete="onDelete"
    />
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
import Button from "primevue/button";
import CrudPage from "@/components/shared/CrudPage.vue";
import { type StatusRequestDto, type StatusResponseDto } from "@/api/client";
import { useToast } from "primevue/usetoast";
import { createProjectClient } from "@/api/projectClient";
import { useDemoRoleStore } from "@/stores/demoRole";

const toast = useToast();
const client = createProjectClient();
const roleStore = useDemoRoleStore();

interface StatusItem {
  id?: number;
  name: string;
}

const columns = [
  {
    field: "name",
    header: "Name",
    type: "text" as const,
    required: true,
    sortable: true,
  },
];

const items = ref<StatusItem[]>([]);
const isLoading = ref(false);
const errorMessage = ref("");
const isAdmin = computed(() => roleStore.role === "Admin");

const toStatusItem = (status: StatusResponseDto): StatusItem => ({
  id: status.statusId,
  name: status.name ?? "",
});

const getErrorMessage = (error: unknown) =>
  error instanceof Error ? error.message : "Request failure, please retry.";

async function loadStatuses() {
  isLoading.value = true;
  errorMessage.value = "";
  try {
    const statuses = await client.getListStatuses();
    items.value = (statuses ?? []).map(toStatusItem);
  } catch (error) {
    errorMessage.value = getErrorMessage(error);
  } finally {
    isLoading.value = false;
  }
}

async function onSave(item: StatusItem) {
  isLoading.value = true;
  try {
    const statusRequest: StatusRequestDto = {
      name: item.name,
    };
    if (item.id === undefined) {
      await client.createStatus(statusRequest);
    } else {
      await client.updateStatus(item.id, statusRequest);
    }
    toast.add({ severity: "success", summary: "Success", detail: "Status saved successfully.", life: 5000 });
    await loadStatuses();
  } catch (error) {
    console.error("Error saving status:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error), life: 5000 });
  } finally {
    isLoading.value = false;
  }
}

async function onDelete(item: StatusItem) {
  if (item.id === undefined) return;
  isLoading.value = true;
  try {
    await client.deleteStatus(item.id);
    toast.add({ severity: "success", summary: "Success", detail: "Status deleted successfully.", life: 5000 });
    await loadStatuses();
  } catch (error) {
    console.error("Error deleting status:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error), life: 5000 });
  } finally {
    isLoading.value = false;
  }
}

onMounted(() => {
  loadStatuses();
});
</script>

<style scoped>
.error-card {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1.5rem;
  padding: 1rem 1.25rem;
  border: 1px solid var(--color-bad);
  border-radius: var(--radius-md);
  background: var(--color-bad-bg);
  color: var(--color-bad);
}
</style>
