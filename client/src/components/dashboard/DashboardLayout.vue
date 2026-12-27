<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { DashboardMenuItemValue, DashboardMenuItem } from './'
import { useLoginStore } from '@/stores/LoginStore'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'

const route = useRoute()
const router = useRouter()
const loginStore = useLoginStore()
const uiStore = useUiStore()
const isMobileMenuOpen = ref(false)

watch(
  () => route.path,
  (path) => {
    isMobileMenuOpen.value = false
    if (path.startsWith('/Admin')) {
      uiStore.setDashboardMode('admin')
    } else if (path.startsWith('/User')) {
      uiStore.setDashboardMode('user')
    }
  },
  { immediate: true }
)

const isAdminMode = computed(() => uiStore.dashboardMode === 'admin')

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
    icon: 'ticket',
    link: { name: router_names.admin_coupon_list },
    text: 'Coupons',
    childItems: [
      new DashboardMenuItemValue({
        icon: 'clock-rotate-left',
        text: 'Exhausted Codes',
        link: { name: router_names.admin_coupon_exhausted_list }
      })
    ]
  }),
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
  uiStore.setDashboardMode(checked ? 'admin' : 'user')
  isMobileMenuOpen.value = false
  if (checked && !route.path.startsWith('/Admin')) {
    router.push({ name: router_names.admin_dashboard })
  } else if (!checked && route.path.startsWith('/Admin')) {
    router.push({ name: loginStore.isLogged ? router_names.user_profile : router_names.home })
  }
}
</script>

<template>
  <div class="container mt-3 mt-lg-5 mb-5">
    <div class="row">
      <div class="col-lg-3 profile_aside py-2 py-lg-4 pe-lg-3">
        <div class="dashboard_sidebar_card">
          <div class="d-flex align-items-center justify-content-between gap-2">
            <div class="profile_basic_detail mb-0 mb-lg-3">
              <img src="@/assets/img/e.webp" alt="Profile avatar" />
              <div class="ms-2 ms-lg-3 min-w-0">
                <h6 class="mb-0 text-truncate">
                  <strong>{{ loginStore.fullName || 'Guest User' }}</strong>
                </h6>
                <span class="small text-muted d-lg-none">
                  {{ isAdminMode ? 'Admin Mode' : 'Customer Account' }}
                </span>
              </div>
            </div>
            <button
              type="button"
              class="btn btn-outline-primary btn-sm d-lg-none d-inline-flex align-items-center gap-2 flex-shrink-0"
              :aria-expanded="isMobileMenuOpen"
              @click="isMobileMenuOpen = !isMobileMenuOpen"
            >
              <FontAwesomeIcon :icon="isMobileMenuOpen ? 'xmark' : 'bars'" />
              <span>Menu</span>
            </button>
          </div>

          <div :class="isMobileMenuOpen ? 'd-block mt-3' : 'd-none d-lg-block'">
            <div class="form-check form-switch d-flex align-items-center justify-content-center gap-2 p-2">
              <label class="form-check-label small">User</label>
              <input
                class="form-check-input m-0"
                type="checkbox"
                role="switch"
                :checked="isAdminMode"
                @change="toggleRole"
              />
              <label class="form-check-label small">Admin</label>
            </div>
            <hr class="my-2" />
            <ul class="dashboard_menu mb-0" @click="isMobileMenuOpen = false">
              <DashboardMenuItem
                v-for="(item, index) in isAdminMode ? adminMenuItems : userMenuItems"
                :key="index"
                :value="item"
              />
            </ul>
          </div>
        </div>
      </div>
      <div class="col-lg-9 min-w-0">
        <slot></slot>
      </div>
    </div>
  </div>
</template>

<style>
.dashboard_menu {
  list-style: none;
  padding: 0;
}

.profile_basic_detail {
  display: flex;
  align-items: center;
  min-width: 0;
}

.profile_basic_detail > img {
  aspect-ratio: 1;
  width: 52px;
  height: 52px;
  object-fit: cover;
  border-radius: 50%;
  flex-shrink: 0;
}

@media (min-width: 992px) {
  .profile_basic_detail > img {
    width: 64px;
    height: 64px;
  }
}

@media (max-width: 991.98px) {
  .dashboard_sidebar_card {
    background-color: #fff;
    border: 1px solid color-mix(in srgb, var(--first-color) 25%, transparent);
    border-radius: var(--bs-border-radius);
    padding: 12px 14px;
    margin-bottom: 12px;
  }
}
</style>
