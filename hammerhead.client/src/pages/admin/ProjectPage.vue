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
      page-title="Projects"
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
  { field: "previewUrl", header: "Preview", type: "image", altField: "name", readonly: true, sortable: false },
  { field: "name", header: "Name", type: "text", sortable: true },
  { field: "description", header: "Description", type: "text", sortable: true },
  { field: "statusName", header: "Status", type: "status", readonly: true },
  { field: "tagIds", header: "Tags", type: "text", readonly: true },

  // Form fields
  {
    field: "statusId",
    header: "Status",
    type: "select",
    formOnly: true,
    options: statusOptions.value,
  },
  {
    field: "tagIds",
    header: "Tags",
    type: "multiselect",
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
  await Promise.all(projectItems.map(async (item) => {
    if (item.id === undefined) return;
    try {
      const images = await client.getListImagesByProjectId(item.id);
      const primary = (images ?? []).find((image) => image.isPrimary) ?? images?.[0];
      if (primary?.imageId != null) {
        item.previewUrl = `/api/projects/${item.id}/images/${primary.imageId}/content`;
      }
    } catch {
      item.previewUrl = "";
    }
  }));
}

const getErrorMessage = (error: unknown) =>
  error instanceof Error ? error.message : "Request failure, please retry.";

async function loadProjects() {
  isLoading.value = true;
  errorMessage.value = "";
  try {
    const projects = await client.getListProjects();
    items.value = (projects ?? []).map(toProjectItem);
    await loadProjectPreviews(items.value);
  } catch (error) {
    errorMessage.value = getErrorMessage(error);
  } finally {
    isLoading.value = false;
  }
}

async function loadInitialData() {
  isLoading.value = true;
  errorMessage.value = "";

  try {
    const [projectsResult, statusesResult, tagsResult] = await Promise.all([
      client.getListProjects(),
      client.getListStatuses(),
      client.getListTags(),
    ]);

    statuses.value = statusesResult ?? [];
    tags.value = tagsResult ?? [];
    items.value = (projectsResult ?? []).map(toProjectItem);
    await loadProjectPreviews(items.value);
  } catch (error) {
    errorMessage.value = getErrorMessage(error);
  } finally {
    isLoading.value = false;
  }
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
    toast.add({ severity: "success", summary: "Success", detail: "Project saved successfully." });
    await loadProjects();
  } catch (error) {
    console.error("Error saving project:", error);
    toast.add({ severity: "error", summary: "Error", detail: "Failed to save project." });
  } finally {
    isLoading.value = false;
  }
}

async function onDelete(item: ProjectItem) {
  if (item.id === undefined) return;
  isLoading.value = true;
  try {
    await client.deleteProject(item.id);
    toast.add({ severity: "success", summary: "Success", detail: "Project deleted successfully." });
    await loadProjects();
  } catch (error) {
    console.error("Error deleting project:", error);
    toast.add({ severity: "error", summary: "Error", detail: "Failed to delete project." });
  } finally {
    isLoading.value = false;
  }
}

onMounted(() => {
  loadInitialData();
});
</script>

<style scoped></style>
