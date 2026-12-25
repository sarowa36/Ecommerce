<script setup lang="ts">
import { ref, watch } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { FilterBoxLayout } from '..'
import TextBox from '@/components/TextBox.vue'

const props = defineProps<{
  defaultValue?: string
}>()

const emit = defineEmits<{
  onSearch: [query: string]
}>()

const val = ref(props.defaultValue || '')

watch(
  () => props.defaultValue,
  (newVal) => {
    val.value = newVal || ''
  }
)
</script>

<template>
  <FilterBoxLayout>
    <div class="h5 theme_heading">Search</div>
    <div class="search_filter">
      <TextBox
        v-model="val"
        class="search_box"
        placeholder="Search"
        @pressEnter="emit('onSearch', val)"
      />
      <button type="button" class="btn btn-primary" @click="emit('onSearch', val)">
        <FontAwesomeIcon icon="magnifying-glass" />
      </button>
    </div>
  </FilterBoxLayout>
</template>

<style scoped>
.search_filter {
  display: flex;
  justify-content: space-between;
  align-items: center;
  max-width: 100%;
}

.search_box {
  width: 75%;
}

.search_filter > button {
  width: 20%;
}
</style>
