<template>
  <nav class="relative border-b border-line bg-bg" aria-label="Main navigation">
    <div class="mx-auto flex min-h-[76px] w-full max-w-(--container-page) items-center gap-3 px-4 sm:gap-5 sm:px-6 lg:px-10">
      <RouterLink to="/" class="flex shrink-0 items-center gap-2 text-ink no-underline">
        <LogoMark class="text-accent" />
        <span class="flex flex-col font-display leading-none">
          <span class="text-lg font-bold sm:text-xl">Hammerhead</span>
          <span class="mt-1 h-px w-full bg-accent" aria-hidden="true"></span>
          <span class="mt-1 text-xs font-semibold uppercase tracking-[0.28em] text-accent">Woodworking</span>
        </span>
      </RouterLink>

      <div class="hidden items-stretch gap-5 lg:flex">
        <RouterLink to="/" class="nav-link" :class="{ 'nav-link-active': route.path === '/' }">Home</RouterLink>
        <RouterLink to="/portfolio" class="nav-link" :class="{ 'nav-link-active': route.path === '/portfolio' }">
          Portfolio
        </RouterLink>
        <RouterLink to="/contact" class="nav-link" :class="{ 'nav-link-active': route.path === '/contact' }">
          Contact
        </RouterLink>

        <div v-if="isAdmin" ref="adminMenuRef" class="relative flex items-stretch">
          <button
            type="button"
            class="nav-link gap-2"
            :class="{ 'nav-link-active': isAdminRoute }"
            aria-controls="admin-navigation"
            :aria-expanded="adminMenuOpen"
            @click="adminMenuOpen = !adminMenuOpen"
          >
            Admin
            <i
              class="pi pi-chevron-down text-xs transition-transform"
              :class="{ 'rotate-180': adminMenuOpen }"
              aria-hidden="true"
            ></i>
          </button>
          <div
            v-if="adminMenuOpen"
            id="admin-navigation"
            class="absolute left-0 top-full z-50 mt-0.5 w-48 border border-line bg-surface p-1"
          >
            <RouterLink
              v-for="link in adminLinks"
              :key="link.to"
              :to="link.to"
              class="admin-link"
              :class="{ 'admin-link-active': route.path === link.to }"
              @click="adminMenuOpen = false"
            >
              {{ link.label }}
            </RouterLink>
          </div>
        </div>
      </div>

      <div class="ml-auto flex shrink-0 items-center gap-3 sm:gap-5">
        <div class="flex items-center gap-1.5 text-xs font-semibold text-muted sm:gap-2.5 sm:text-sm">
          <label for="role-switch" class="hidden sm:inline">User</label>
          <ToggleSwitch
            v-model="isAdmin"
            inputId="role-switch"
            aria-label="Switch between User and Admin modes"
          />
          <label for="role-switch" class="hidden sm:inline">Admin</label>
        </div>

        <RouterLink to="/contact" class="contact-button hidden sm:inline-flex">
          Contact Us
        </RouterLink>

        <button
          type="button"
          class="flex h-11 w-11 items-center justify-center rounded-sm border border-line bg-surface text-ink lg:hidden"
          :aria-expanded="mobileMenuOpen"
          aria-controls="mobile-navigation"
          :aria-label="mobileMenuOpen ? 'Close navigation menu' : 'Open navigation menu'"
          @click="mobileMenuOpen = !mobileMenuOpen"
        >
          <i :class="mobileMenuOpen ? 'pi pi-times' : 'pi pi-bars'" aria-hidden="true"></i>
        </button>
      </div>
    </div>

    <div
      v-if="mobileMenuOpen"
      id="mobile-navigation"
      class="absolute left-0 right-0 z-50 border-b border-line bg-bg px-5 py-3 lg:hidden"
    >
      <RouterLink to="/" class="mobile-link" :class="{ 'mobile-link-active': route.path === '/' }" @click="closeMobileMenu">
        Home
      </RouterLink>
      <RouterLink
        to="/portfolio"
        class="mobile-link"
        :class="{ 'mobile-link-active': route.path === '/portfolio' }"
        @click="closeMobileMenu"
      >
        Portfolio
      </RouterLink>
      <RouterLink
        to="/contact"
        class="mobile-link"
        :class="{ 'mobile-link-active': route.path === '/contact' }"
        @click="closeMobileMenu"
      >
        Contact
      </RouterLink>
      <div v-if="isAdmin" class="border-t border-line pt-2">
        <button
          type="button"
          class="mobile-link w-full justify-between"
          :class="{ 'mobile-link-active': isAdminRoute }"
          aria-controls="mobile-admin-navigation"
          :aria-expanded="mobileAdminMenuOpen"
          @click="mobileAdminMenuOpen = !mobileAdminMenuOpen"
        >
          Admin
          <i class="pi pi-chevron-down text-xs" :class="{ 'rotate-180': mobileAdminMenuOpen }" aria-hidden="true"></i>
        </button>
        <div v-if="mobileAdminMenuOpen" id="mobile-admin-navigation" class="pl-3">
          <RouterLink
            v-for="link in adminLinks"
            :key="link.to"
            :to="link.to"
            class="mobile-link"
            :class="{ 'mobile-link-active': route.path === link.to }"
            @click="closeMobileMenu"
          >
            {{ link.label }}
          </RouterLink>
        </div>
      </div>
      <RouterLink to="/contact" class="contact-button mt-2 flex sm:hidden" @click="closeMobileMenu">
        Contact Us
      </RouterLink>
    </div>
  </nav>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from "vue";
import { RouterLink, useRoute, useRouter } from "vue-router";
import ToggleSwitch from "primevue/toggleswitch";
import LogoMark from "./LogoMark.vue";
import { useDemoRoleStore } from "@/stores/demoRole";

defineOptions({ name: "SiteNavBar" });

const roleStore = useDemoRoleStore();
const route = useRoute();
const router = useRouter();
const adminMenuRef = ref<HTMLElement | null>(null);
const adminMenuOpen = ref(false);
const mobileMenuOpen = ref(false);
const mobileAdminMenuOpen = ref(false);

const isAdmin = computed({
  get: () => roleStore.role === "Admin",
  set: (enabled: boolean) => roleStore.setRole(enabled ? "Admin" : "User"),
});
const isAdminRoute = computed(() => route.path.startsWith("/admin/"));

const adminLinks = [
  { to: "/admin/projects", label: "Projects" },
  { to: "/admin/statuses", label: "Statuses" },
  { to: "/admin/tags", label: "Tags" },
  { to: "/admin/images", label: "Images" },
];

function closeMobileMenu() {
  mobileMenuOpen.value = false;
  mobileAdminMenuOpen.value = false;
}

function closeAdminMenuOnOutsideClick(event: PointerEvent) {
  if (event.target instanceof Node && !adminMenuRef.value?.contains(event.target)) {
    adminMenuOpen.value = false;
  }
}

function closeAdminMenuOnEscape(event: KeyboardEvent) {
  if (event.key === "Escape") {
    adminMenuOpen.value = false;
  }
}

watch(isAdmin, (admin) => {
  adminMenuOpen.value = false;
  mobileAdminMenuOpen.value = false;
  if (!admin && route.matched.some((record) => record.meta.requiresAdmin)) {
    void router.replace({ name: "forbidden" });
  }
});

watch(() => route.fullPath, () => {
  adminMenuOpen.value = false;
  closeMobileMenu();
});

onMounted(() => {
  document.addEventListener("pointerdown", closeAdminMenuOnOutsideClick);
  document.addEventListener("keydown", closeAdminMenuOnEscape);
});

onBeforeUnmount(() => {
  document.removeEventListener("pointerdown", closeAdminMenuOnOutsideClick);
  document.removeEventListener("keydown", closeAdminMenuOnEscape);
});
</script>

<style scoped>
.nav-link {
  display: inline-flex;
  min-height: 76px;
  align-items: center;
  border: 0;
  border-bottom: 2px solid transparent;
  background: transparent;
  padding: 0 2px;
  color: var(--color-ink);
  font: inherit;
  font-weight: 600;
  cursor: pointer;
  text-decoration: none;
  transition: border-color 150ms ease-out;
}

.nav-link:hover,
.nav-link-active {
  border-bottom-color: var(--color-accent);
  color: var(--color-ink);
}

.admin-link,
.mobile-link {
  display: flex;
  min-height: 44px;
  align-items: center;
  padding: 0 12px;
  color: var(--color-ink);
  font-weight: 600;
  text-decoration: none;
}

.admin-link:hover,
.mobile-link:hover {
  background: var(--color-bg);
}

.admin-link-active,
.mobile-link-active {
  border-bottom: 2px solid var(--color-accent);
}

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
  transition: background-color 150ms ease-out, border-color 150ms ease-out;
}

.contact-button:hover {
  border-color: var(--color-accent-hover);
  background: var(--color-accent-hover);
  color: var(--color-on-accent);
}
</style>
