<template>
  <div class="grid grid-cols-2 gap-3 sm:grid-cols-3">
    <button
      v-for="(image, index) in images"
      :key="image.id"
      type="button"
      class="aspect-[4/3] overflow-hidden rounded-md border border-line bg-surface-100"
      :aria-label="`Open ${projectName} image ${index + 1} of ${images.length}`"
      @click="open(index, $event)"
    >
      <img
        :src="buildImageUrl(projectId, image.id)"
        :alt="`${projectName} – image ${index + 1} of ${images.length}`"
        width="600"
        height="450"
        loading="lazy"
        decoding="async"
        class="h-full w-full object-cover"
      />
    </button>
  </div>

  <Galleria
    v-model:activeIndex="activeIndex"
    v-model:visible="visible"
    :value="images"
    :circular="true"
    :fullScreen="true"
    :showItemNavigators="true"
    :showThumbnails="false"
    :showIndicators="false"
    @hide="onHide"
  >
    <template #item="{ item }">
      <img
        :src="buildImageUrl(projectId, item.id)"
        :alt="`${projectName} – image ${activeIndex + 1} of ${images.length}`"
        class="max-h-[85vh] max-w-[90vw] object-contain"
      />
    </template>
    <template #footer>
      <div class="p-3 text-center text-sm text-on-accent">
        {{ activeIndex + 1 }} / {{ images.length }}
      </div>
    </template>
  </Galleria>
</template>

<script setup lang="ts">
import { nextTick, ref } from "vue";
import Galleria from "primevue/galleria";
import {
  buildImageUrl,
  type PortfolioImage,
} from "@/pages/portfolio/PortfolioHelper";

defineOptions({ name: "ProjectGallery" });

defineProps<{
  projectId: number;
  projectName: string;
  images: PortfolioImage[];
}>();

const activeIndex = ref(0);
const visible = ref(false);
let triggerElement: HTMLElement | null = null;

function open(index: number, event: MouseEvent) {
  triggerElement = event.currentTarget instanceof HTMLElement
    ? event.currentTarget
    : null;
  activeIndex.value = index;
  visible.value = true;
  nextTick(() => {
    document
      .querySelector<HTMLElement>(".p-galleria-fullscreen .p-galleria-close-button")
      ?.focus();
  });
}

function onHide() {
  visible.value = false;
  nextTick(() => triggerElement?.focus());
}
</script>
