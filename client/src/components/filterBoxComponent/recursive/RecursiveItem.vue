<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { RecursiveItemValue } from './RecursiveItemValue'

defineOptions({
  name: 'RecursiveItem'
})

const modelValue = defineModel<RecursiveItemValue>({ required: true })

const props = withDefaults(
  defineProps<{
    activeCategoryId?: number
  }>(),
  {
    activeCategoryId: 0
  }
)

const hasChildren = computed(
  () => Array.isArray(modelValue.value.childrens) && modelValue.value.childrens.length > 0
)

const isActive = computed(() => props.activeCategoryId > 0 && modelValue.value.id === props.activeCategoryId)

const containsActive = (items: RecursiveItemValue[], targetId: number): boolean => {
  if (!targetId || !Array.isArray(items)) return false
  return items.some((child) => child.id === targetId || containsActive(child.childrens, targetId))
}

const hasActiveChild = computed(
  () => !isActive.value && hasChildren.value && containsActive(modelValue.value.childrens, props.activeCategoryId)
)

const toggleChildren = () => {
  modelValue.value.showChildrens = !modelValue.value.showChildrens
}
</script>

<template>
  <li class="cat_node">
    <div
      :class="[
        'cat_item_row',
        {
          active: isActive,
          ancestor_active: hasActiveChild
        }
      ]"
    >
      <RouterLink :to="modelValue.link" class="cat_item_link">
        <span class="cat_item_dot"></span>
        <span class="cat_item_label">{{ modelValue.name }}</span>
      </RouterLink>
      <button
        v-if="hasChildren"
        type="button"
        class="cat_expand_btn"
        :aria-expanded="modelValue.showChildrens"
        :title="modelValue.showChildrens ? 'Collapse subcategories' : 'Expand subcategories'"
        @click.stop="toggleChildren"
      >
        <FontAwesomeIcon
          icon="chevron-down"
          :class="['cat_chevron', { rotated: modelValue.showChildrens }]"
        />
      </button>
    </div>

    <ul v-if="hasChildren && modelValue.showChildrens" class="cat_children_list">
      <RecursiveItem
        v-for="(child, index) in modelValue.childrens"
        :key="child.id"
        v-model="modelValue.childrens[index]"
        :active-category-id="activeCategoryId"
      />
    </ul>
  </li>
</template>

<style scoped>
.cat_node {
  list-style: none;
  margin: 0;
  padding: 0;
}

.cat_item_row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 4px;
  border-radius: var(--bs-border-radius);
  border-left: 3px solid transparent;
  transition: background-color 0.18s ease, border-color 0.18s ease;
}

.cat_item_row:hover {
  background-color: rgba(34, 79, 52, 0.06);
}

.cat_item_row.active {
  background-color: color-mix(in srgb, var(--fifth-color) 55%, transparent);
  border-left-color: var(--first-color);
}

.cat_item_row.ancestor_active .cat_item_link {
  color: var(--first-color);
  font-weight: 600;
}

.cat_item_link {
  flex: 1 1 auto;
  min-width: 0;
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 7px 10px;
  color: #495057;
  font-size: 14px;
  line-height: 1.35;
  text-decoration: none;
  transition: color 0.18s ease;
}

.cat_item_row:hover .cat_item_link {
  color: var(--first-color);
}

.cat_item_row.active .cat_item_link {
  color: var(--first-color);
  font-weight: 600;
}

.cat_item_dot {
  width: 5px;
  height: 5px;
  border-radius: 50%;
  background-color: color-mix(in srgb, var(--first-color) 40%, transparent);
  flex-shrink: 0;
  transition: transform 0.18s ease, background-color 0.18s ease;
}

.cat_item_row.active .cat_item_dot,
.cat_item_row.ancestor_active .cat_item_dot {
  background-color: var(--first-color);
  transform: scale(1.25);
}

.cat_item_label {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.cat_expand_btn {
  flex-shrink: 0;
  width: 28px;
  height: 28px;
  margin-right: 4px;
  border: none;
  border-radius: 3px;
  background: transparent;
  color: #6c757d;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: background-color 0.18s ease, color 0.18s ease;
}

.cat_expand_btn:hover {
  background-color: rgba(34, 79, 52, 0.12);
  color: var(--first-color);
}

.cat_chevron {
  font-size: 11px;
  transition: transform 0.22s ease;
}

.cat_chevron.rotated {
  transform: rotate(180deg);
}

.cat_children_list {
  list-style: none;
  margin: 2px 0 4px 15px;
  padding: 0 0 0 9px;
  border-left: 1.5px solid color-mix(in srgb, var(--first-color) 22%, transparent);
  display: flex;
  flex-direction: column;
  gap: 2px;
}
</style>
