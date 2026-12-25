<script setup>
import { FilterValueArray, FilterTypeEnum } from './'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { Guid } from 'guid-typescript'
import Slider from '@vueform/slider'
</script>

<template>
  <div :id="filterId" class="filter position-relative" v-on-click-outside-handler="() => (show = false)">
    <button type="button" :class="['btn', { active }]" @click="toggleFilter">
      <FontAwesomeIcon :icon="icon" />
      <span>{{ describeText }}</span>
    </button>
    <div v-if="show" class="filter_dropdown smooth_shadow">
      <div class="filter_dropdown_body">
        <h5 class="filter_title theme_heading">{{ describeText }}</h5>
        <input
          v-if="filterType != FilterTypeEnum.priceRange && showSearchInput"
          v-model="searchQuery"
          type="text"
          placeholder="Search..."
          class="form-control mb-2"
        />
        <ul v-if="filterType != FilterTypeEnum.priceRange">
          <li v-for="(item, idx) in filteredItems" :key="idx" class="py-1">
            <label class="d-flex align-items-center gap-2 cursor_pointer mb-0">
              <input
                v-model="item.selected"
                type="checkbox"
                class="form-check-input m-0"
                @change="checkboxChanged($event, item)"
              />
              <span>{{ item.text }}</span>
            </label>
          </li>
        </ul>
        <Slider
          v-if="filterType == FilterTypeEnum.priceRange"
          v-model="priceRangeValue"
          :min="minValue"
          :max="maxValue"
          class="mt-5 me-2 ms-2"
        />
      </div>
      <div class="filter_dropdown_footer">
        <button type="button" class="btn btn-outline-secondary btn-sm px-3" @click="clearEvent">Clear</button>
        <button type="button" class="btn btn-primary btn-sm px-3" @click="applyEvent">Apply</button>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    describeText: { type: String, default: '' },
    icon: { type: String, default: 'filter' },
    showSearchInput: { type: Boolean, default: true },
    modelValue: { type: Array, default: () => new FilterValueArray() },
    filterType: { type: Number, default: 0 }
  },
  emits: ['update:modelValue', 'applyEvent', 'clearEvent'],
  data: () => ({
    show: false,
    searchQuery: '',
    filterId: Guid.create().toString().replace(/[0-9]/gm, ''),
    minValue: 0,
    maxValue: 0
  }),
  computed: {
    value: {
      get() {
        return this.modelValue
      },
      set(val) {
        this.$emit('update:modelValue', val)
      }
    },
    active() {
      return Array.isArray(this.value) && this.value.some((x) => x.selected && x.value != null)
    },
    filteredItems() {
      if (!this.searchQuery.trim()) return this.value
      const q = this.searchQuery.trim().toLowerCase()
      return this.value.filter((item) => (item.text || '').toLowerCase().includes(q))
    },
    priceRangeValue: {
      get() {
        return [this.modelValue[0]?.value ?? 0, this.modelValue[1]?.value ?? 0]
      },
      set(val) {
        if (this.value[0]) this.value[0].value = val[0]
        if (this.value[1]) this.value[1].value = val[1]
      }
    }
  },
  mounted() {
    if (this.filterType == FilterTypeEnum.priceRange) {
      this.minValue = this.priceRangeValue[0]
      this.maxValue = this.priceRangeValue[1]
    }
  },
  methods: {
    toggleFilter() {
      this.show = !this.show
    },
    applyEvent() {
      this.show = false
      this.$emit('applyEvent')
    },
    clearEvent() {
      if (this.filterType != FilterTypeEnum.priceRange && Array.isArray(this.value)) {
        this.value.forEach((x, idx) => {
          x.selected = this.filterType == FilterTypeEnum.checkboxListOnlyOneSelectable ? idx === 0 : false
        })
      }
      this.searchQuery = ''
      this.show = false
      this.$emit('clearEvent')
    },
    checkboxChanged(_, item) {
      if (this.filterType == FilterTypeEnum.checkboxListOnlyOneSelectable) {
        this.value.forEach((x) => {
          if (x !== item) x.selected = false
        })
        if (!this.value.some((x) => x.selected) && this.value.length > 0) {
          this.value[0].selected = true
        }
      }
    }
  }
}
</script>

<style scoped>
.filter > button {
  display: flex;
  gap: 10px;
  align-items: center;
  color: var(--first-color);
  border: 1px solid var(--first-color);
  background: white;
}

.filter > button:where(:hover, .active) {
  background-color: var(--fifth-color);
}

.filter_dropdown {
  border-radius: var(--bs-border-radius);
  border: 1px solid color-mix(in srgb, var(--first-color) 25%, transparent);
  width: 340px;
  max-width: calc(100vw - 32px);
  margin-top: 8px;
  position: absolute;
  z-index: 60;
  background-color: white;
}

.filter_dropdown_body {
  padding: 16px 18px;
}

.filter_dropdown_body ul {
  list-style-type: none;
  padding: 0;
  margin: 0;
  max-height: 180px;
  overflow-y: auto;
}

.filter_dropdown_footer {
  background: #f5f5f5;
  border-top: 1px solid color-mix(in srgb, var(--first-color) 15%, transparent);
  display: flex;
  padding: 12px 18px;
  justify-content: space-between;
}

@media (max-width: 768px) {
  .filter > .btn {
    width: 100%;
    justify-content: center;
  }

  .filter_dropdown {
    width: 100%;
  }
}
</style>
