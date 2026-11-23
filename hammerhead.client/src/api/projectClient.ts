import { ProjectClient } from "@/api/client";
import { useDemoRoleStore } from "@/stores/demoRole";

export function createProjectClient(): ProjectClient {
  const demoRoleStore = useDemoRoleStore();

  return new ProjectClient("", {
    fetch(input, init) {
      // Save any existing headers if they exist
      const headers = new Headers(input instanceof Request ? input.headers : undefined);
      new Headers(init?.headers).forEach((value, key) => {
        headers.set(key, value);
      });

      // Set role permission at the time of req
      headers.set("Demo-Permission", demoRoleStore.role);

      return window.fetch(input, { ...init, headers });
    },
  });
}
