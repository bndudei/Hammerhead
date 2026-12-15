import {
  getStatusTone,
  type PortfolioProject,
} from "@/pages/portfolio/PortfolioHelper";

export function pickFeaturedProject(
  projects: PortfolioProject[],
): PortfolioProject | null {
  const projectsWithCover = projects.filter(
    (project) => project.coverImageId !== undefined,
  );
  return (
    projectsWithCover.find(
      (project) => getStatusTone(project.statusName) === "ok",
    )
    ?? projectsWithCover[0]
    ?? null
  );
}
