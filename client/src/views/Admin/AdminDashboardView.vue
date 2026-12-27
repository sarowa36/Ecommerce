<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { DashboardLayout } from '@/components/dashboard'
import { OrderStatus, OrderStatusDescriber } from '@/components/orderComponent'
import { categoryService, contactService, couponService, orderService, productService, questionService } from '@/services'
import { router_names } from '@/router'
import type { LowStockProductDto, OrderDto } from '@/types'

const stats = ref({
  totalProducts: 0,
  totalCategories: 0,
  totalOrders: 0,
  waitingOrders: 0,
  unansweredQuestions: 0,
  unreadMessages: 0,
  activeCoupons: 0
})

const recentOrders = ref<OrderDto[]>([])
const lowStockProducts = ref<LowStockProductDto[]>([])

onMounted(async () => {
  const [productsRes, lowStockRes, categoriesRes, ordersRes, waitingRes, questionsRes, messagesRes, couponsRes] =
    await Promise.all([
      productService.getAdminList({ page: 1, itemsPerPage: 1 }),
      productService.getLowStock(5, 8),
      categoryService.getAdminList(),
      orderService.getAdminOrders(null, 0, 5),
      orderService.getAdminOrders(OrderStatus.WaitingApprove, 0, 1),
      questionService.getAdminList(true, 1, 1),
      contactService.getAdminList(1, 1),
      couponService.getAdminList({ exhausted: false, page: 1, pageSize: 1 })
    ])

  if (productsRes.isSuccess) stats.value.totalProducts = productsRes.data.totalCount ?? 0
  if (lowStockRes.isSuccess && Array.isArray(lowStockRes.data)) lowStockProducts.value = lowStockRes.data
  if (categoriesRes.isSuccess) stats.value.totalCategories = categoriesRes.data.length ?? 0
  if (ordersRes.isSuccess) {
    stats.value.totalOrders = ordersRes.data.count ?? 0
    recentOrders.value = (ordersRes.data.values ?? []).slice(0, 5)
  }
  if (waitingRes.isSuccess) stats.value.waitingOrders = waitingRes.data.count ?? 0
  if (questionsRes.isSuccess && questionsRes.data) stats.value.unansweredQuestions = questionsRes.data.count ?? 0
  if (messagesRes.isSuccess && messagesRes.data) stats.value.unreadMessages = messagesRes.data.unreadCount ?? 0
  if (couponsRes.isSuccess && couponsRes.data) {
    stats.value.activeCoupons = couponsRes.data.activeCount ?? 0
  }
})
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="theme_heading mb-1">Admin Dashboard</h2>
          <p class="text-muted mb-0">Store overview, stock alerts, and quick management shortcuts.</p>
        </div>
        <div class="d-flex gap-2 flex-wrap">
          <RouterLink :to="{ name: router_names.admin_product_create }" class="btn btn-primary btn-sm px-3">
            <FontAwesomeIcon icon="plus" class="me-1" />New Product
          </RouterLink>
          <RouterLink :to="{ name: router_names.admin_coupon_list }" class="btn btn-outline-primary btn-sm px-3">
            <FontAwesomeIcon icon="ticket" class="me-1" />Coupons ({{ stats.activeCoupons }})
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

      <div class="theme_card p-4 mb-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
          <div class="d-flex align-items-center gap-2">
            <FontAwesomeIcon icon="triangle-exclamation" style="color: var(--warning-color)" />
            <h5 class="theme_heading mb-0">Low Stock & Out of Stock Alerts</h5>
          </div>
          <RouterLink :to="{ name: router_names.admin_product_list }" class="small">Manage inventory</RouterLink>
        </div>
        <div v-if="lowStockProducts.length === 0" class="text-muted py-2">
          All products currently have healthy stock levels (more than 5 units).
        </div>
        <div v-else class="table-responsive">
          <table class="table table-hover align-middle mb-0">
            <thead>
              <tr>
                <th>Product</th>
                <th>Remaining Stock</th>
                <th class="text-end">Action</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="item in lowStockProducts" :key="item.id">
                <td>
                  <div class="d-flex align-items-center gap-2">
                    <img
                      :src="item.image || '/logo.svg'"
                      :alt="item.name"
                      style="width: 40px; height: 40px; object-fit: cover; border-radius: 3px"
                    />
                    <div>
                      <div class="fw-medium">{{ item.name }}</div>
                      <div v-if="item.outOfStockVariantCount > 0" class="small text-danger">
                        {{ item.outOfStockVariantCount }} / {{ item.variantCount }} variants out of stock
                      </div>
                    </div>
                  </div>
                </td>
                <td>
                  <span
                    v-if="item.stock <= 0"
                    class="badge bg-danger-subtle text-danger border border-danger-subtle"
                  >
                    Out of Stock (0)
                  </span>
                  <span
                    v-else
                    class="badge bg-warning-subtle text-warning-emphasis border border-warning-subtle"
                  >
                    Only {{ item.stock }} left
                  </span>
                </td>
                <td class="text-end">
                  <RouterLink
                    :to="{ name: router_names.admin_product_update, params: { id: item.id } }"
                    class="btn btn-outline-primary btn-sm"
                  >
                    Restock
                  </RouterLink>
                </td>
              </tr>
            </tbody>
          </table>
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
                  <span
                    :class="
                      order.orderStatus === OrderStatus.PaymentFail
                        ? 'badge bg-danger-subtle text-danger border border-danger-subtle'
                        : 'theme_badge'
                    "
                  >
                    {{ OrderStatusDescriber(order.orderStatus) }}
                  </span>
                </td>
                <td class="text-end fw-medium">${{ Number(order.paidPrice).toFixed(2) }}</td>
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
