<script setup lang="ts">
import { watch } from 'vue'
import { RouterLink, type RouteLocationRaw } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { FilterBoxLayout } from '../'
import { RecursiveItemValue } from './RecursiveItemValue'
import RecursiveItem from './RecursiveItem.vue'

const modelValue = defineModel<RecursiveItemValue[]>({ required: true })

const props = withDefaults(
  defineProps<{
    title?: string
    activeCategoryId?: number
    allCategoriesLink?: RouteLocationRaw
  }>(),
  {
    title: 'Categories',
    activeCategoryId: 0,
    allCategoriesLink: () => ({ path: '/Shop' })
  }
)

const expandAncestors = (items: RecursiveItemValue[], targetId: number): boolean => {
  if (!targetId || !Array.isArray(items)) return false
  let foundInLevel = false
  for (const item of items) {
    const childHasTarget = item.childrens?.length ? expandAncestors(item.childrens, targetId) : false
    if (childHasTarget) {
      item.showChildrens = true
      foundInLevel = true
    }
    if (item.id === targetId) {
      foundInLevel = true
    }
  }
  return foundInLevel
}

watch(
  () => [props.activeCategoryId, modelValue.value.length] as const,
  ([activeId]) => {
    if (activeId && modelValue.value.length > 0) {
      expandAncestors(modelValue.value, activeId)
    }
  },
  { immediate: true }
)
</script>

<template>
  <FilterBoxLayout>
    <div class="d-flex justify-content-between align-items-center mb-2">
      <div class="h5 theme_heading mb-0">{{ title }}</div>
      <RouterLink
        v-if="activeCategoryId > 0"
        :to="allCategoriesLink"
        class="cat_reset_link small"
      >
        Reset
      </RouterLink>
    </div>

    <div class="cat_tree_scroll">
      <RouterLink
        :to="allCategoriesLink"
        :class="['cat_all_link', { active: !activeCategoryId }]"
      >
        <span class="d-inline-flex align-items-center gap-2">
          <FontAwesomeIcon icon="border-all" class="cat_all_icon" />
          <span>All Categories</span>
        </span>
      </RouterLink>

      <div v-if="modelValue.length === 0" class="small text-muted py-2 px-2">
        No categories available.
      </div>

      <ul v-else class="cat_root_list">
        <RecursiveItem
          v-for="(item, index) in modelValue"
          :key="item.id"
          v-model="modelValue[index]"
          :active-category-id="activeCategoryId"
        />
      </ul>
    </div>
  </FilterBoxLayout>
</template>

<style scoped>
.cat_reset_link {
  color: var(--second-color);
  font-weight: 500;
  text-decoration: none;
}

.cat_reset_link:hover {
  text-decoration: underline;
}

.cat_tree_scroll {
  max-height: 320px;
  overflow-y: auto;
  padding-right: 2px;
  scrollbar-width: thin;
  scrollbar-color: color-mix(in srgb, var(--first-color) 35%, transparent) transparent;
}

.cat_tree_scroll::-webkit-scrollbar {
  width: 5px;
}

.cat_tree_scroll::-webkit-scrollbar-thumb {
  background-color: color-mix(in srgb, var(--first-color) 35%, transparent);
  border-radius: 4px;
}

.cat_all_link {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 8px 10px;
  margin-bottom: 4px;
  border-radius: var(--bs-border-radius);
  border-left: 3px solid transparent;
  color: var(--third-color);
  font-size: 14px;
  font-weight: 500;
  text-decoration: none;
  transition: background-color 0.18s ease, color 0.18s ease;
}

.cat_all_link:hover {
  background-color: rgba(34, 79, 52, 0.06);
  color: var(--first-color);
}

.cat_all_link.active {
  background-color: color-mix(in srgb, var(--fifth-color) 55%, transparent);
  border-left-color: var(--first-color);
  color: var(--first-color);
  font-weight: 600;
}

.cat_all_icon {
  font-size: 12px;
  opacity: 0.8;
}

.cat_root_list {
  list-style: none;
  margin: 0;
  padding: 0;
  display: flex;
  flex-direction: column;
  gap: 2px;
}
</style>
