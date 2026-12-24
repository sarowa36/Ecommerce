<script setup>
import { ProductComponentValue } from './';
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome';
import { RouterLink } from 'vue-router';
import { router_names } from '@/router';

defineProps({
  value: {
    type: ProductComponentValue,
    required: true
  }
})
</script>
<template>
  <RouterLink :to="{name:router_names.product,params:{id:value.id}}" class="d-flex flex-wrap text-center product_card_link">
    <img :src="value.image" :alt="value.name" class="col-12 bs_img">
    <span class="col-12 mt-2 bs_title">{{ value.name }}</span>
    <span class="col-6 bs_price">${{ value.price }}</span>
    <span class="col-6 bs_star">{{ value.star }} <FontAwesomeIcon icon="star" class="bs_star_icon"></FontAwesomeIcon></span>
  </RouterLink>
</template>
<style scoped>
.product_card_link {
  align-content: flex-start;
}

.bs_title {
  color: var(--third-color);
  text-align: center;
  font-size: 19px;
  font-style: normal;
  font-weight: 600;
  line-height: 1.3;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
  margin-bottom: 4px;
}

.bs_price {
  color: var(--third-color);
  font-family: var(--first-font);
  font-size: 18px;
  font-style: normal;
  font-weight: 500;
  line-height: normal;
  border-right: 1px solid color-mix(in srgb, var(--third-color) 40%, transparent);
  height: fit-content;
}

.bs_star {
  color: var(--third-color);
  font-size: 18px;
  font-style: normal;
  font-weight: 500;
  line-height: normal;
  height: fit-content;
}

.bs_star_icon {
  color: var(--star-color);
  font-size: 0.85em;
}

.bs_img {
  height: fit-content;
  aspect-ratio: 12/16;
  object-fit: cover;
  border-radius: var(--bs-border-radius);
}

@media (max-width: 575.98px) {
  .bs_title {
    font-size: 14px;
  }

  .bs_price,
  .bs_star {
    font-size: 13px;
  }
}
</style>