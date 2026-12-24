<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VSelect, VDialog, VCard, VCardText, VCardActions, VSpacer, VBtn } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import TextBox from '@/components/TextBox.vue'
import { AddressItemValue } from './'
import { useCitiesAndDistrictsStore } from '@/stores/CitiesAndDistrictsStore'
import { useUiStore } from '@/stores/uiStore'
import { addressService } from '@/services'
import type { ApiErrorMap } from '@/types'

const props = defineProps<{
  modelValue: AddressItemValue
}>()

const emit = defineEmits<{
  'update:modelValue': [value: AddressItemValue]
  deleted: [id: number | null]
}>()

const toast = useToast()
const uiStore = useUiStore()
const citiesAndDistricts = useCitiesAndDistrictsStore()

const isExpanded = ref(false)
const showDeleteDialog = ref(false)
const errors = ref<ApiErrorMap>({})

const value = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const show = computed({
  get: () => isExpanded.value || !value.value.id,
  set: (val) => {
    isExpanded.value = val
  }
})

const districts = computed(() => {
  if (!value.value.cityId) return []
  return citiesAndDistricts.getCity(value.value.cityId)?.districts ?? []
})

const cityUpdate = (val: number | null) => {
  value.value.districtId = null
  value.value.cityId = val
}

const save = async () => {
  errors.value = {}
  const payload = {
    id: value.value.id ?? 0,
    name: value.value.name,
    cityId: value.value.cityId ?? 0,
    districtId: value.value.districtId ?? 0,
    zip: value.value.zip,
    detail: value.value.detail
  }

  const response =
    value.value.id != null
      ? await addressService.update(payload)
      : await addressService.create(payload)

  if (response.isSuccess) {
    if (value.value.id == null && response.data?.id) {
      value.value.id = response.data.id
    }
    isExpanded.value = false
    toast.success('Address saved successfully.')
  } else {
    errors.value = response.data || {}
  }
}

const confirmDelete = async () => {
  if (value.value.id == null) {
    showDeleteDialog.value = false
    emit('deleted', null)
    return
  }

  const response = await addressService.remove(value.value.id)
  if (response.isSuccess) {
    showDeleteDialog.value = false
    toast.success('Address deleted.')
    emit('deleted', value.value.id)
  }
}

onMounted(() => {
  citiesAndDistricts.ensureLoaded()
})
</script>

<template>
  <div :class="{ address_outer: true, active: show }">
    <div class="address_mini" @click="show = !show">
      <div class="address_mini_amount text_theme fw-medium">
        {{ value.name || 'New Address' }}
      </div>
      <div class="d-flex align-items-center gap-2">
        <button
          v-if="value.id"
          type="button"
          class="btn btn-outline-danger btn-sm"
          title="Delete address"
          @click.stop="showDeleteDialog = true"
        >
          <FontAwesomeIcon icon="trash" />
        </button>
        <div class="address_mini_toggle_icon">
          <FontAwesomeIcon :icon="show ? 'chevron-up' : 'chevron-down'" />
        </div>
      </div>
    </div>

    <Transition name="nested">
      <div v-if="show" class="row px-3 pb-3">
        <TextBox v-model="value.name" placeholder="Address Name" :errorMessage="errors.name" />
        <v-select
          v-model="value.cityId"
          label="Select City"
          :items="citiesAndDistricts.values"
          item-title="name"
          item-value="id"
          :error-messages="errors.cityId"
          @update:modelValue="cityUpdate"
        />
        <v-select
          v-model="value.districtId"
          label="Select District"
          :items="districts"
          item-title="name"
          item-value="id"
          :disabled="value.cityId == null"
          :error-messages="errors.districtId"
        />
        <TextBox v-model="value.zip" placeholder="Address Zip (5 digits)" :errorMessage="errors.zip" />
        <TextBox v-model="value.detail" placeholder="Address Detail" :errorMessage="errors.detail" />
        <div class="d-flex justify-content-end gap-2 pt-2">
          <button
            v-if="!value.id"
            type="button"
            class="btn btn-outline-secondary"
            @click="$emit('deleted', null)"
          >
            Cancel
          </button>
          <button
            v-else
            type="button"
            class="btn btn-outline-danger"
            @click="showDeleteDialog = true"
          >
            Delete
          </button>
          <button type="button" class="btn btn-primary px-4" :disabled="uiStore.isLoading" @click="save">
            Save
          </button>
        </div>
      </div>
    </Transition>
  </div>

  <v-dialog v-model="showDeleteDialog" max-width="440" width="95%">
    <v-card title="Delete Address">
      <v-card-text>
        Are you sure you want to delete <strong>{{ value.name }}</strong>?
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showDeleteDialog = false" />
        <v-btn text="Delete" color="error" :loading="uiStore.isLoading" @click="confirmDelete" />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped>
.address_outer {
  border: 1px solid color-mix(in srgb, var(--first-color) 25%, transparent);
  width: 99%;
  margin: 0 auto 20px;
  transition: 0.3s;
  background: white;
  border-radius: var(--bs-border-radius);
}

.address_mini {
  display: flex;
  justify-content: space-between;
  padding: 15px;
  align-items: center;
  border-radius: 10px;
  font-size: 15px;
  flex-wrap: wrap;
  cursor: pointer;
}

.address_mini_toggle_icon > svg {
  background-color: #f5f5f5;
  padding: 10px;
  border-radius: 50%;
}

.address_outer.active {
  box-shadow: 0 8px 32px rgba(72, 72, 72, 0.16);
  border-color: transparent;
}
</style>
