<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { VPagination } from 'vuetify/components'
import { DashboardLayout } from '@/components/dashboard'
import {
  AdminOrderComponent,
  OrderStatus,
  OrderStatusDescriber,
  OrderValue
} from '@/components/orderComponent'
import {
  FilterValueArray,
  FilterComponent,
  FilterTypeEnum,
  FilterValue
} from '@/components/filterComponent'
import { enumToKeyArray } from '@/helpers/'
import { orderService } from '@/services'
import { useUiStore } from '@/stores/uiStore'

const maxCount = 20
const uiStore = useUiStore()

const orders = ref<OrderValue[]>([])
const filterValues = ref(new FilterValueArray())
const page = ref(1)
const totalPage = ref(0)

const getSelectedStatus = (): number | null => {
  const selected = filterValues.value.GetSelectedValues()[0]
  return selected && selected.value !== undefined ? selected.value : null
}

const loadOrders = async () => {
  const status = getSelectedStatus()
  const response = await orderService.getAdminOrders(status, (page.value - 1) * maxCount, maxCount)
  if (response.isSuccess && response.data && Array.isArray(response.data.values)) {
    orders.value = response.data.values.map((el) => new OrderValue(el as any))
    totalPage.value = Math.ceil((response.data.count || 0) / maxCount)
  } else {
    orders.value = []
    totalPage.value = 0
  }
}

const onApplyFilter = async () => {
  page.value = 1
  await loadOrders()
}

const onClearFilter = async () => {
  filterValues.value.forEach((f, idx) => {
    f.selected = idx === 0
  })
  page.value = 1
  await loadOrders()
}

const paginationChange = async (newPage: number) => {
  page.value = newPage
  await loadOrders()
}

onMounted(async () => {
  filterValues.value.push(new FilterValue({ selected: true, text: 'All Statuses', value: null }))
  enumToKeyArray(OrderStatus).forEach((key) => {
    if (typeof key === 'number') {
      filterValues.value.push(new FilterValue({ value: key, text: OrderStatusDescriber(key) }))
    }
  })
  await loadOrders()
})
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="theme_heading mb-1">Manage Orders</h2>
          <p class="text-muted mb-0">Approve, ship, deliver, or cancel customer orders.</p>
        </div>
        <FilterComponent
          v-model="filterValues"
          describeText="Filter by Status"
          :filterType="FilterTypeEnum.checkboxListOnlyOneSelectable"
          icon="filter"
          @applyEvent="onApplyFilter"
          @clearEvent="onClearFilter"
        />
      </div>

      <div v-if="orders.length === 0 && !uiStore.isLoading" class="theme_card p-5 text-center text-muted">
        No orders match the selected status filter.
      </div>

      <template v-else>
        <AdminOrderComponent
          v-for="(_, index) in orders"
          :key="orders[index].id"
          v-model="orders[index]"
        />
        <div v-if="totalPage > 1" class="mt-2">
          <v-pagination
            v-model="page"
            :length="totalPage"
            :total-visible="5"
            @update:modelValue="paginationChange"
          />
        </div>
      </template>
    </div>
  </DashboardLayout>
</template>
