<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-10 md:px-10">
    <div class="project-toolbar">
      <div class="project-selector">
        <label for="project" class="font-semibold">Project</label>
        <Select
          input-id="project"
          v-model="selectedProjectId"
          :options="projects"
          option-label="name"
          option-value="id"
          :filter="projects.length > 8"
          :loading="isLoadingProjects"
          :disabled="isLoadingProjects || projects.length === 0"
          :fluid="false"
          class="project-select"
          placeholder="Select a project"
        />
      </div>

      <Button
        ref="addButtonRef"
        label="Add New"
        icon="pi pi-plus"
        :disabled="selectedProjectId === null || isLoading"
        @click="openAddDialog"
      />
    </div>

    <div
      v-if="projects.length === 0 && !isLoadingProjects && !errorMessage"
      class="state-card"
    >
      <i class="pi pi-images text-[2rem]" aria-hidden="true"></i>
      <p>Create a project before adding images.</p>
      <RouterLink to="/admin/projects">Go to Projects</RouterLink>
    </div>

    <div v-if="errorMessage" class="state-card state-card-error" role="alert">
      <i class="pi pi-exclamation-circle" aria-hidden="true"></i>
      <p>{{ errorMessage }}</p>
      <Button label="Retry" icon="pi pi-refresh" outlined @click="retryLoad" />
    </div>

    <CrudPage
      v-if="projects.length > 0"
      ref="crudPageRef"
      page-title="Project Images"
      item-label="image"
      item-label-plural="images"
      :items="items"
      :config="columns"
      :read-only="!isAdmin"
      :loading="isLoading"
      :show-add-button="false"
      @save="onSave"
      @delete="onDelete"
    />
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref, watch } from "vue";
import { RouterLink } from "vue-router";
import Button from "primevue/button";
import Select from "primevue/select";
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

interface ButtonExposed {
  $el: HTMLElement;
}

interface CrudPageExposed {
  showItemDialog: (item?: ImageItem, trigger?: Event | HTMLElement) => void;
}

const columns = [
  {
    key: "image-preview",
    field: "previewUrl",
    header: "Preview",
    type: "image" as const,
    altField: "fileName",
    readonly: true,
    formVisible: true,
    sortable: false,
  },
  {
    key: "image-file-name",
    field: "fileName",
    header: "File name",
    type: "text" as const,
    readonly: true,
    sortable: true,
  },
  {
    key: "image-content-type",
    field: "contentType",
    header: "Content type",
    type: "text" as const,
    readonly: true,
    sortable: true,
  },
  {
    key: "image-size",
    field: "byteLength",
    header: "Size (bytes)",
    type: "number" as const,
    readonly: true,
    sortable: true,
  },
  {
    key: "image-primary",
    field: "isPrimary",
    header: "Primary",
    type: "boolean" as const,
    sortable: true,
  },
  {
    key: "image-file",
    field: "file",
    header: "Image file",
    type: "file" as const,
    accept: "image/png,image/jpeg,.png,.jpg,.jpeg",
    maxBytes: 5 * 1024 * 1024,
    formOnly: true,
    createOnly: true,
    requiredOnCreate: true,
  },
];

const projects = ref<ProjectOption[]>([]);
const selectedProjectId = ref<number | null>(null);
const items = ref<ImageItem[]>([]);
const isLoadingProjects = ref(false);
const isLoading = ref(false);
const errorMessage = ref("");
const isAdmin = computed(() => roleStore.role === "Admin");
const addButtonRef = ref<ButtonExposed | null>(null);
const crudPageRef = ref<CrudPageExposed | null>(null);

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
  isLoadingProjects.value = true;
  errorMessage.value = "";
  try {
    const projectList = await client.getListProjects();
    projects.value = (projectList ?? [])
      .filter((project) => project.projectId !== undefined)
      .map(toProjectOption);

    const firstProject = projects.value[0];
    selectedProjectId.value = firstProject?.id ?? null;
    if (!firstProject) {
      items.value = [];
    }
  } catch (error) {
    errorMessage.value = getErrorMessage(error);
  } finally {
    isLoadingProjects.value = false;
  }
}

async function loadImages() {
  const projectId = selectedProjectId.value;
  if (projectId === null) {
    items.value = [];
    isLoading.value = false;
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
    if (selectedProjectId.value === projectId) {
      isLoading.value = false;
    }
  }
}

const openAddDialog = () => {
  crudPageRef.value?.showItemDialog(undefined, addButtonRef.value?.$el);
};

const retryLoad = () => {
  if (projects.value.length === 0) {
    loadProjects();
  } else {
    loadImages();
  }
};

async function onSave(item: ImageItem) {
  const projectId = selectedProjectId.value;
  if (projectId === null) {
    toast.add({ severity: "error", summary: "Error", detail: "Select a project first.", life: 5000 });
    return;
  }

  isLoading.value = true;
  try {
    if (item.id) {
      await client.updateImage(projectId, item.id, { isPrimary: item.isPrimary });
      toast.add({ severity: "success", summary: "Success", detail: "Image saved successfully.", life: 5000 });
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
        life: 5000,
      });
    }
    await loadImages();
  } catch (error) {
    console.error("Error saving image:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error), life: 5000 });
  } finally {
    isLoading.value = false;
  }
}

async function onDelete(item: ImageItem) {
  const projectId = selectedProjectId.value;
  if (projectId === null) {
    toast.add({ severity: "error", summary: "Error", detail: "Select a project first.", life: 5000 });
    return;
  }

  if (item.id === undefined) return;
  isLoading.value = true;
  try {
    await client.deleteImage(projectId, item.id);
    toast.add({ severity: "success", summary: "Success", detail: "Image deleted successfully.", life: 5000 });
    await loadImages();
  } catch (error) {
    console.error("Error deleting image:", error);
    toast.add({ severity: "error", summary: "Error", detail: getErrorMessage(error), life: 5000 });
  } finally {
    isLoading.value = false;
  }
}

watch(selectedProjectId, loadImages, { flush: "sync" });
onMounted(loadProjects);
</script>

<style scoped>
.project-toolbar {
  display: flex;
  align-items: end;
  justify-content: space-between;
  gap: 1rem;
  margin-bottom: 1.5rem;
  padding: 1rem 1.25rem;
  border: 1px solid var(--color-line);
  border-radius: var(--radius-md);
  background: var(--color-panel);
  box-shadow: var(--shadow-card);
}

.project-selector {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.project-select {
  min-width: 18rem;
}

.state-card {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1.5rem;
  padding: 2rem;
  border: 1px solid var(--color-line);
  border-radius: var(--radius-md);
  background: var(--color-panel);
  color: var(--color-muted);
  text-align: center;
  box-shadow: var(--shadow-card);
}

.state-card-error {
  border-color: var(--color-bad);
  color: var(--color-bad);
}

@media (max-width: 640px) {
  .project-toolbar,
  .project-selector {
    align-items: stretch;
    flex-direction: column;
  }

  .project-select {
    min-width: 0;
    width: 100%;
  }
}
</style>
