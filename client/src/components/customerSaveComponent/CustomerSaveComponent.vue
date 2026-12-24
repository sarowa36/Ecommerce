<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { router_names } from '@/router'
import type { CustomerSave } from '@/types'

const props = defineProps<{
  value: CustomerSave
}>()

defineEmits<{
  edit: [save: CustomerSave]
  delete: [save: CustomerSave]
}>()

const previewItems = computed(() => (props.value.items ?? []).slice(0, 3))
const remainingCount = computed(() => Math.max(0, (props.value.items?.length ?? 0) - 3))
</script>

<template>
  <div class="savelist_item theme_border bg-white h-100 d-flex flex-column justify-content-between">
    <div class="savelist_top d-flex justify-content-between align-items-start gap-2">
      <div>
        <RouterLink
          class="h5 savelist_title m-0 d-block text_theme"
          :to="{ name: router_names.user_save, params: { id: value.id } }"
        >
          {{ value.name }}
        </RouterLink>
        <span class="small text-muted">
          {{ value.items?.length ?? 0 }} {{ (value.items?.length ?? 0) === 1 ? 'item' : 'items' }}
        </span>
      </div>
      <div class="savelist_action_buttons d-flex gap-2">
        <button
          type="button"
          class="btn btn-outline-primary btn-sm"
          title="Rename list"
          @click="$emit('edit', value)"
        >
          <FontAwesomeIcon icon="pen" />
        </button>
        <button
          type="button"
          class="btn btn-outline-danger btn-sm"
          title="Delete list"
          @click="$emit('delete', value)"
        >
          <FontAwesomeIcon icon="trash" />
        </button>
      </div>
    </div>

    <RouterLink
      :to="{ name: router_names.user_save, params: { id: value.id } }"
      class="savelist_products mt-3"
    >
      <template v-if="previewItems.length > 0">
        <img
          v-for="item in previewItems"
          :key="item.id"
          :src="item.product?.images?.[0] || '/logo.svg'"
          :alt="item.product?.name || 'Saved product'"
          class="savelist_product"
        />
        <div v-if="remainingCount > 0" class="savelist_product savelist_more text_theme fw-bold">
          +{{ remainingCount }}
        </div>
        <div v-else class="savelist_product savelist_more text_theme">
          <FontAwesomeIcon icon="arrow-right" />
        </div>
      </template>
      <div v-else class="savelist_empty text-muted small">
        <FontAwesomeIcon icon="bookmark" class="me-2" />No products in this list yet
      </div>
    </RouterLink>
  </div>
</template>

<style scoped>
.savelist_item {
  padding: 18px 20px;
  border-radius: var(--bs-border-radius);
  transition: 0.2s;
}

.savelist_item:hover {
  box-shadow: 0 6px 20px rgba(34, 79, 52, 0.1);
}

.savelist_products {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 10px;
}

.savelist_product {
  width: 100%;
  aspect-ratio: 1;
  object-fit: cover;
  border: 1px solid color-mix(in srgb, var(--first-color) 20%, transparent);
  border-radius: 5px;
}

.savelist_more {
  display: flex;
  justify-content: center;
  align-items: center;
  background-color: var(--fifth-color);
  font-size: 18px;
}

.savelist_empty {
  grid-column: 1 / -1;
  padding: 20px;
  text-align: center;
  border: 1px dashed color-mix(in srgb, var(--first-color) 25%, transparent);
  border-radius: 5px;
}
</style>
