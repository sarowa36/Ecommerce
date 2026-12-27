<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VPagination } from 'vuetify/components'
import { DashboardLayout } from '@/components/dashboard/'
import { OrderValue, UserOrderComponent } from '@/components/orderComponent'
import { orderService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'

const maxCount = 20
const route = useRoute()
const uiStore = useUiStore()

const orders = ref<OrderValue[]>([])
const page = ref(1)
const totalPage = ref(0)

const completedOrderId = computed(() => {
  const raw = route.query.CurrentOrder
  return raw ? Number(raw) : null
})

const loadOrders = async () => {
  const res = await orderService.getUserOrders((page.value - 1) * maxCount, maxCount)
  if (res.isSuccess && res.data && Array.isArray(res.data.values)) {
    orders.value = res.data.values.map((item) => new OrderValue(item as any))
    totalPage.value = Math.ceil((res.data.count || 0) / maxCount)
  } else {
    orders.value = []
    totalPage.value = 0
  }
}

const paginationChange = async (newPage: number) => {
  page.value = newPage
  await loadOrders()
}

onMounted(loadOrders)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="theme_heading mb-1">My Orders</h2>
      <p class="text-muted mb-4">Track your orders, shipping codes, and delivery status.</p>

      <div v-if="completedOrderId" class="theme_notice mb-4">
        <FontAwesomeIcon icon="check-circle" class="me-2" />
        Thank you! Order <strong>#{{ completedOrderId }}</strong> has been received and is awaiting confirmation.
      </div>

      <div v-if="orders.length === 0 && !uiStore.isLoading" class="theme_card p-5 text-center">
        <FontAwesomeIcon icon="box" class="fs-1 text_theme mb-3" />
        <h5 class="theme_heading">No orders yet</h5>
        <p class="text-muted mb-3">Once you place an order, you can track its progress here.</p>
        <RouterLink :to="{ name: router_names.shop }" class="btn btn-primary">Start Shopping</RouterLink>
      </div>

      <div v-else class="row">
        <UserOrderComponent
          v-for="(_, idx) in orders"
          :key="orders[idx].id"
          v-model="orders[idx]"
        />
        <div v-if="totalPage > 1" class="col-12 mt-2">
          <v-pagination
            v-model="page"
            :length="totalPage"
            :total-visible="5"
            @update:modelValue="paginationChange"
          />
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>
