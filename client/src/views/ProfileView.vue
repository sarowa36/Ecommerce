<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { useToast } from 'vue-toastification'
import { DashboardLayout } from '@/components/dashboard'
import TextBox from '@/components/TextBox.vue'
import { useLoginStore } from '@/stores/LoginStore'
import { useUiStore } from '@/stores/uiStore'
import { addressService, authService, customerSaveService, orderService } from '@/services'
import { router_names } from '@/router'
import type { ApiErrorMap } from '@/types'

const loginStore = useLoginStore()
const uiStore = useUiStore()
const toast = useToast()

const stats = ref({
  ordersCount: 0,
  addressesCount: 0,
  listsCount: 0
})

const isEditing = ref(false)
const profileForm = ref({
  name: '',
  surname: '',
  phoneNumber: ''
})
const errors = ref<ApiErrorMap>({})

const startEdit = () => {
  profileForm.value = {
    name: loginStore.user.name || '',
    surname: loginStore.user.surname || '',
    phoneNumber: loginStore.user.phoneNumber || ''
  }
  errors.value = {}
  isEditing.value = true
}

const saveProfile = async () => {
  errors.value = {}
  const res = await authService.updateProfile(profileForm.value)
  if (res.isSuccess) {
    await loginStore.loadUser()
    isEditing.value = false
    toast.success('Profile updated successfully.')
  } else {
    errors.value = res.data || {}
  }
}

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
          <h2 class="theme_heading mb-1">My Profile</h2>
          <p class="text-muted mb-0">Manage your account details and track your activity.</p>
        </div>
        <div class="d-flex gap-2 flex-wrap">
          <button v-if="!isEditing" type="button" class="btn btn-primary btn-sm px-3" @click="startEdit">
            <FontAwesomeIcon icon="pen" class="me-2" />Edit Profile
          </button>
          <RouterLink :to="{ name: router_names.password_change }" class="btn btn-outline-primary btn-sm px-3">
            <FontAwesomeIcon icon="lock" class="me-2" />Change Password
          </RouterLink>
        </div>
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

      <div class="theme_card p-4">
        <h5 class="theme_heading mb-3">Account Details</h5>

        <div v-if="isEditing" class="row g-3">
          <div v-if="errors.modelOnly" class="col-12 text-danger small">{{ errors.modelOnly }}</div>
          <div class="col-md-6">
            <TextBox v-model="profileForm.name" placeholder="First Name" :errorMessage="errors.name" />
          </div>
          <div class="col-md-6">
            <TextBox v-model="profileForm.surname" placeholder="Last Name" :errorMessage="errors.surname" />
          </div>
          <div class="col-md-6">
            <TextBox v-model="profileForm.phoneNumber" placeholder="Phone Number (11 digits)" :errorMessage="errors.phoneNumber" />
          </div>
          <div class="col-12 d-flex gap-2 justify-content-end mt-2">
            <button type="button" class="btn btn-outline-secondary" @click="isEditing = false">Cancel</button>
            <button type="button" class="btn btn-primary px-4" :disabled="uiStore.isLoading" @click="saveProfile">
              Save Changes
            </button>
          </div>
        </div>

        <div v-else class="row g-3">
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
                class="theme_badge"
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
  border-radius: var(--bs-border-radius);
  border-top: 3px solid var(--first-color);
  transition: 0.2s;
}

.stat_card:hover {
  box-shadow: 0 6px 20px rgba(34, 79, 52, 0.12);
  transform: translateY(-2px);
}
</style>
