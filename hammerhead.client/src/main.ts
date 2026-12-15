import "./assets/main.css";

import "@fontsource-variable/archivo";
import "@fontsource-variable/source-sans-3";
import { createApp } from "vue";
import { createPinia } from "pinia";
import ToastService from "primevue/toastservice";
import ConfirmationService from "primevue/confirmationservice";
import PrimeVue from "primevue/config";
import Tooltip from "primevue/tooltip";
import Aura from "@primeuix/themes/aura";
import { definePreset } from "@primeuix/themes";
import App from "./App.vue";
import router from "./router";

const app = createApp(App);
app.use(ToastService);
app.use(ConfirmationService);
app.directive("tooltip", Tooltip);

app.use(createPinia());
const Hammerhead = definePreset(Aura, {
  semantic: {
    primary: {
      50: "var(--color-accent-50)", 100: "var(--color-accent-100)", 200: "var(--color-accent-200)",
      300: "var(--color-accent-300)", 400: "var(--color-accent-400)", 500: "var(--color-accent-500)",
      600: "var(--color-accent-600)", 700: "var(--color-accent-700)", 800: "var(--color-accent-800)",
      900: "var(--color-accent-900)", 950: "var(--color-accent-950)",
    },
    colorScheme: {
      light: {
        primary: {
          color: "var(--color-accent)",
          contrastColor: "var(--color-on-accent)",
          hoverColor: "var(--color-accent-hover)",
          activeColor: "var(--color-accent-700)",
        },
        surface: {
          0: "var(--color-surface-0)", 50: "var(--color-surface-50)", 100: "var(--color-surface-100)",
          200: "var(--color-surface-200)", 300: "var(--color-surface-300)", 400: "var(--color-surface-400)",
          500: "var(--color-surface-500)", 600: "var(--color-surface-600)", 700: "var(--color-surface-700)",
          800: "var(--color-surface-800)", 900: "var(--color-surface-900)", 950: "var(--color-surface-950)",
        },
        formField: {
          borderColor: "var(--color-line)",
          hoverBorderColor: "var(--color-accent)",
          focusBorderColor: "var(--color-accent)",
          background: "var(--color-panel)",
          color: "var(--color-ink)",
        },
      },
    },
  },
  components: {
    dialog: {
      root: {
        background: "var(--color-panel)",
        borderColor: "var(--color-line)",
        color: "var(--color-ink)",
        shadow: "var(--shadow-modal)",
        borderRadius: "var(--radius-md)",
      },
      header: { padding: "1.25rem 1.5rem" },
      content: { padding: "1.25rem 1.5rem" },
      footer: { padding: "1rem 1.5rem" },
    },
  },
});

app.use(PrimeVue, {
  ripple: false,
  theme: {
    preset: Hammerhead,
    // Light-only palette is intentional.
    options: { darkModeSelector: false, cssLayer: { name: "primevue", order: "theme, base, primevue" } },
  },
});
app.use(router);

app.mount("#app");
