<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-10 md:px-10">
    <div v-if="errorMessage" class="error-card" role="alert">
      <i class="pi pi-exclamation-circle" aria-hidden="true"></i>
      <p>{{ errorMessage }}</p>
      <Button label="Retry" icon="pi pi-refresh" outlined @click="loadInitialData" />
    </div>

    <CrudPage
      page-title="Projects"
      item-label="project"
      item-label-plural="projects"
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
import {
  type ProjectRequestDto,
  type ProjectResponseDto,
  type StatusResponseDto,
  type TagResponseDto,
} from "@/api/client";
import { useToast } from "primevue/usetoast";
import { createProjectClient } from "@/api/projectClient";
import { useDemoRoleStore } from "@/stores/demoRole";

const toast = useToast();
const client = createProjectClient();
const roleStore = useDemoRoleStore();

interface ProjectItem {
  id?: number;
  name: string;
  description: string;
  statusId: number;
  statusName: string;
  tagIds: number[];
  previewUrl: string;
}

const items = ref<ProjectItem[]>([]);
const isLoading = ref(false);
const errorMessage = ref("");
const isAdmin = computed(() => roleStore.role === "Admin");
const statuses = ref<StatusResponseDto[]>([]);
const tags = ref<TagResponseDto[]>([]);
const previewCache = new Map<number, string>();

const statusOptions = computed(() =>
  statuses.value.flatMap((status) =>
    status.statusId == null ? [] : [{ label: status.name ?? "", value: status.statusId }],
  ),
);

const tagOptions = computed(() =>
  tags.value.flatMap((tag) =>
    tag.tagId == null ? [] : [{ label: tag.name ?? "", value: tag.tagId }],
  ),
);

const columns = computed(() => [
  {
    key: "project-preview",
    field: "previewUrl",
    header: "Preview",
    type: "image" as const,
    altField: "name",
    readonly: true,
    sortable: false,
  },
  {
    key: "project-name",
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
  {
    field: "statusName",
    header: "Status",
    type: "status" as const,
    readonly: true,
  },
  {
    key: "project-tags-table",
    field: "tagIds",
    header: "Tags",
    type: "tags" as const,
    readonly: true,
    options: tagOptions.value,
  },

  // Form fields
  {
    key: "project-status-form",
    field: "statusId",
    header: "Status",
    type: "select" as const,
    formOnly: true,
    required: true,
    options: statusOptions.value,
  },
  {
    key: "project-tags-form",
    field: "tagIds",
    header: "Tags",
    type: "multiselect" as const,
    formOnly: true,
    options: tagOptions.value,
  },
]);

const toProjectItem = (project: ProjectResponseDto): ProjectItem => ({
  id: project.projectId,
  name: project.name ?? "",
  description: project.description ?? "",
  statusId: project.statusId ?? 0,
  statusName: project.statusName ?? "",
  tagIds: project.tagIds ?? [],
  previewUrl: "",
});

async function loadProjectPreviews(projectItems: ProjectItem[]) {
  const pending = projectItems.filter((item) => item.id !== undefined);
  let nextIndex = 0;

  const worker = async () => {
    while (nextIndex < pending.length) {
      const item = pending[nextIndex++];
      if (!item || item.id === undefined) continue;

      if (previewCache.has(item.id)) {
        item.previewUrl = previewCache.get(item.id) ?? "";
        continue;
      }

      try {
        const images = await client.getListImagesByProjectId(item.id);
        const primary = (images ?? []).find((image) => image.isPrimary) ?? images?.[0];
        const previewUrl =
          primary?.imageId == null
            ? ""
            : `/api/projects/${item.id}/images/${primary.imageId}/content`;
        previewCache.set(item.id, previewUrl);
        item.previewUrl = previewUrl;
      } catch {
        previewCache.set(item.id, "");
        item.previewUrl = "";
      }
    }
  };

  await Promise.all(
    Array.from({ length: Math.min(4, pending.length) }, () => worker()),
  );
}

const getErrorMessage = (error: unknown) =>
  error instanceof Error ? error.message : "Request failure, please retry.";

async function loadProjectData(includeOptions: boolean) {
  isLoading.value = true;
  errorMessage.value = "";
  try {
    const [projectsResult, statusesResult, tagsResult] = await Promise.all([
      client.getListProjects(),
      includeOptions ? client.getListStatuses() : Promise.resolve(null),
      includeOptions ? client.getListTags() : Promise.resolve(null),
    ]);

    if (includeOptions) {
      statuses.value = statusesResult ?? [];
      tags.value = tagsResult ?? [];
    }
    items.value = (projectsResult ?? []).map(toProjectItem);
    await loadProjectPreviews(items.value);
  } catch (error) {
    errorMessage.value = getErrorMessage(error);
  } finally {
    isLoading.value = false;
  }
}

async function loadProjects() {
  await loadProjectData(false);
}

async function loadInitialData() {
  await loadProjectData(true);
}

async function onSave(item: ProjectItem) {
  isLoading.value = true;
  try {
    const projectRequest: ProjectRequestDto = {
      name: item.name,
      description: item.description,
      statusId: item.statusId,
      tagIds: item.tagIds,
    };
    if (item.id === undefined) {
      await client.createProject(projectRequest);
    } else {
      await client.updateProject(item.id, projectRequest);
    }
    toast.add({ severity: "success", summary: "Success", detail: "Project saved successfully.", life: 5000 });
    if (item.id !== undefined) {
      previewCache.delete(item.id);
    }
    await loadProjects();
  } catch (error) {
    console.error("Error saving project:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error), life: 5000 });
  } finally {
    isLoading.value = false;
  }
}

async function onDelete(item: ProjectItem) {
  if (item.id === undefined) return;
  isLoading.value = true;
  try {
    await client.deleteProject(item.id);
    toast.add({ severity: "success", summary: "Success", detail: "Project deleted successfully.", life: 5000 });
    previewCache.delete(item.id);
    await loadProjects();
  } catch (error) {
    console.error("Error deleting project:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error), life: 5000 });
  } finally {
    isLoading.value = false;
  }
}

onMounted(() => {
  loadInitialData();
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
