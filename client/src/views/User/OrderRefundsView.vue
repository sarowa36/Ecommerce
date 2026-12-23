<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { UserRefundComponent, OrderRefundValue } from '@/components/refundComponent'
import { DashboardLayout } from '@/components/dashboard'
import { orderRefundService } from '@/services'
import { useUiStore } from '@/stores/uiStore'

const uiStore = useUiStore()
const values = ref<OrderRefundValue[]>([])

const loadValues = async () => {
  const response = await orderRefundService.getUserRefunds()
  if (response.isSuccess && Array.isArray(response.data)) {
    values.value = response.data.map((item: any) => new OrderRefundValue(item))
  }
}

onMounted(loadValues)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="text_theme mb-1">My Order Refunds</h2>
      <p class="text-muted mb-4">Track status and return shipping details for your refund requests.</p>

      <div v-if="values.length === 0 && !uiStore.isLoading" class="theme_border bg-white p-5 text-center text-muted">
        You have no refund requests yet.
      </div>

      <div v-else class="row">
        <UserRefundComponent
          v-for="(item, key) in values"
          :key="item.id || key"
          v-model="values[key]"
        />
      </div>
    </div>
  </DashboardLayout>
</template>
