<script setup lang="ts">
import { ref, watch } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { FilterBoxLayout } from '..'
import TextBox from '@/components/TextBox.vue'

const props = defineProps<{
  defaultMin?: number
  defaultMax?: number
}>()

const emit = defineEmits<{
  onSearch: [min: string | number, max: string | number]
}>()

const minVal = ref<string | number>(
  props.defaultMin != null && !Number.isNaN(props.defaultMin) ? props.defaultMin : ''
)
const maxVal = ref<string | number>(
  props.defaultMax != null && !Number.isNaN(props.defaultMax) ? props.defaultMax : ''
)

watch(
  () => props.defaultMin,
  (newVal) => {
    minVal.value = newVal != null && !Number.isNaN(newVal) ? newVal : ''
  }
)

watch(
  () => props.defaultMax,
  (newVal) => {
    maxVal.value = newVal != null && !Number.isNaN(newVal) ? newVal : ''
  }
)

const triggerSearch = () => {
  emit('onSearch', minVal.value, maxVal.value)
}
</script>

<template>
  <FilterBoxLayout>
    <div class="h5 theme_heading mb-2">Price Range</div>
    <div class="price_filter">
      <TextBox
        v-model="minVal"
        class="price_filter_field font-sm"
        placeholder="Min. price"
        type="number"
        @pressEnter="triggerSearch"
      />
      <TextBox
        v-model="maxVal"
        class="price_filter_field font-sm"
        placeholder="Max. price"
        type="number"
        @pressEnter="triggerSearch"
      />
      <button type="button" class="btn btn-primary" @click="triggerSearch">
        <FontAwesomeIcon icon="magnifying-glass" />
      </button>
    </div>
  </FilterBoxLayout>
</template>

<style scoped>
.price_filter {
  display: flex;
  align-items: center;
  justify-content: center;
}

.price_filter > *:not(:last-child) {
  padding-right: 10px;
}

.price_filter_field {
  width: 40%;
}

.price_filter > .btn {
  width: 20%;
}
</style>
