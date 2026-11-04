import "./assets/main.css";

import { createApp } from "vue";
import { createPinia } from "pinia";
import ToastService from "primevue/toastservice";
import PrimeVue from "primevue/config";
import App from "./App.vue";

const app = createApp(App);
app.use(ToastService);

app.use(createPinia());
app.use(PrimeVue, { ripple: true });

app.mount("#app");
