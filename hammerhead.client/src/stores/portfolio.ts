import { defineStore } from "pinia";
import { ref } from "vue";
import { createProjectClient } from "@/api/projectClient";
import {
  getCoverImage,
  getErrorMessage,
  mapImageDto,
  mapProjectDto,
  mapStatusDto,
  mapTagDto,
  type PortfolioImage,
  type PortfolioProject,
  type PortfolioStatus,
  type PortfolioTag,
} from "@/pages/portfolio/PortfolioHelper";

export const usePortfolioStore = defineStore("portfolio", () => {
  const client = createProjectClient();
  const projects = ref<PortfolioProject[]>([]);
  const tags = ref<PortfolioTag[]>([]);
  const statuses = ref<PortfolioStatus[]>([]);
  const imagesByProject = ref<Record<number, PortfolioImage[]>>({});
  const isLoading = ref(false);
  const errorMessage = ref("");

  let loaded = false;
  let loadPromise: Promise<void> | null = null;
  let loadRequestId = 0;

  function setProjectImages(projectId: number, images: PortfolioImage[]) {
    imagesByProject.value[projectId] = images;
    const project = projects.value.find((item) => item.id === projectId);
    if (project) {
      project.coverImageId = getCoverImage(images)?.id;
      project.imageCount = images.length;
    }
  }

  async function loadImages(projectId: number): Promise<PortfolioImage[]> {
    const cached = imagesByProject.value[projectId];
    if (cached) return cached;

    const response = await client.getListImagesByProjectId(projectId);
    const images = (response ?? [])
      .map(mapImageDto)
      .filter((image): image is PortfolioImage => image !== null);
    setProjectImages(projectId, images);
    return images;
  }

  async function performLoad(): Promise<void> {
    const requestId = ++loadRequestId;
    isLoading.value = true;
    errorMessage.value = "";
    try {
      const [projectResponse, tagResponse, statusResponse] = await Promise.all([
        client.getListProjects(),
        client.getListTags(),
        client.getListStatuses(),
      ]);
      if (requestId !== loadRequestId) return;

      const nextProjects = (projectResponse ?? [])
        .map(mapProjectDto)
        .filter((project): project is PortfolioProject => project !== null);
      const nextTags = (tagResponse ?? [])
        .map(mapTagDto)
        .filter((tag): tag is PortfolioTag => tag !== null);
      const nextStatuses = (statusResponse ?? [])
        .map(mapStatusDto)
        .filter((status): status is PortfolioStatus => status !== null);

      projects.value = nextProjects;
      tags.value = nextTags;
      statuses.value = nextStatuses;
      const imageLists = await Promise.all(
        nextProjects.map((project) => loadImages(project.id)),
      );
      if (requestId !== loadRequestId) return;

      nextProjects.forEach((project, index) => {
        setProjectImages(project.id, imageLists[index] ?? []);
      });
      loaded = true;
    } catch (error) {
      if (requestId === loadRequestId) {
        errorMessage.value = getErrorMessage(error);
      }
      throw error;
    } finally {
      if (requestId === loadRequestId) isLoading.value = false;
    }
  }

  async function ensureLoaded(force = false): Promise<void> {
    if (loaded && !force) return;
    if (loadPromise && !force) return loadPromise;

    loadPromise = performLoad();
    try {
      await loadPromise;
    } finally {
      loadPromise = null;
    }
  }

  async function reload(): Promise<void> {
    loaded = false;
    await ensureLoaded(true);
  }

  return {
    projects,
    tags,
    statuses,
    imagesByProject,
    isLoading,
    errorMessage,
    ensureLoaded,
    reload,
    loadImages,
  };
});
