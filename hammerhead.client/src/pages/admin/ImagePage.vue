<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-10 md:px-10">
    <div class="mb-4">
      <label for="project" class="mr-3 text-[15px] font-semibold">Project</label>
      <select
        id="project"
        v-model.number="selectedProjectId"
        class="min-h-11 rounded-sm border border-line bg-bg px-3 py-2 text-ink"
        :disabled="isLoading || projects.length === 0"
        @change="loadImages"
      >
        <option :value="null" disabled>Select a project</option>
        <option v-for="project in projects" :key="project.id" :value="project.id">
          {{ project.name }}
        </option>
      </select>
    </div>

    <p v-if="isLoading">Loading...</p>
    <p v-else-if="errorMessage">{{ errorMessage }}</p>
    <p v-else-if="projects.length === 0">Create a project before adding images.</p>
    <CrudPage
      v-else
      page-title="Project Images"
      :items="items"
      :config="columns"
      :read-only="!isAdmin"
      @save="onSave"
      @delete="onDelete"
    />
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
import CrudPage from "@/components/shared/CrudPage.vue";
import { type ImageResponseDto, type ProjectResponseDto } from "@/api/client";
import { useToast } from "primevue/usetoast";
import { createProjectClient } from "@/api/projectClient";
import { useDemoRoleStore } from "@/stores/demoRole";

const toast = useToast();
const client = createProjectClient();
const roleStore = useDemoRoleStore();

interface ProjectOption {
  id: number;
  name: string;
}

interface ImageItem {
  id?: number;
  fileName: string;
  contentType: string;
  byteLength: number;
  isPrimary: boolean;
  previewUrl: string;
  file: File | null;
}

const columns = [
  {
    field: "previewUrl",
    header: "Preview",
    type: "image",
    altField: "fileName",
    readonly: true,
    sortable: false,
  },
  { field: "fileName", header: "File name", type: "text", readonly: true, sortable: true },
  { field: "contentType", header: "Content type", type: "text", readonly: true, sortable: true },
  { field: "byteLength", header: "Size (bytes)", type: "number", readonly: true, sortable: true },
  { field: "isPrimary", header: "Primary", type: "boolean", sortable: true },
  {
    field: "file",
    header: "Image file (PNG or JPEG, max 5 MiB)",
    type: "file",
    accept: "image/png,image/jpeg,.png,.jpg,.jpeg",
    formOnly: true,
    createOnly: true,
    requiredOnCreate: true,
  },
];

const projects = ref<ProjectOption[]>([]);
const selectedProjectId = ref<number | null>(null);
const items = ref<ImageItem[]>([]);
const isLoading = ref(false);
const errorMessage = ref("");
const isAdmin = computed(() => roleStore.role === "Admin");

const getErrorMessage = (error: unknown) =>
  error instanceof Error ? error.message : "Request failure, please retry.";

const toProjectOption = (project: ProjectResponseDto): ProjectOption => ({
  id: project.projectId ?? 0,
  name: project.name ?? `Project ${project.projectId ?? ""}`,
});

const toImageItem = (image: ImageResponseDto): ImageItem => ({
  id: image.imageId,
  fileName: image.originalFileName ?? "",
  contentType: image.contentType ?? "",
  byteLength: image.byteLength ?? 0,
  isPrimary: image.isPrimary ?? false,
  previewUrl: `/api/projects/${image.projectId ?? selectedProjectId.value}/images/${image.imageId}/content`,
  file: null,
});

async function loadProjects() {
  isLoading.value = true;
  errorMessage.value = "";
  try {
    const projectList = await client.getListProjects();
    projects.value = (projectList ?? [])
      .filter((project) => project.projectId !== undefined)
      .map(toProjectOption);

    const firstProject = projects.value[0];
    if (firstProject) {
      selectedProjectId.value = firstProject.id;
      await loadImages();
    }
  } catch (error) {
    errorMessage.value = getErrorMessage(error);
  } finally {
    isLoading.value = false;
  }
}

async function loadImages() {
  const projectId = selectedProjectId.value;
  if (projectId === null) {
    items.value = [];
    return;
  }

  isLoading.value = true;
  errorMessage.value = "";
  try {
    const images = await client.getListImagesByProjectId(projectId);
    if (selectedProjectId.value === projectId) {
      items.value = (images ?? []).map(toImageItem);
    }
  } catch (error) {
    if (selectedProjectId.value === projectId) {
      errorMessage.value = getErrorMessage(error);
    }
  } finally {
    isLoading.value = false;
  }
}

async function onSave(item: ImageItem) {
  const projectId = selectedProjectId.value;
  if (projectId === null) {
    toast.add({ severity: "error", summary: "Error", detail: "Select a project first." });
    return;
  }

  isLoading.value = true;
  try {
    if (item.id) {
      await client.updateImage(projectId, item.id, { isPrimary: item.isPrimary });
      toast.add({ severity: "success", summary: "Success", detail: "Image saved successfully." });
    } else {
      if (!item.file) {
        throw new Error("Choose a PNG or JPEG image to upload.");
      }
      await client.createImage(
        projectId,
        { data: item.file, fileName: item.file.name },
        item.isPrimary,
      );
      toast.add({
        severity: "success",
        summary: "Success",
        detail: "Image uploaded successfully.",
      });
    }
    await loadImages();
  } catch (error) {
    console.error("Error saving image:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error) });
  } finally {
    isLoading.value = false;
  }
}

async function onDelete(item: ImageItem) {
  const projectId = selectedProjectId.value;
  if (projectId === null) {
    toast.add({ severity: "error", summary: "Error", detail: "Select a project first." });
    return;
  }

  if (item.id === undefined) return;
  isLoading.value = true;
  try {
    await client.deleteImage(projectId, item.id);
    toast.add({ severity: "success", summary: "Success", detail: "Image deleted successfully." });
    await loadImages();
  } catch (error) {
    console.error("Error deleting image:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error) });
  } finally {
    isLoading.value = false;
  }
}

onMounted(loadProjects);
</script>
