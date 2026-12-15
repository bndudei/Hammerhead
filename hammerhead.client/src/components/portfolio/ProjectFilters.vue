<template>
  <section
    class="rounded-md border border-line bg-panel p-3 shadow-card"
    aria-label="Portfolio filters"
  >
    <div class="flex flex-wrap items-center gap-2 xl:flex-nowrap">
      <div class="w-full sm:w-56 sm:shrink-0 xl:flex-1">
        <label for="portfolio-search" class="sr-only">
          Search projects
        </label>
        <InputText
          id="portfolio-search"
          v-model="searchText"
          type="search"
          placeholder="Search name or description"
          class="w-full"
        />
      </div>

      <div class="w-full sm:w-44 sm:shrink-0">
        <Select
          input-id="portfolio-status"
          v-model="filters.statusId"
          :options="statusOptions"
          option-label="label"
          option-value="value"
          placeholder="All statuses"
          aria-label="Status"
          show-clear
          class="w-full"
        />
      </div>

      <div class="w-full sm:w-56 sm:shrink-0 xl:flex-1">
        <label for="portfolio-tags" class="sr-only">Tags</label>
        <MultiSelect
          input-id="portfolio-tags"
          v-model="filters.tagIds"
          :options="tagOptions"
          option-label="label"
          option-value="value"
          placeholder="All tags"
          display="chip"
          show-clear
          filter
          overlay-class="portfolio-tag-overlay"
          class="w-full"
          fluid
        />
      </div>

      <div class="w-full sm:w-44 sm:shrink-0">
        <Select
          input-id="portfolio-sort"
          v-model="filters.sort"
          :options="sortOptions"
          option-label="label"
          option-value="value"
          aria-label="Sort"
          class="w-full"
        />
      </div>

      <div class="flex w-full items-center justify-end gap-1 sm:w-auto sm:flex-1 xl:flex-none">
        <p
          class="shrink-0 text-xs font-semibold text-muted"
          aria-live="polite"
          aria-atomic="true"
        >
          {{ resultSummary }}
        </p>

        <span
          v-tooltip.top="'Clear filters'"
          title="Clear filters"
          class="inline-flex shrink-0"
        >
          <Button
            icon="pi pi-filter-slash"
            text
            size="small"
            rounded
            :disabled="!hasActiveFilters"
            aria-label="Clear filters"
            @click="$emit('clear')"
          />
        </span>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, ref, watch } from "vue";
import Button from "primevue/button";
import InputText from "primevue/inputtext";
import MultiSelect from "primevue/multiselect";
import Select from "primevue/select";
import type {
  PortfolioFilters,
  PortfolioStatus,
  PortfolioTag,
} from "@/pages/portfolio/PortfolioHelper";

defineOptions({ name: "ProjectFilters" });

const props = defineProps<{
  tags: PortfolioTag[];
  statuses: PortfolioStatus[];
  tagCounts: Map<number, number>;
  resultSummary: string;
}>();

const filters = defineModel<PortfolioFilters>("filters", { required: true });
defineEmits<{ clear: [] }>();

const searchText = ref(filters.value.q);
let searchTimer: ReturnType<typeof setTimeout> | undefined;

const statusOptions = computed(() =>
  props.statuses.map((status) => ({ label: status.name, value: status.id })),
);
const tagOptions = computed(() =>
  props.tags.map((tag) => ({
    label: `${tag.name} (${props.tagCounts.get(tag.id) ?? 0})`,
    value: tag.id,
  })),
);
const sortOptions = [
  { label: "Default order", value: "default" },
  { label: "Name A–Z", value: "name-asc" },
  { label: "Name Z–A", value: "name-desc" },
];
const hasActiveFilters = computed(() =>
  filters.value.tagIds.length > 0
  || filters.value.statusId !== undefined
  || filters.value.q.trim().length > 0,
);

watch(searchText, (value) => {
  if (searchTimer) clearTimeout(searchTimer);
  searchTimer = setTimeout(() => {
    filters.value = { ...filters.value, q: value.trim() };
  }, 200);
});

watch(
  () => filters.value.q,
  (value) => {
    if (value !== searchText.value) searchText.value = value;
  },
);

onBeforeUnmount(() => {
  if (searchTimer) clearTimeout(searchTimer);
});
</script>

<style scoped>
:global(.portfolio-tag-overlay.p-multiselect-overlay) {
  background: var(--color-panel);
  border: 1px solid var(--color-line);
  border-radius: var(--radius-md);
  color: var(--color-ink);
  box-shadow: var(--shadow-card);
}

:global(.portfolio-tag-overlay .p-multiselect-option) {
  color: var(--color-ink);
}
</style>
