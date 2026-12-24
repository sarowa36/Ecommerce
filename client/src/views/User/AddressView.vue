<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { DashboardLayout } from '@/components/dashboard'
import { AddressItemComponent, AddressItemValue } from '@/components/addressItemComponent'
import { addressService } from '@/services'
import { useCitiesAndDistrictsStore } from '@/stores/CitiesAndDistrictsStore'
import { useUiStore } from '@/stores/uiStore'

const citiesStore = useCitiesAndDistrictsStore()
const uiStore = useUiStore()
const values = ref<AddressItemValue[]>([])

const loadAddresses = async () => {
  await citiesStore.ensureLoaded()
  const response = await addressService.getList()
  if (response.isSuccess && Array.isArray(response.data)) {
    values.value = response.data.map((el) => new AddressItemValue(el as any))
  }
}

const createAddress = () => {
  if (!values.value.some((item) => !item.id)) {
    values.value.unshift(new AddressItemValue(null))
  }
}

const onAddressDeleted = (index: number) => {
  values.value.splice(index, 1)
}

onMounted(loadAddresses)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="theme_heading mb-1">My Addresses</h2>
          <p class="text-muted mb-0">Manage your saved delivery addresses.</p>
        </div>
        <button type="button" class="btn btn-outline-primary" @click="createAddress">
          Create Address <FontAwesomeIcon class="ms-1" icon="plus" />
        </button>
      </div>

      <div v-if="values.length === 0 && !uiStore.isLoading" class="theme_border bg-white p-5 text-center text-muted">
        You haven't added any delivery addresses yet.
      </div>

      <AddressItemComponent
        v-for="(item, index) in values"
        :key="item.id ?? `new-${index}`"
        v-model="values[index]"
        @deleted="onAddressDeleted(index)"
      />
    </div>
  </DashboardLayout>
</template>
