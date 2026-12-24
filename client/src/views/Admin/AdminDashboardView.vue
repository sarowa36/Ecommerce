<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { DashboardLayout } from '@/components/dashboard'
import { OrderStatus, OrderStatusDescriber } from '@/components/orderComponent'
import { categoryService, contactService, orderService, productService, questionService } from '@/services'
import { router_names } from '@/router'
import type { OrderDto } from '@/types'

const stats = ref({
  totalProducts: 0,
  totalCategories: 0,
  totalOrders: 0,
  waitingOrders: 0,
  unansweredQuestions: 0,
  unreadMessages: 0
})

const recentOrders = ref<OrderDto[]>([])

onMounted(async () => {
  const [productsRes, categoriesRes, ordersRes, waitingRes, questionsRes, messagesRes] = await Promise.all([
    productService.getAdminList({ page: 1, itemsPerPage: 1 }),
    categoryService.getAdminList(),
    orderService.getAdminOrders(null, 0),
    orderService.getAdminOrders(OrderStatus.WaitingApprove, 0),
    questionService.getAdminList(true),
    contactService.getAdminList()
  ])

  if (productsRes.isSuccess) stats.value.totalProducts = productsRes.data.totalCount ?? 0
  if (categoriesRes.isSuccess) stats.value.totalCategories = categoriesRes.data.length ?? 0
  if (ordersRes.isSuccess) {
    stats.value.totalOrders = ordersRes.data.count ?? 0
    recentOrders.value = (ordersRes.data.values ?? []).slice(0, 5)
  }
  if (waitingRes.isSuccess) stats.value.waitingOrders = waitingRes.data.values?.length ?? 0
  if (questionsRes.isSuccess) stats.value.unansweredQuestions = questionsRes.data?.length ?? 0
  if (messagesRes.isSuccess) stats.value.unreadMessages = (messagesRes.data ?? []).filter((m) => !m.isRead).length
})
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="theme_heading mb-1">Admin Dashboard</h2>
          <p class="text-muted mb-0">Store overview and quick management shortcuts.</p>
        </div>
        <div class="d-flex gap-2 flex-wrap">
          <RouterLink :to="{ name: router_names.admin_product_create }" class="btn btn-primary btn-sm px-3">
            <FontAwesomeIcon icon="plus" class="me-1" />New Product
          </RouterLink>
          <RouterLink :to="{ name: router_names.admin_category_create }" class="btn btn-outline-primary btn-sm px-3">
            <FontAwesomeIcon icon="plus" class="me-1" />New Category
          </RouterLink>
        </div>
      </div>

      <div class="row g-3 mb-4">
        <div class="col-sm-6 col-xl-3">
          <RouterLink :to="{ name: router_names.admin_product_list }" class="admin_stat theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Products</span>
              <FontAwesomeIcon icon="box" class="text_theme" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.totalProducts }}</div>
          </RouterLink>
        </div>
        <div class="col-sm-6 col-xl-3">
          <RouterLink :to="{ name: router_names.admin_category_list }" class="admin_stat theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Categories</span>
              <FontAwesomeIcon icon="list" class="text_theme" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.totalCategories }}</div>
          </RouterLink>
        </div>
        <div class="col-sm-6 col-xl-3">
          <RouterLink :to="{ name: router_names.admin_order_list }" class="admin_stat theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Total Orders</span>
              <FontAwesomeIcon icon="bag-shopping" class="text_theme" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.totalOrders }}</div>
          </RouterLink>
        </div>
        <div class="col-sm-6 col-xl-3">
          <RouterLink :to="{ name: router_names.admin_order_list }" class="admin_stat theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Pending Approval</span>
              <FontAwesomeIcon icon="clock" style="color: var(--warning-color)" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.waitingOrders }}</div>
          </RouterLink>
        </div>
        <div class="col-sm-6 col-xl-6">
          <RouterLink :to="{ name: router_names.admin_question_list }" class="admin_stat theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Unanswered Questions</span>
              <FontAwesomeIcon icon="circle-question" class="text_theme" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.unansweredQuestions }}</div>
          </RouterLink>
        </div>
        <div class="col-sm-6 col-xl-6">
          <RouterLink :to="{ name: router_names.admin_contact_list }" class="admin_stat theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Unread Contact Messages</span>
              <FontAwesomeIcon icon="envelope" class="text_theme" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.unreadMessages }}</div>
          </RouterLink>
        </div>
      </div>

      <div class="theme_card p-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
          <h5 class="theme_heading mb-0">Recent Orders</h5>
          <RouterLink :to="{ name: router_names.admin_order_list }" class="small">View all</RouterLink>
        </div>
        <div v-if="recentOrders.length === 0" class="text-muted py-3">No orders found yet.</div>
        <div v-else class="table-responsive">
          <table class="table table-hover align-middle mb-0">
            <thead>
              <tr>
                <th>Order #</th>
                <th>Recipient</th>
                <th>Status</th>
                <th class="text-end">Total</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="order in recentOrders" :key="order.id">
                <td class="fw-medium text_theme">#{{ order.id }}</td>
                <td>{{ order.targetName || '-' }}</td>
                <td>
                  <span class="theme_badge">
                    {{ OrderStatusDescriber(order.orderStatus) }}
                  </span>
                </td>
                <td class="text-end fw-medium">${{ order.paidPrice }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<style scoped>
.admin_stat {
  background: var(--white-color);
  border-radius: var(--bs-border-radius);
  border-top: 3px solid var(--first-color);
  transition: 0.2s;
}

.admin_stat:hover {
  box-shadow: 0 6px 20px rgba(34, 79, 52, 0.12);
  transform: translateY(-2px);
}
</style>
