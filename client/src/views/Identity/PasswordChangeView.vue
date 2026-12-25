<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { VProgressCircular } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import DashboardLayout from '@/components/dashboard/DashboardLayout.vue'
import TextBox from '@/components/TextBox.vue'
import { authService } from '@/services'
import { useLoginStore } from '@/stores/LoginStore'
import { useCartStore } from '@/stores/CartStore'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'
import type { ApiErrorMap } from '@/types'

const router = useRouter()
const toast = useToast()
const loginStore = useLoginStore()
const cartStore = useCartStore()
const uiStore = useUiStore()

const formValues = ref({
  oldPassword: '',
  newPassword: '',
  newPasswordConfirm: ''
})
const errors = ref<ApiErrorMap>({})

const sendRequest = async () => {
  errors.value = {}
  const response = await authService.changePassword(formValues.value)
  if (response.isSuccess) {
    loginStore.clearUser()
    await cartStore.loadCart()
    toast.success('Password updated successfully. Please sign in with your new password.')
    router.push({ name: router_names.login })
  } else {
    errors.value = response.data || {}
  }
}
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="theme_heading mb-1">Change Password</h2>
      <p class="text-muted mb-4">Update your account password to keep your account secure.</p>
      <div class="theme_card p-4">
        <form class="row justify-content-center g-3" @submit.prevent="sendRequest">
          <span v-if="errors.modelOnly" class="col-12 text-danger white-space-pre-line text-center">
            {{ errors.modelOnly }}
          </span>
          <TextBox
            v-model="formValues.oldPassword"
            class="col-md-8"
            type="password"
            :errorMessage="errors.oldPassword"
            placeholder="Current Password"
          />
          <TextBox
            v-model="formValues.newPassword"
            class="col-md-8"
            type="password"
            :errorMessage="errors.newPassword"
            placeholder="New Password"
          />
          <TextBox
            v-model="formValues.newPasswordConfirm"
            class="col-md-8"
            type="password"
            :errorMessage="errors.newPasswordConfirm"
            placeholder="Confirm New Password"
          />
          <div class="col-md-8 pt-2">
            <button type="submit" class="btn btn-primary py-3 w-100" :disabled="uiStore.isLoading">
              <template v-if="uiStore.isLoading">
                <VProgressCircular indeterminate size="22" />
              </template>
              <template v-else>Update Password</template>
            </button>
          </div>
        </form>
      </div>
    </div>
  </DashboardLayout>
</template>
