<template>
  <article class="project-card h-full">
    <button
      type="button"
      class="project-card-link flex h-full w-full flex-col overflow-hidden rounded-md border border-line bg-panel text-left text-ink shadow-card"
      :aria-label="`View ${project.name}`"
      @click="emit('open', project)"
    >
      <div class="aspect-[4/3] overflow-hidden bg-surface-100">
        <img
          v-if="project.coverImageId !== undefined"
          :src="buildImageUrl(project.id, project.coverImageId)"
          :alt="`${project.name} – cover image`"
          width="800"
          height="600"
          :loading="eager ? 'eager' : 'lazy'"
          decoding="async"
          class="project-card-image h-full w-full object-cover"
        />
        <div
          v-else
          role="img"
          :aria-label="`${project.name} – no project image available`"
          class="flex h-full w-full items-center justify-center"
        >
          <LogoMark />
        </div>
      </div>

      <div class="flex flex-1 flex-col gap-4 p-5">
        <div class="flex items-start justify-between gap-3">
          <h2 class="text-xl font-semibold">{{ project.name }}</h2>
          <span
            class="shrink-0 rounded-sm px-2 py-1 text-xs font-semibold"
            :class="getStatusToneClasses(project.statusName)"
          >
            {{ project.statusName || "Unknown" }}
          </span>
        </div>

        <p class="line-clamp-3 text-sm leading-6 text-muted">
          {{ project.description }}
        </p>

        <div class="mt-auto flex flex-wrap gap-2">
          <span
            v-for="tag in visibleTags"
            :key="tag.id"
            class="rounded-sm border border-line bg-surface px-2 py-1 text-xs text-ink"
          >
            {{ tag.name }}
          </span>
          <span
            v-if="remainingTagCount > 0"
            class="rounded-sm border border-line bg-surface px-2 py-1 text-xs text-muted"
          >
            +{{ remainingTagCount }}
          </span>
        </div>
      </div>
    </button>
  </article>
</template>

<script setup lang="ts">
import { computed } from "vue";
import LogoMark from "@/components/shared/LogoMark.vue";
import {
  buildImageUrl,
  getStatusToneClasses,
  type PortfolioProject,
  type PortfolioTag,
} from "@/pages/portfolio/PortfolioHelper";

defineOptions({ name: "ProjectCard" });

const props = withDefaults(
  defineProps<{
    project: PortfolioProject;
    tags: PortfolioTag[];
    eager?: boolean;
  }>(),
  {
    eager: false,
  },
);

const emit = defineEmits<{
  open: [project: PortfolioProject];
}>();

const visibleTags = computed(() =>
  props.tags.filter((tag) => props.project.tagIds.includes(tag.id)).slice(0, 4),
);
const remainingTagCount = computed(() =>
  Math.max(0, props.project.tagIds.length - visibleTags.value.length),
);
</script>

<style scoped>
.project-card-link {
  transition:
    transform 160ms ease,
    box-shadow 160ms ease;
}

.project-card-link:hover {
  transform: translateY(-2px);
  box-shadow: 0 14px 34px rgba(42, 33, 27, 0.12);
}

.project-card-image {
  transition: transform 160ms ease;
}

.project-card-link:hover .project-card-image {
  transform: scale(1.03);
}

.line-clamp-3 {
  display: -webkit-box;
  overflow: hidden;
  -webkit-box-orient: vertical;
  -webkit-line-clamp: 3;
}

@media (prefers-reduced-motion: reduce) {
  .project-card-link,
  .project-card-image {
    transition: none;
  }

  .project-card-link:hover,
  .project-card-link:hover .project-card-image {
    transform: none;
  }
}
</style>
