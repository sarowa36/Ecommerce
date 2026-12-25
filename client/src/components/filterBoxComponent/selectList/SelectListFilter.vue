<script setup>
import { VCheckbox } from 'vuetify/components'
import FilterBoxLayout from '../FilterBoxLayout.vue'
import { ref, watch } from 'vue'

const props = defineProps({
  title: { type: String, default: '' },
  items: { type: Array, default: () => [] },
  multiple: { type: Boolean, default: false },
  defaultValue: { type: [Number, Array], default: 0 }
})
defineEmits(['onSearch'])

const val = ref(props.multiple ? (Array.isArray(props.defaultValue) ? props.defaultValue : []) : (props.defaultValue ?? 0))

watch(
  () => props.defaultValue,
  (newVal) => {
    val.value = props.multiple ? (Array.isArray(newVal) ? newVal : []) : (newVal ?? 0)
  }
)
</script>

<template>
  <FilterBoxLayout>
    <span class="h5 theme_heading d-block mb-1">{{ title }}</span>
    <v-checkbox
      v-for="item in items"
      :key="item.value"
      v-model="val"
      :label="item.name"
      :value="item.value"
      color="primary"
      density="compact"
      hide-details
    />
    <div class="d-flex w-100 mt-2">
      <button type="button" class="btn btn-primary w-100" @click="$emit('onSearch', val ?? 0)">
        Apply
      </button>
    </div>
  </FilterBoxLayout>
</template>
