<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-10 md:px-10">
    <!-- Loading state -->
    <div v-if="isLoading">
      <p>Loading...</p>
    </div>

    <!-- Error state -->
    <div v-else-if="errorMessage">
      <p>{{ errorMessage }}</p>
    </div>

    <!-- Success state -->
    <CrudPage
      v-else
      page-title="Project Statuses"
      :items="items"
      :config="columns"
      :readOnly="!isAdmin"
      @save="onSave"
      @delete="onDelete"
    />
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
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

const columns = [{ field: "name", header: "Name", type: "text", sortable: true }];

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
    toast.add({ severity: "success", summary: "Success", detail: "Status saved successfully." });
    await loadStatuses();
  } catch (error) {
    console.error("Error saving status:", error);
    toast.add({ severity: "error", summary: "Error", detail: "Failed to save status." });
  } finally {
    isLoading.value = false;
  }
}

async function onDelete(item: StatusItem) {
  if (item.id === undefined) return;
  isLoading.value = true;
  try {
    await client.deleteStatus(item.id);
    toast.add({ severity: "success", summary: "Success", detail: "Status deleted successfully." });
    await loadStatuses();
  } catch (error) {
    console.error("Error deleting status:", error);
    toast.add({ severity: "error", summary: "Error", detail: "Failed to delete status." });
  } finally {
    isLoading.value = false;
  }
}

onMounted(() => {
  loadStatuses();
});
</script>

<style scoped></style>
