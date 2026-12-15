import { createRouter, createWebHistory, type RouteRecordRaw } from "vue-router";
import { useDemoRoleStore } from "@/stores/demoRole";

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
  {
    path: "/contact",
    name: "contact",
    component: () => import("@/pages/Contact.vue"),
  },
  {
    path: "/403",
    name: "forbidden",
    component: () => import("@/pages/ForbiddenPage.vue"),
  },

  // Admin (CRUD views)
  {
    path: "/admin/projects",
    name: "admin-projects",
    component: () => import("@/pages/admin/ProjectPage.vue"),
    meta: { requiresAdmin: true },
  },
  {
    path: "/admin/statuses",
    name: "admin-statuses",
    component: () => import("@/pages/admin/StatusPage.vue"),
    meta: { requiresAdmin: true },
  },
  {
    path: "/admin/tags",
    name: "admin-tags",
    component: () => import("@/pages/admin/TagPage.vue"),
    meta: { requiresAdmin: true },
  },
  {
    path: "/admin/images",
    name: "admin-images",
    component: () => import("@/pages/admin/ImagePage.vue"),
    meta: { requiresAdmin: true },
  },
];

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
});

router.beforeEach((to) => {
  const requiresAdmin = to.matched.some((record) => record.meta.requiresAdmin);
  if (requiresAdmin && useDemoRoleStore().role !== "Admin") {
    return { name: "forbidden" };
  }
});

export default router;
