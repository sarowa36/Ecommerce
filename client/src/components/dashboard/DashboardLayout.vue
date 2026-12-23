<script setup lang="ts">
import { computed } from 'vue'
import { DashboardMenuItemValue, DashboardMenuItem } from './'
import { useLoginStore, UserRole } from '@/stores/LoginStore'
import { router_names } from '@/router'

const loginStore = useLoginStore()

const isAdminMode = computed(() => loginStore.user.roles.includes(UserRole.Admin))

const userMenuItems: DashboardMenuItemValue[] = [
  new DashboardMenuItemValue({ icon: 'user-pen', link: { name: router_names.user_profile }, text: 'Profile Detail' }),
  new DashboardMenuItemValue({ icon: 'box', link: { name: router_names.user_orders }, text: 'Orders' }),
  new DashboardMenuItemValue({ icon: 'rotate-left', link: { name: router_names.user_order_refunds }, text: 'Order Refunds' }),
  new DashboardMenuItemValue({ icon: 'circle-question', link: { name: router_names.user_questions }, text: 'My Questions' }),
  new DashboardMenuItemValue({ icon: 'map', link: { name: router_names.user_address }, text: 'Addresses' }),
  new DashboardMenuItemValue({ icon: 'bookmark', link: { name: router_names.user_savelist }, text: 'My Lists' }),
  new DashboardMenuItemValue({ icon: 'lock', link: { name: router_names.password_change }, text: 'Change Password' }),
  new DashboardMenuItemValue({ isHr: true }),
  new DashboardMenuItemValue({ icon: 'right-from-bracket', link: { name: router_names.logout }, text: 'Logout' })
]

const adminMenuItems: DashboardMenuItemValue[] = [
  new DashboardMenuItemValue({ icon: 'gauge', link: { name: router_names.admin_dashboard }, text: 'Dashboard' }),
  new DashboardMenuItemValue({
    icon: 'box',
    text: 'Products',
    link: { name: router_names.admin_product_list },
    childItems: [
      new DashboardMenuItemValue({ icon: 'plus', text: 'Create', link: { name: router_names.admin_product_create } })
    ]
  }),
  new DashboardMenuItemValue({ icon: 'bag-shopping', link: { name: router_names.admin_order_list }, text: 'Orders' }),
  new DashboardMenuItemValue({ icon: 'rotate-left', link: { name: router_names.admin_order_refunds_list }, text: 'Order Refunds' }),
  new DashboardMenuItemValue({
    icon: 'list',
    link: { name: router_names.admin_category_list },
    text: 'Categories',
    childItems: [
      new DashboardMenuItemValue({ icon: 'plus', text: 'Create', link: { name: router_names.admin_category_create } })
    ]
  }),
  new DashboardMenuItemValue({ icon: 'circle-question', link: { name: router_names.admin_question_list }, text: 'Questions' }),
  new DashboardMenuItemValue({ icon: 'envelope', link: { name: router_names.admin_contact_list }, text: 'Messages' }),
  new DashboardMenuItemValue({ icon: 'lock', link: { name: router_names.password_change }, text: 'Change Password' }),
  new DashboardMenuItemValue({ isHr: true }),
  new DashboardMenuItemValue({ icon: 'right-from-bracket', link: { name: router_names.logout }, text: 'Logout' })
]

const toggleRole = (e: Event) => {
  const checked = (e.currentTarget as HTMLInputElement).checked
  loginStore.user.roles = [checked ? UserRole.Admin : UserRole.User]
}
</script>

<template>
  <div class="container mt-5 mb-5">
    <div class="row">
      <div class="col-lg-3 profile_aside pt-4 pb-4 ps-0 pe-lg-3">
        <div class="form-check form-switch d-flex align-items-center justify-content-center gap-2 p-2">
          <label class="form-check-label">User</label>
          <input
            class="form-check-input m-0"
            type="checkbox"
            role="switch"
            :checked="isAdminMode"
            @change="toggleRole"
          />
          <label class="form-check-label">Admin</label>
        </div>
        <div class="profile_basic_detail">
          <img src="@/assets/img/e.webp" alt="Profile avatar" />
          <h6>
            <strong>{{ loginStore.fullName || 'Guest User' }}</strong>
          </h6>
        </div>
        <hr />
        <ul class="dashboard_menu">
          <DashboardMenuItem
            v-for="(item, index) in isAdminMode ? adminMenuItems : userMenuItems"
            :key="index"
            :value="item"
          />
        </ul>
      </div>
      <div class="col-lg-9">
        <slot></slot>
      </div>
    </div>
  </div>
</template>

<style>
.profile_aside {
  padding-left: 12px;
}

.dashboard_menu {
  list-style: none;
  padding: 0;
}

.profile_basic_detail {
  display: flex;
  align-items: center;
  margin-bottom: 20px;
}

.profile_basic_detail > img {
  aspect-ratio: 1;
  width: 64px;
  height: 64px;
  object-fit: cover;
  border-radius: 50%;
}

.profile_basic_detail > h6 {
  margin: 0 15px;
}
</style>
