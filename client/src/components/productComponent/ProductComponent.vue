<script setup lang="ts">
import { computed } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { RouterLink } from 'vue-router'
import { ProductComponentValue } from './'
import { router_names } from '@/router'

const props = defineProps<{
  value: ProductComponentValue
}>()

const discountPct = computed(() => {
  const sale = Number(props.value.price)
  const orig = Number(props.value.compareAtPrice ?? 0)
  if (!Number.isFinite(sale) || !Number.isFinite(orig) || sale <= 0 || orig <= sale) return 0
  return Math.round(((orig - sale) / orig) * 100)
})

const isOutOfStock = computed(() => (props.value.stock ?? 1) <= 0)
</script>

<template>
  <RouterLink
    :to="{ name: router_names.product, params: { id: value.id } }"
    class="d-flex flex-wrap text-center product_card_link"
  >
    <div class="col-12 position-relative bs_img_wrap">
      <img
        :src="Array.isArray(value.image) ? value.image[0] : value.image"
        :alt="value.name"
        :class="['w-100 bs_img', { bs_img_oos: isOutOfStock }]"
      />
      <span v-if="discountPct > 0" class="product_badge product_badge_sale">-{{ discountPct }}%</span>
      <span v-if="isOutOfStock" class="product_badge product_badge_oos">Out of Stock</span>
    </div>
    <span class="col-12 mt-2 bs_title">{{ value.name }}</span>
    <span class="col-6 bs_price">
      ${{ value.price }}
      <del v-if="discountPct > 0" class="bs_compare_price">${{ value.compareAtPrice }}</del>
    </span>
    <span class="col-6 bs_star">
      {{ value.star }} <FontAwesomeIcon icon="star" class="bs_star_icon" />
    </span>
  </RouterLink>
</template>

<style scoped>
.product_card_link {
  align-content: flex-start;
}

.bs_img_wrap {
  overflow: hidden;
  border-radius: var(--bs-border-radius);
}

.bs_img {
  height: fit-content;
  aspect-ratio: 12/16;
  object-fit: cover;
  border-radius: var(--bs-border-radius);
  transition: transform 0.25s ease, opacity 0.25s ease;
}

.product_card_link:hover .bs_img {
  transform: scale(1.02);
}

.bs_img_oos {
  opacity: 0.65;
  filter: grayscale(25%);
}

.product_badge {
  position: absolute;
  top: 8px;
  font-size: 11px;
  font-weight: 600;
  padding: 3px 8px;
  border-radius: 3px;
  line-height: 1.3;
  letter-spacing: 0.02em;
}

.product_badge_sale {
  left: 8px;
  background-color: var(--first-color);
  color: var(--white-color);
}

.product_badge_oos {
  right: 8px;
  background-color: rgba(33, 37, 41, 0.86);
  color: #fff;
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

.bs_compare_price {
  font-size: 0.78em;
  color: #888;
  margin-left: 4px;
  font-weight: 400;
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

@media (max-width: 575.98px) {
  .bs_title {
    font-size: 14px;
  }

  .bs_price,
  .bs_star {
    font-size: 13px;
  }

  .product_badge {
    font-size: 10px;
    padding: 2px 6px;
  }
}
</style>
