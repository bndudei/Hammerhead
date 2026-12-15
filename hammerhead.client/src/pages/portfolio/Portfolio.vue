<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-6 md:px-10">
    <ProjectFilters
      v-model:filters="filters"
      :tags="usedTags"
      :statuses="portfolioStore.statuses"
      :tag-counts="tagCounts"
      :result-summary="resultSummary"
      @clear="clearFilters"
    />

    <div
      v-if="portfolioStore.isLoading"
      class="mt-8 grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3"
      aria-busy="true"
      aria-label="Loading projects"
    >
      <div
        v-for="index in 6"
        :key="index"
        class="overflow-hidden rounded-md border border-line bg-panel shadow-card"
      >
        <Skeleton height="18rem" />
        <div class="space-y-3 p-5">
          <Skeleton height="1.5rem" width="72%" />
          <Skeleton height="1rem" />
          <Skeleton height="1rem" width="84%" />
          <Skeleton height="2rem" width="55%" />
        </div>
      </div>
    </div>

    <section
      v-else-if="portfolioStore.errorMessage"
      class="mt-8 rounded-md border border-line bg-panel p-8 text-center shadow-card"
      role="alert"
    >
      <i class="pi pi-exclamation-circle text-2xl text-bad" aria-hidden="true"></i>
      <h2 class="mt-3 text-xl">Could not load the portfolio</h2>
      <p class="mt-2 text-muted">{{ portfolioStore.errorMessage }}</p>
      <Button
        label="Retry"
        icon="pi pi-refresh"
        outlined
        class="mt-5"
        @click="loadPortfolio(true)"
      />
    </section>

    <section
      v-else-if="portfolioStore.projects.length === 0"
      class="mt-8 rounded-md border border-line bg-panel p-10 text-center shadow-card"
    >
      <h2 class="text-2xl">No projects yet</h2>
      <p class="mt-3 text-muted">The portfolio is being prepared. Please check back soon.</p>
    </section>

    <section v-else-if="filteredProjects.length === 0" class="mt-8 p-10 text-center">
      <h2 class="text-2xl">No matching projects</h2>
    </section>

    <section
      v-else
      class="mt-8 grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3"
      aria-label="Projects"
    >
      <ProjectCard
        v-for="(project, index) in filteredProjects"
        :key="project.id"
        :project="project"
        :tags="portfolioStore.tags"
        :eager="index < 3"
        @open="openProject"
      />
    </section>

    <section
      v-if="!portfolioStore.isLoading && !portfolioStore.errorMessage"
      class="mt-10 rounded-md border border-line bg-panel px-6 py-4 text-center shadow-card"
    >
      <h2 class="text-2xl">Interested in working together?</h2>
      <RouterLink :to="{ name: 'contact' }" class="contact-button mt-2 flex inline-flex">
        Get in touch
      </RouterLink>
    </section>

    <ProjectDialog
      v-model:visible="isDialogVisible"
      :project="selectedProject"
      :tags="portfolioStore.tags"
      :images="selectedImages"
      :is-loading="isDetailLoading"
      :error-message="detailError"
      @update:visible="handleDialogVisibility"
      @retry="retryProjectImages"
    />
  </div>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from "vue";
import { RouterLink, useRoute, useRouter } from "vue-router";
import Button from "primevue/button";
import Skeleton from "primevue/skeleton";
import ProjectCard from "@/components/portfolio/ProjectCard.vue";
import ProjectDialog from "@/components/portfolio/ProjectDialog.vue";
import ProjectFilters from "@/components/portfolio/ProjectFilters.vue";
import {
  filterAndSortProjects,
  getErrorMessage,
  getTagCounts,
  parsePortfolioQuery,
  serializePortfolioQuery,
  type PortfolioFilters,
  type PortfolioImage,
  type PortfolioProject,
} from "@/pages/portfolio/PortfolioHelper";
import { usePortfolioStore } from "@/stores/portfolio";

defineOptions({ name: "PortfolioPage" });

const route = useRoute();
const router = useRouter();
const portfolioStore = usePortfolioStore();
const filters = ref<PortfolioFilters>(parsePortfolioQuery(route.query));
const selectedProject = ref<PortfolioProject | null>(null);
const selectedImages = ref<PortfolioImage[]>([]);
const isDialogVisible = ref(false);
const isDetailLoading = ref(false);
const detailError = ref("");

const tagCounts = computed(() => getTagCounts(portfolioStore.projects));
const usedTags = computed(() =>
  portfolioStore.tags.filter((tag) => (tagCounts.value.get(tag.id) ?? 0) > 0),
);
const filteredProjects = computed(() =>
  filterAndSortProjects(portfolioStore.projects, filters.value),
);
const resultSummary = computed(
  () => `Showing ${filteredProjects.value.length} of ${portfolioStore.projects.length} projects`,
);

function clearFilters() {
  filters.value = {
    tagIds: [],
    q: "",
    sort: filters.value.sort,
  };
}

async function loadPortfolio(force = false) {
  await portfolioStore.ensureLoaded(force);
  syncProjectFromQuery(route.query);
}

async function openProject(project: PortfolioProject, updateUrl = true) {
  selectedProject.value = project;
  selectedImages.value = [];
  detailError.value = "";
  isDialogVisible.value = true;
  if (updateUrl) {
    void router.replace({
      query: {
        ...serializePortfolioQuery(filters.value),
        project: String(project.id),
      },
    });
  }
  await loadProjectImages(project);
}

function getProjectId(query: typeof route.query): number | null {
  const value = query.project;
  if (typeof value !== "string") return null;
  const projectId = Number(value);
  return Number.isInteger(projectId) && projectId > 0 ? projectId : null;
}

function syncProjectFromQuery(query: typeof route.query) {
  const projectId = getProjectId(query);
  if (projectId === null) {
    clearSelectedProject();
    return;
  }
  if (selectedProject.value?.id === projectId) return;
  const project = portfolioStore.projects.find((item) => item.id === projectId);
  if (project) {
    void openProject(project, false);
  } else {
    clearSelectedProject();
  }
}

function clearSelectedProject() {
  selectedProject.value = null;
  selectedImages.value = [];
  detailError.value = "";
  isDetailLoading.value = false;
  isDialogVisible.value = false;
}

async function loadProjectImages(project: PortfolioProject) {
  isDetailLoading.value = true;
  detailError.value = "";
  try {
    const images = await portfolioStore.loadImages(project.id);
    if (selectedProject.value?.id === project.id) {
      selectedImages.value = images;
    }
  } catch (error) {
    if (selectedProject.value?.id === project.id) {
      detailError.value = getErrorMessage(error);
    }
  } finally {
    if (selectedProject.value?.id === project.id) {
      isDetailLoading.value = false;
    }
  }
}

function retryProjectImages() {
  if (selectedProject.value) {
    void loadProjectImages(selectedProject.value);
  }
}

function handleDialogVisibility(visible: boolean) {
  if (visible) return;
  clearSelectedProject();
  void router.replace({ query: serializePortfolioQuery(filters.value) });
}

watch(
  () => route.query,
  (query) => {
    filters.value = parsePortfolioQuery(query);
    syncProjectFromQuery(query);
  },
);

watch(
  filters,
  (value) => {
    const projectId = getProjectId(route.query);
    const query = {
      ...serializePortfolioQuery(value),
      ...(projectId === null ? {} : { project: String(projectId) }),
    };
    if (JSON.stringify(query) !== JSON.stringify(route.query)) {
      router.replace({ query });
    }
  },
  { deep: true },
);

onMounted(() => {
  document.title = "Portfolio · Hammerhead";
  loadPortfolio();
});

onBeforeUnmount(() => {
  document.title = "Hammerhead";
});
</script>
<style scoped>
.contact-button {
  box-sizing: border-box;
  height: 44px;
  min-height: 44px;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-accent);
  border-radius: 4px;
  background: var(--color-accent);
  padding: 0 18px;
  color: var(--color-on-accent);
  font-size: 15px;
  font-weight: 700;
  line-height: 1;
  text-decoration: none;
  cursor: pointer;
  transition:
    background-color 150ms ease-out,
    border-color 150ms ease-out;
}

.contact-button:hover {
  border-color: var(--color-accent-hover);
  background: var(--color-accent-hover);
  color: var(--color-on-accent);
}
</style>
