<template>
  <Dialog
    v-model:visible="visible"
    :style="{ width: 'min(64rem, 95vw)', maxHeight: '90vh' }"
    :breakpoints="{ '640px': '95vw' }"
    :modal="true"
    :draggable="false"
    :dismissable-mask="false"
    :close-on-escape="true"
    position="center"
    class="project-dialog"
    aria-labelledby="project-dialog-title"
  >
    <template #header>
      <div class="project-dialog-header">
        <span id="project-dialog-title" class="project-dialog-title">
          {{ project?.name ?? "Project" }}
        </span>
        <div v-if="project" class="project-dialog-meta">
          <span
            class="rounded-sm px-3 py-1 text-sm font-semibold"
            :class="getStatusToneClasses(project.statusName)"
          >
            {{ project.statusName || "Unknown" }}
          </span>
          <span
            v-for="tag in projectTags"
            :key="tag.id"
            class="rounded-sm border border-line bg-panel px-3 py-2 text-sm"
          >
            {{ tag.name }}
          </span>
        </div>
      </div>
    </template>

    <div v-if="isLoading" class="space-y-6" aria-busy="true" aria-label="Loading project">
      <Skeleton height="24rem" />
      <Skeleton height="8rem" />
    </div>

    <div
      v-else-if="errorMessage"
      class="rounded-md border border-line bg-panel p-8 text-center"
      role="alert"
    >
      <h2>Could not load this project</h2>
      <p class="mt-3 text-muted">{{ errorMessage }}</p>
      <Button
        label="Retry"
        icon="pi pi-refresh"
        outlined
        class="mt-5"
        @click="$emit('retry')"
      />
    </div>

    <article v-else-if="project" class="space-y-8">
      <div
        v-if="heroImage"
        role="region"
        aria-label="Scrollable project image"
        tabindex="0"
        class="mx-auto w-full overflow-x-auto overflow-y-hidden overscroll-x-contain rounded-md border border-line bg-surface-100 sm:w-[90%] md:w-[80%]"
      >
        <img
          :src="buildImageUrl(project.id, heroImage.id)"
          :alt="`${project.name} – primary image`"
          width="1600"
          height="900"
          decoding="async"
          class="block h-auto w-[120%] max-w-none object-contain"
        />
      </div>
      <div
        v-else
        role="img"
        :aria-label="`${project.name} – no project image available`"
        class="flex aspect-[16/9] items-center justify-center rounded-md border border-line bg-surface-100"
      >
        <LogoMark />
      </div>

      <section class="w-full">
        <h2 class="text-2xl">About this project</h2>
        <p class="mt-4 whitespace-pre-line text-lg leading-8 text-muted">
          {{ project.description }}
        </p>
      </section>

      <section v-if="images.length > 0">
        <h2 class="text-2xl">Project gallery</h2>
        <div class="mt-5">
          <ProjectGallery
            :project-id="project.id"
            :project-name="project.name"
            :images="images"
          />
        </div>
      </section>
    </article>
  </Dialog>
</template>

<script setup lang="ts">
import { computed } from "vue";
import Button from "primevue/button";
import Dialog from "primevue/dialog";
import Skeleton from "primevue/skeleton";
import LogoMark from "@/components/shared/LogoMark.vue";
import ProjectGallery from "@/components/portfolio/ProjectGallery.vue";
import {
  buildImageUrl,
  getCoverImage,
  getStatusToneClasses,
  type PortfolioImage,
  type PortfolioProject,
  type PortfolioTag,
} from "@/pages/portfolio/PortfolioHelper";

defineOptions({ name: "ProjectDialog" });

const props = defineProps<{
  project: PortfolioProject | null;
  tags: PortfolioTag[];
  images: PortfolioImage[];
  isLoading: boolean;
  errorMessage: string;
}>();

defineEmits<{
  retry: [];
}>();

const visible = defineModel<boolean>("visible", { required: true });

const heroImage = computed(() => getCoverImage(props.images));
const projectTags = computed(() =>
  props.tags.filter((tag) => props.project?.tagIds.includes(tag.id)),
);
</script>

<style scoped>
.project-dialog-header {
  display: flex;
  min-width: 0;
  flex: 1;
  flex-direction: column;
  gap: 0.75rem;
}

.project-dialog-title {
  font-size: 1.25rem;
  font-weight: 600;
}

.project-dialog-meta {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.75rem;
}

@media (min-width: 640px) {
  .project-dialog-header {
    flex-direction: row;
    align-items: center;
    gap: 1.25rem;
  }
}
</style>
