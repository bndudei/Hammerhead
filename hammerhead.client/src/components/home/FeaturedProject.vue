<template>
  <article
    class="overflow-hidden rounded-md border border-line bg-panel shadow-card md:grid md:grid-cols-2"
  >
    <div class="aspect-[4/3] overflow-hidden bg-surface-100">
      <img
        :src="buildImageUrl(project.id, project.coverImageId!)"
        :alt="`${project.name} – cover image`"
        width="800"
        height="600"
        loading="eager"
        decoding="async"
        class="h-full w-full object-cover"
      />
    </div>

    <div class="flex flex-col gap-4 p-6 md:p-8">
      <span
        class="w-fit rounded-sm px-2 py-1 text-xs font-semibold"
        :class="getStatusToneClasses(project.statusName)"
      >
        {{ project.statusName || "Unknown" }}
      </span>

      <h3 class="text-2xl">{{ project.name }}</h3>
      <p class="line-clamp-5 text-sm leading-6 text-muted">
        {{ project.description }}
      </p>

      <div class="flex flex-wrap gap-2">
        <span
          v-for="tag in visibleTags"
          :key="tag.id"
          class="rounded-sm border border-line bg-surface px-2 py-1 text-xs text-ink"
        >
          {{ tag.name }}
        </span>
      </div>

      <RouterLink
        :to="{ name: 'portfolio', query: { project: project.id } }"
        class="site-button mt-auto w-fit"
      >
        See it in the portfolio
      </RouterLink>
    </div>
  </article>
</template>

<script setup lang="ts">
import { computed } from "vue";
import { RouterLink } from "vue-router";
import {
  buildImageUrl,
  getStatusToneClasses,
  type PortfolioProject,
  type PortfolioTag,
} from "@/pages/portfolio/PortfolioHelper";

defineOptions({ name: "FeaturedProject" });

const props = defineProps<{
  project: PortfolioProject;
  tags: PortfolioTag[];
}>();

const visibleTags = computed(() =>
  props.tags.filter((tag) => props.project.tagIds.includes(tag.id)).slice(0, 4),
);
</script>

<style scoped>
.line-clamp-5 {
  display: -webkit-box;
  overflow: hidden;
  -webkit-box-orient: vertical;
  -webkit-line-clamp: 5;
}
</style>
