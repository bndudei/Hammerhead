import { defineStore } from "pinia";
import { ref } from "vue";

export type DemoRole = "User" | "Admin";

const STORAGE_KEY = "hammerhead.demoRole";
const DEFAULT_ROLE: DemoRole = "User";

function isDemoRole(value: string | null): value is DemoRole {
  return value === "User" || value === "Admin";
}

function readStoredRole(): DemoRole {
  if (typeof window === "undefined") {
    return DEFAULT_ROLE;
  }

  try {
    const stored = window.localStorage.getItem(STORAGE_KEY);
    return isDemoRole(stored) ? stored : DEFAULT_ROLE;
  } catch (error) {
    console.error("Unable to read the saved demo role from local storage.", error);
    return DEFAULT_ROLE;
  }
}

export const useDemoRoleStore = defineStore("demoRole", () => {
  const role = ref<DemoRole>(readStoredRole());

  function setRole(newRole: DemoRole) {
    role.value = newRole;

    if (typeof window === "undefined") {
      return;
    }

    try {
      window.localStorage.setItem(STORAGE_KEY, newRole);
    } catch (error) {
      console.error("Unable to save the demo role to local storage.", error);
    }
  }

  function toggleRole() {
    setRole(role.value === "User" ? "Admin" : "User");
  }

  return { role, setRole, toggleRole };
});
