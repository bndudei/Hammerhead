import { createRouter, createWebHistory, type RouteRecordRaw } from "vue-router";

const routes: Array<RouteRecordRaw> = [
  {
    path: "/",
    name: "home",
    component: () => import("@/pages/Home.vue"),
  },
  {
    path: "/portfolio",
    name: "portfolio",
    component: () => import("@/pages/portfolio/Portfolio.vue"),
  },

  // Admin (CRUD views)
  {
    path: "/admin/projects",
    name: "admin-projects",
    component: () => import("@/pages/admin/ProjectPage.vue"),
  },
  {
    path: "/admin/statuses",
    name: "admin-statuses",
    component: () => import("@/pages/admin/StatusPage.vue"),
  },
  {
    path: "/admin/tags",
    name: "admin-tags",
    component: () => import("@/pages/admin/TagPage.vue"),
  },
  {
    path: "/admin/images",
    name: "admin-images",
    component: () => import("@/pages/admin/ImagePage.vue"),
  },
];

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
});

export default router;
