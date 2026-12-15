<template>
  <div class="mx-auto w-full max-w-(--container-page) px-6 py-10 md:px-10">
    <section aria-labelledby="home-title">
      <div class="max-w-4xl">
        <h1 id="home-title">{{ TAGLINE }}</h1>
        <p class="mt-5 max-w-2xl text-lg leading-8 text-muted">
          {{ HERO_INTRO }}
        </p>
        <div class="mt-7 flex flex-wrap gap-3">
          <RouterLink to="/portfolio" class="site-button">
            View the portfolio
          </RouterLink>
          <RouterLink to="/contact" class="site-button-outline">
            Get in touch
          </RouterLink>
        </div>
      </div>
    </section>

    <section aria-labelledby="about-title" class="mt-14">
      <h2 id="about-title">About Hammerhead</h2>
      <div class="mt-5 max-w-3xl space-y-4 text-muted">
        <p v-for="paragraph in ABOUT_PARAGRAPHS" :key="paragraph">
          {{ paragraph }}
        </p>
      </div>
    </section>

    <section
      v-if="portfolioStore.isLoading"
      aria-labelledby="featured-title"
      class="mt-14"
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

    <section
      v-else-if="featuredProject"
      aria-labelledby="featured-title"
      class="mt-14"
    >
      <h2 id="featured-title">Featured project</h2>
      <FeaturedProject
        :project="featuredProject"
        :tags="portfolioStore.tags"
        class="mt-5"
      />
    </section>

    <section
      aria-labelledby="closing-title"
      class="mt-14 rounded-md border border-line bg-panel px-6 py-8 text-center shadow-card"
    >
      <h2 id="closing-title">Interested in working together?</h2>
      <RouterLink to="/contact" class="site-button mt-5">
        Get in touch
      </RouterLink>
    </section>
  </div>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted } from "vue";
import { RouterLink } from "vue-router";
import Skeleton from "primevue/skeleton";
import FeaturedProject from "@/components/home/FeaturedProject.vue";
import { TAGLINE } from "@/config/site";
import { pickFeaturedProject } from "@/pages/HomeHelper";
import { usePortfolioStore } from "@/stores/portfolio";

defineOptions({ name: "HomePage" });

const HERO_INTRO =
  "Explore custom furniture built for real homes and the people who live in them.";
const ABOUT_PARAGRAPHS = [
  "Hammerhead Woodworking builds custom furniture in Central Wisconsin, made to suit each client and built from the materials they choose.",
  "Founded in 2021 in a garage shop, it has grown from a self-taught hobby into a small business. This site collects the finished pieces.",
] as const;

const portfolioStore = usePortfolioStore();
const featuredProject = computed(() =>
  pickFeaturedProject(portfolioStore.projects),
);

onMounted(() => {
  document.title = "Hammerhead";
  void portfolioStore.ensureLoaded().catch(() => undefined);
});

onBeforeUnmount(() => {
  document.title = "Hammerhead";
});
</script>
