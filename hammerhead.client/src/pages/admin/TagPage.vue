<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-10 md:px-10">
    <div v-if="errorMessage" class="error-card" role="alert">
      <i class="pi pi-exclamation-circle" aria-hidden="true"></i>
      <p>{{ errorMessage }}</p>
      <Button label="Retry" icon="pi pi-refresh" outlined @click="loadTags" />
    </div>

    <CrudPage
      page-title="Project Tags"
      item-label="tag"
      item-label-plural="tags"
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
import { type TagRequestDto, type TagResponseDto } from "@/api/client";
import { useToast } from "primevue/usetoast";
import { createProjectClient } from "@/api/projectClient";
import { useDemoRoleStore } from "@/stores/demoRole";

const toast = useToast();
const client = createProjectClient();
const roleStore = useDemoRoleStore();

interface TagItem {
  id?: number;
  name: string;
  description: string;
}

const columns = [
  {
    field: "name",
    header: "Name",
    type: "text" as const,
    required: true,
    sortable: true,
  },
  {
    field: "description",
    header: "Description",
    type: "text" as const,
    sortable: true,
  },
];

const items = ref<TagItem[]>([]);
const isLoading = ref(false);
const errorMessage = ref("");
const isAdmin = computed(() => roleStore.role === "Admin");

const toTagItem = (tag: TagResponseDto): TagItem => ({
  id: tag.tagId,
  name: tag.name ?? "",
  description: tag.description ?? "",
});

const getErrorMessage = (error: unknown) =>
  error instanceof Error ? error.message : "Request failure, please retry.";

async function loadTags() {
  isLoading.value = true;
  errorMessage.value = "";
  try {
    const tags = await client.getListTags();
    // Map to TagItem to ensure generic CRUD table has an 'id' field and nullable fields have reasonable defaults
    items.value = (tags ?? []).map(toTagItem);
  } catch (error) {
    errorMessage.value = getErrorMessage(error);
  } finally {
    isLoading.value = false;
  }
}

async function onSave(item: TagItem) {
  isLoading.value = true;
  try {
    const tagRequest: TagRequestDto = {
      name: item.name,
      description: item.description,
    };
    if (item.id === undefined) {
      await client.createTag(tagRequest);
    } else {
      await client.updateTag(item.id, tagRequest);
    }
    toast.add({ severity: "success", summary: "Success", detail: "Tag saved successfully.", life: 5000 });
    await loadTags();
  } catch (error) {
    console.error("Error saving tag:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error), life: 5000 });
  } finally {
    isLoading.value = false;
  }
}

async function onDelete(item: TagItem) {
  if (item.id === undefined) return;
  isLoading.value = true;
  try {
    await client.deleteTag(item.id);
    toast.add({ severity: "success", summary: "Success", detail: "Tag deleted successfully.", life: 5000 });
    await loadTags();
  } catch (error) {
    console.error("Error deleting tag:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error), life: 5000 });
  } finally {
    isLoading.value = false;
  }
}

onMounted(() => {
  loadTags();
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
