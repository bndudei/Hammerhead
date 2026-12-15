<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-10 md:px-10">
    <section
      aria-labelledby="home-title"
      class="relative isolate overflow-hidden rounded-md border border-line bg-panel shadow-card"
    >
      <img
        :src="heroImage"
        alt=""
        width="4032"
        height="3024"
        fetchpriority="high"
        decoding="async"
        class="absolute inset-0 -z-20 h-full w-full object-cover object-center"
        aria-hidden="true"
      />
      <div
        class="absolute inset-0 -z-10 bg-gradient-to-r from-white/95 via-white/75 to-white/20"
        aria-hidden="true"
      ></div>
      <div class="relative max-w-4xl px-6 py-12 md:px-10 md:py-16">
        <h1 id="home-title">Custom Woodworking</h1>
        <p class="mt-5 max-w-2xl text-lg leading-8 text-ink">
          {{ HERO_INTRO }}
        </p>
        <div class="mt-7 flex flex-wrap gap-3">
          <RouterLink to="/portfolio" class="site-button"> View the portfolio </RouterLink>
          <RouterLink to="/contact" class="site-button-outline"> Get in touch </RouterLink>
        </div>
      </div>
    </section>

    <section
      v-if="portfolioStore.isLoading"
      aria-labelledby="featured-title"
      class="mt-10"
      aria-busy="true"
      aria-label="Loading featured project"
    >
      <h2 id="featured-title">Featured project</h2>
      <div
        class="mt-5 overflow-hidden rounded-md border border-line bg-panel shadow-card md:grid md:grid-cols-2"
      >
        <Skeleton height="24rem" />
        <div class="space-y-4 p-6 md:p-8">
          <Skeleton height="1.5rem" width="24%" />
          <Skeleton height="2rem" width="70%" />
          <Skeleton height="1rem" />
          <Skeleton height="1rem" />
          <Skeleton height="1rem" width="86%" />
          <Skeleton height="2.5rem" width="45%" />
        </div>
      </div>
    </section>

    <section v-else-if="featuredProject" aria-labelledby="featured-title" class="mt-10">
      <h2 id="featured-title">Featured project</h2>
      <FeaturedProject :project="featuredProject" :tags="portfolioStore.tags" class="mt-5" />
    </section>

    <section aria-labelledby="about-title" class="mt-10">
      <h2 id="about-title">Our History</h2>
      <div class="mt-5 grid items-center gap-8 md:grid-cols-[minmax(0,3fr)_minmax(0,1fr)]">
        <div class="max-w-3xl space-y-6 text-base leading-7 text-muted md:text-lg md:leading-8">
          <p v-for="paragraph in ABOUT_PARAGRAPHS" :key="paragraph">
            {{ paragraph }}
          </p>
        </div>
        <img
          :src="historyImage"
          alt="Woodworker beside a coffee table"
          width="896"
          height="1157"
          loading="lazy"
          decoding="async"
          class="aspect-[4/5] w-full max-w-64 justify-self-end rounded-md border border-line object-cover shadow-card"
        />
      </div>
    </section>

    <section
      aria-labelledby="closing-title"
      class="mt-14 rounded-md border border-line bg-panel px-6 py-6 text-center shadow-card"
    >
      <h2 id="closing-title">Interested in working together?</h2>
      <RouterLink to="/contact" class="site-button mt-5"> Get in touch </RouterLink>
    </section>
  </div>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted } from "vue";
import { RouterLink } from "vue-router";
import Skeleton from "primevue/skeleton";
import heroImage from "@/assets/IMG_1284.jpg";
import historyImage from "@/assets/IMG_6503.jpg";
import FeaturedProject from "@/components/home/FeaturedProject.vue";
import { pickFeaturedProject } from "@/pages/HomeHelper";
import { usePortfolioStore } from "@/stores/portfolio";

defineOptions({ name: "HomePage" });

const HERO_INTRO = "Explore handmade, custom furniture built for real people.";
const ABOUT_PARAGRAPHS = [
  "Hammerhead Woodworking was founded in Central Wisconsin in 2021 to provide local customers with high-quality wooden furniture tailored to each client's needs.",
  "The journey began with a teenager who had no woodworking experience and only a few construction tools. It has grown into a woodworking business whose finished furniture has reached customers across the nation.",
  "We continue to build custom pieces that combine practical design, durable materials, and the character of locally sourced wood.",
] as const;

const portfolioStore = usePortfolioStore();
const featuredProject = computed(() => pickFeaturedProject(portfolioStore.projects));

onMounted(() => {
  document.title = "Hammerhead";
  void portfolioStore.ensureLoaded().catch(() => undefined);
});

onBeforeUnmount(() => {
  document.title = "Hammerhead";
});
</script>
