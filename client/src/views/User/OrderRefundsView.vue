<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { VPagination } from 'vuetify/components'
import { UserRefundComponent, OrderRefundValue } from '@/components/refundComponent'
import { DashboardLayout } from '@/components/dashboard'
import { orderRefundService } from '@/services'
import { useUiStore } from '@/stores/uiStore'

const pageSize = 20
const uiStore = useUiStore()
const values = ref<OrderRefundValue[]>([])
const page = ref(1)
const totalPage = ref(0)

const loadValues = async () => {
  const response = await orderRefundService.getUserRefunds(page.value, pageSize)
  if (response.isSuccess && response.data && Array.isArray(response.data.values)) {
    values.value = response.data.values.map((item: any) => new OrderRefundValue(item))
    totalPage.value = Math.ceil((response.data.count || 0) / pageSize)
  } else {
    values.value = []
    totalPage.value = 0
  }
}

const paginationChange = async (newPage: number) => {
  page.value = newPage
  await loadValues()
}

onMounted(loadValues)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="theme_heading mb-1">My Order Refunds</h2>
      <p class="text-muted mb-4">Track status and return shipping details for your refund requests.</p>

      <div v-if="values.length === 0 && !uiStore.isLoading" class="theme_card p-5 text-center text-muted">
        You have no refund requests yet.
      </div>

      <div v-else class="row">
        <UserRefundComponent
          v-for="(item, key) in values"
          :key="item.id || key"
          v-model="values[key]"
        />
        <div v-if="totalPage > 1" class="col-12 mt-2">
          <v-pagination
            v-model="page"
            :length="totalPage"
            :total-visible="5"
            density="comfortable"
            @update:modelValue="paginationChange"
          />
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>
