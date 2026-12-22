<script setup lang="ts">
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { PageBannerComponent, BreadcrumbValue } from '@/components/pageBannerComponent'
import { router_names } from '@/router'

const breadcrumbs = [new BreadcrumbValue({ text: 'About Us' })]
</script>

<template>
  <PageBannerComponent :breadcrumbList="breadcrumbs" title="About Salsha" />
  <div class="container py-5">
    <div class="row align-items-center g-5 mb-5">
      <div class="col-lg-6">
        <h2 class="text_theme mb-3">Crafted for Everyday Elegance</h2>
        <p class="text-muted lh-lg">
          Salsha brings together curated clothing and accessories designed for modern everyday style.
          We focus on timeless silhouettes, dependable fabric quality, and effortless shopping from
          discovery to doorstep delivery.
        </p>
        <p class="text-muted lh-lg mb-4">
          Every collection is hand-picked to combine comfort, versatility, and thoughtful details so
          you can build a wardrobe that lasts beyond a single season.
        </p>
        <RouterLink :to="{ name: router_names.shop }" class="btn btn-primary px-4">
          Explore Collection
        </RouterLink>
      </div>
      <div class="col-lg-6">
        <div class="row g-3">
          <div class="col-sm-6">
            <div class="value_card theme_border p-4 h-100">
              <FontAwesomeIcon icon="truck" class="value_icon text_theme mb-3" />
              <h5 class="text_theme">Fast Delivery</h5>
              <p class="text-muted small mb-0">Reliable shipping with live cargo tracking on every order.</p>
            </div>
          </div>
          <div class="col-sm-6">
            <div class="value_card theme_border p-4 h-100">
              <FontAwesomeIcon icon="shield-halved" class="value_icon text_theme mb-3" />
              <h5 class="text_theme">14-Day Returns</h5>
              <p class="text-muted small mb-0">Simple, transparent return and cancellation guarantee.</p>
            </div>
          </div>
          <div class="col-sm-6">
            <div class="value_card theme_border p-4 h-100">
              <FontAwesomeIcon icon="credit-card" class="value_icon text_theme mb-3" />
              <h5 class="text_theme">Secure Payments</h5>
              <p class="text-muted small mb-0">Protected online checkout powered by Iyzipay.</p>
            </div>
          </div>
          <div class="col-sm-6">
            <div class="value_card theme_border p-4 h-100">
              <FontAwesomeIcon icon="headset" class="value_icon text_theme mb-3" />
              <h5 class="text_theme">Dedicated Support</h5>
              <p class="text-muted small mb-0">Need help? Reach our team anytime via our contact page.</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.value_card {
  background: var(--white-color);
  border-radius: 6px;
}

.value_icon {
  font-size: 28px;
}
</style>
