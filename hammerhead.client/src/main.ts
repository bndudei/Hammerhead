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
      50: "#f4f1ed", 100: "#e7ded7", 200: "#d0c0b1", 300: "#b69b85", 400: "#977252",
      500: "#7A4A21", 600: "#69401c", 700: "#583518", 800: "#462a13", 900: "#331f0e", 950: "#221509",
    },
    colorScheme: {
      light: {
        primary: { color: "#7A4A21", contrastColor: "#ffffff", hoverColor: "#5F3718", activeColor: "#583518" },
        surface: { 0: "#FBF8F2", 50: "#F4EFE6", 100: "#EBE4D7", 200: "#D9CFBF", 300: "#C4B8A5", 400: "#9C8F7E", 500: "#6B5E52", 600: "#574B41", 700: "#43392F", 800: "#33291F", 900: "#2A211B", 950: "#1C1510" },
        formField: { borderColor: "#D9CFBF", hoverBorderColor: "#7A4A21", focusBorderColor: "#7A4A21", background: "#FBF8F2", color: "#2A211B" },
      },
    },
  },
});

app.use(PrimeVue, {
  ripple: false,
  theme: {
    preset: Hammerhead,
    options: { darkModeSelector: false, cssLayer: { name: "primevue", order: "theme, base, primevue" } },
  },
});
app.use(router);

app.mount("#app");
