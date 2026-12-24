<script setup lang="ts">
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { router_names } from '@/router'
</script>

<template>
  <div class="container py-5 my-5 text-center">
    <div class="not_found_card theme_card mx-auto p-5">
      <div class="not_found_code text_theme">404</div>
      <h2 class="theme_heading mb-3">Page Not Found</h2>
      <p class="text-muted mb-4">
        The page you are looking for might have been moved, removed, or does not exist.
      </p>
      <div class="d-flex justify-content-center gap-3 flex-wrap">
        <RouterLink :to="{ name: router_names.home }" class="btn btn-primary px-4">
          <FontAwesomeIcon icon="house" class="me-2" />Go Home
        </RouterLink>
        <RouterLink :to="{ name: router_names.shop }" class="btn btn-outline-primary px-4">
          <FontAwesomeIcon icon="bag-shopping" class="me-2" />Browse Shop
        </RouterLink>
      </div>
    </div>
  </div>
</template>

<style scoped>
.not_found_card {
  max-width: 560px;
  border-top: 4px solid var(--first-color);
}

.not_found_code {
  font-family: var(--first-title-font);
  font-size: 96px;
  font-weight: 700;
  line-height: 1;
  margin-bottom: 12px;
}
</style>
