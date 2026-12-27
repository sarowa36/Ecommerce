<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { VPagination } from 'vuetify/components'
import { AdminRefundComponent, OrderRefundValue } from '@/components/refundComponent'
import { DashboardLayout } from '@/components/dashboard'
import { orderRefundService } from '@/services'
import { useUiStore } from '@/stores/uiStore'

const pageSize = 20
const uiStore = useUiStore()
const values = ref<OrderRefundValue[]>([])
const page = ref(1)
const totalPage = ref(0)

const loadValues = async () => {
  const response = await orderRefundService.getAdminRefunds(page.value, pageSize)
  if (response.isSuccess && response.data && Array.isArray(response.data.values)) {
    values.value = response.data.values.map((element: any) => new OrderRefundValue(element))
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
      <h2 class="theme_heading mb-1">Order Refunds</h2>
      <p class="text-muted mb-4">Review, approve, or reject customer return requests.</p>

      <div v-if="values.length === 0 && !uiStore.isLoading" class="theme_card p-5 text-center text-muted">
        No refund requests found.
      </div>

      <div v-else class="row">
        <AdminRefundComponent
          v-for="(item, index) in values"
          :key="item.id || index"
          v-model="values[index]"
          class="col-12"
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
