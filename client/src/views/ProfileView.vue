<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { DashboardLayout } from '@/components/dashboard'
import { useLoginStore } from '@/stores/LoginStore'
import { addressService, customerSaveService, orderService } from '@/services'
import { router_names } from '@/router'

const loginStore = useLoginStore()

const stats = ref({
  ordersCount: 0,
  addressesCount: 0,
  listsCount: 0
})

onMounted(async () => {
  const [ordersRes, addressRes, listsRes] = await Promise.all([
    orderService.getUserOrders(0),
    addressService.getList(),
    customerSaveService.getList()
  ])

  if (ordersRes.isSuccess) stats.value.ordersCount = ordersRes.data?.count ?? 0
  if (addressRes.isSuccess) stats.value.addressesCount = addressRes.data?.length ?? 0
  if (listsRes.isSuccess) stats.value.listsCount = listsRes.data?.length ?? 0
})
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="text_theme mb-1">My Profile</h2>
          <p class="text-muted mb-0">Manage your account details and track your activity.</p>
        </div>
        <RouterLink :to="{ name: router_names.password_change }" class="btn btn-outline-primary">
          <FontAwesomeIcon icon="lock" class="me-2" />Change Password
        </RouterLink>
      </div>

      <div class="row g-3 mb-4">
        <div class="col-sm-4">
          <RouterLink :to="{ name: router_names.user_orders }" class="stat_card theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Orders</span>
              <FontAwesomeIcon icon="box" class="text_theme" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.ordersCount }}</div>
          </RouterLink>
        </div>
        <div class="col-sm-4">
          <RouterLink :to="{ name: router_names.user_savelist }" class="stat_card theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Saved Lists</span>
              <FontAwesomeIcon icon="bookmark" class="text_theme" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.listsCount }}</div>
          </RouterLink>
        </div>
        <div class="col-sm-4">
          <RouterLink :to="{ name: router_names.user_address }" class="stat_card theme_border d-block p-3">
            <div class="d-flex justify-content-between align-items-center">
              <span class="text-muted small">Addresses</span>
              <FontAwesomeIcon icon="map" class="text_theme" />
            </div>
            <div class="h3 text_theme mt-2 mb-0">{{ stats.addressesCount }}</div>
          </RouterLink>
        </div>
      </div>

      <div class="theme_border p-4 bg-white">
        <h5 class="text_theme mb-3">Account Details</h5>
        <div class="row g-3">
          <div class="col-md-6">
            <div class="small text-muted">First Name</div>
            <div class="fw-medium fs-6">{{ loginStore.user.name || '-' }}</div>
          </div>
          <div class="col-md-6">
            <div class="small text-muted">Last Name</div>
            <div class="fw-medium fs-6">{{ loginStore.user.surname || '-' }}</div>
          </div>
          <div class="col-md-6">
            <div class="small text-muted">Phone Number</div>
            <div class="fw-medium fs-6">{{ loginStore.user.phoneNumber || '-' }}</div>
          </div>
          <div class="col-md-6">
            <div class="small text-muted">Account Role</div>
            <div class="d-flex gap-2 mt-1">
              <span
                v-for="role in loginStore.user.roles"
                :key="role"
                class="badge bg-success-subtle text-success border border-success-subtle"
              >
                {{ role }}
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<style scoped>
.stat_card {
  background: var(--white-color);
  border-radius: 6px;
  transition: 0.2s;
}

.stat_card:hover {
  box-shadow: 0 6px 20px rgba(34, 79, 52, 0.12);
  transform: translateY(-2px);
}
</style>
