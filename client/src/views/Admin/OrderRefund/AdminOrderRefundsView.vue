<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { AdminRefundComponent, OrderRefundValue } from '@/components/refundComponent'
import { DashboardLayout } from '@/components/dashboard'
import { orderRefundService } from '@/services'
import { useUiStore } from '@/stores/uiStore'

const uiStore = useUiStore()
const values = ref<OrderRefundValue[]>([])

const loadValues = async () => {
  const response = await orderRefundService.getAdminRefunds()
  if (response.isSuccess && Array.isArray(response.data)) {
    values.value = response.data.map((element: any) => new OrderRefundValue(element))
  }
}

onMounted(loadValues)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="text_theme mb-1">Order Refunds</h2>
      <p class="text-muted mb-4">Review, approve, or reject customer return requests.</p>

      <div v-if="values.length === 0 && !uiStore.isLoading" class="theme_border bg-white p-5 text-center text-muted">
        No refund requests found.
      </div>

      <div v-else class="row">
        <AdminRefundComponent
          v-for="(item, index) in values"
          :key="item.id || index"
          v-model="values[index]"
          class="col-12"
        />
      </div>
    </div>
  </DashboardLayout>
</template>
