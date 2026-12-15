import type {
  ImageResponseDto,
  ProjectResponseDto,
  StatusResponseDto,
  TagResponseDto,
} from "@/api/client";

export type PortfolioSort = "default" | "name-asc" | "name-desc";
export type StatusTone = "ok" | "warn" | "bad" | "neutral";

export interface PortfolioProject {
  id: number;
  name: string;
  description: string;
  statusId: number;
  statusName: string;
  tagIds: number[];
  coverImageId?: number;
  imageCount: number;
}

export interface PortfolioImage {
  id: number;
  projectId: number;
  contentType: string;
  originalFileName: string;
  byteLength: number;
  isPrimary: boolean;
}

export interface PortfolioTag {
  id: number;
  name: string;
  description: string;
}

export interface PortfolioStatus {
  id: number;
  name: string;
}

export interface PortfolioFilters {
  tagIds: number[];
  statusId?: number;
  q: string;
  sort: PortfolioSort;
}

const defaultFilters = (): PortfolioFilters => ({
  tagIds: [],
  q: "",
  sort: "default",
});

export function mapProjectDto(project: ProjectResponseDto): PortfolioProject | null {
  if (typeof project.projectId !== "number") return null;

  return {
    id: project.projectId,
    name: project.name ?? "",
    description: project.description ?? "",
    statusId: project.statusId ?? 0,
    statusName: project.statusName ?? "",
    tagIds: project.tagIds?.filter((tagId): tagId is number => typeof tagId === "number") ?? [],
    imageCount: 0,
  };
}

export function mapImageDto(image: ImageResponseDto): PortfolioImage | null {
  if (
    typeof image.imageId !== "number"
    || typeof image.projectId !== "number"
  ) {
    return null;
  }

  return {
    id: image.imageId,
    projectId: image.projectId,
    contentType: image.contentType ?? "",
    originalFileName: image.originalFileName ?? "",
    byteLength: image.byteLength ?? 0,
    isPrimary: image.isPrimary === true,
  };
}

export function mapTagDto(tag: TagResponseDto): PortfolioTag | null {
  if (typeof tag.tagId !== "number") return null;

  return {
    id: tag.tagId,
    name: tag.name ?? "",
    description: tag.description ?? "",
  };
}

export function mapStatusDto(status: StatusResponseDto): PortfolioStatus | null {
  if (typeof status.statusId !== "number") return null;

  return {
    id: status.statusId,
    name: status.name ?? "",
  };
}

export function getStatusTone(statusName: string): StatusTone {
  const value = statusName.toLowerCase();
  if (value.includes("complete")) return "ok";
  if (value.includes("progress")) return "warn";
  if (value.includes("error") || value.includes("cancel")) return "bad";
  return "neutral";
}

export function getStatusToneClasses(statusName: string): string {
  const tone = getStatusTone(statusName);
  if (tone === "ok") return "bg-ok-bg text-ok";
  if (tone === "warn") return "bg-warn-bg text-warn";
  if (tone === "bad") return "bg-bad-bg text-bad";
  return "bg-surface-100 text-muted";
}

export function getCoverImage(images: PortfolioImage[]): PortfolioImage | undefined {
  return [...images]
    .sort((a, b) => {
      if (a.isPrimary !== b.isPrimary) return a.isPrimary ? -1 : 1;
      return a.id - b.id;
    })[0];
}

export function buildImageUrl(projectId: number, imageId: number): string {
  return `/api/projects/${projectId}/images/${imageId}/content`;
}

export function getTagCounts(projects: PortfolioProject[]): Map<number, number> {
  const counts = new Map<number, number>();
  for (const project of projects) {
    for (const tagId of new Set(project.tagIds)) {
      counts.set(tagId, (counts.get(tagId) ?? 0) + 1);
    }
  }
  return counts;
}

export function filterAndSortProjects(
  projects: PortfolioProject[],
  filters: PortfolioFilters,
): PortfolioProject[] {
  const query = filters.q.trim().toLowerCase();
  const selectedTags = new Set(filters.tagIds);
  const filtered = projects.filter((project) => {
    if (filters.statusId !== undefined && project.statusId !== filters.statusId) {
      return false;
    }
    if (
      [...selectedTags].some((tagId) => !project.tagIds.includes(tagId))
    ) {
      return false;
    }
    if (
      query
      && !project.name.toLowerCase().includes(query)
      && !project.description.toLowerCase().includes(query)
    ) {
      return false;
    }
    return true;
  });

  if (filters.sort === "name-asc") {
    return filtered.sort((a, b) => a.name.localeCompare(b.name));
  }
  if (filters.sort === "name-desc") {
    return filtered.sort((a, b) => b.name.localeCompare(a.name));
  }
  return filtered;
}

export function parsePortfolioQuery(query: Record<string, unknown>): PortfolioFilters {
  const filters = defaultFilters();
  const tagIds = typeof query.tags === "string"
    ? query.tags
      .split(",")
    .map((value) => Number(value))
      .filter((value) => Number.isInteger(value) && value > 0)
    : [];
  if (tagIds) filters.tagIds = [...new Set(tagIds)];

  const statusId = typeof query.status === "string"
    ? Number(query.status)
    : Number.NaN;
  if (Number.isInteger(statusId) && statusId > 0) filters.statusId = statusId;

  if (typeof query.q === "string") filters.q = query.q.trim();
  if (query.sort === "name-asc" || query.sort === "name-desc") {
    filters.sort = query.sort;
  }
  return filters;
}

export function serializePortfolioQuery(filters: PortfolioFilters): Record<string, string> {
  const query: Record<string, string> = {};
  if (filters.tagIds.length > 0) query.tags = filters.tagIds.join(",");
  if (filters.statusId !== undefined) query.status = String(filters.statusId);
  if (filters.q.trim()) query.q = filters.q.trim();
  if (filters.sort !== "default") query.sort = filters.sort;
  return query;
}

export function getErrorMessage(error: unknown): string {
  if (error instanceof Error && error.message) return error.message;
  return "Request failure, please retry.";
}
