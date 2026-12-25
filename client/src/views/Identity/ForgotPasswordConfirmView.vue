<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { VProgressCircular } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { IdentityPageLayout } from '@/components/identityPageLayout'
import TextBox from '@/components/TextBox.vue'
import { authService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'
import type { ApiErrorMap } from '@/types'

const route = useRoute()
const router = useRouter()
const toast = useToast()
const uiStore = useUiStore()

const newPassword = ref('')
const newPasswordConfirm = ref('')
const errors = ref<ApiErrorMap>({})

const sendRequest = async () => {
  errors.value = {}
  const response = await authService.forgotPasswordConfirm({
    newPassword: newPassword.value,
    newPasswordConfirm: newPasswordConfirm.value,
    token: String(route.params.token || ''),
    userId: String(route.params.userId || '')
  })
  if (response.isSuccess) {
    toast.success('Password reset successfully. You can now sign in with your new password.')
    router.push({ name: router_names.login })
  } else {
    errors.value = response.data || {}
  }
}
</script>

<template>
  <IdentityPageLayout img="/registerimage.svg">
    <form class="row justify-content-center w-100 g-3 m-0" @submit.prevent="sendRequest">
      <div class="h4 font_roboto_mono text-center text_theme">Reset Password</div>
      <span v-if="errors.modelOnly" class="col-12 text-danger white-space-pre-line text-center">
        {{ errors.modelOnly }}
      </span>
      <div class="col-md-7">
        <TextBox
          v-model="newPassword"
          type="password"
          placeholder="New Password"
          :error-message="errors.newPassword"
        />
      </div>
      <div class="col-md-7">
        <TextBox
          v-model="newPasswordConfirm"
          type="password"
          placeholder="Confirm New Password"
          :error-message="errors.newPasswordConfirm"
        />
      </div>
      <div class="col-md-7 p-2">
        <button type="submit" class="btn btn-outline-primary p-3 w-100" :disabled="uiStore.isLoading">
          <template v-if="uiStore.isLoading">
            <VProgressCircular indeterminate size="22" />
          </template>
          <template v-else>Reset Password</template>
        </button>
      </div>
    </form>
  </IdentityPageLayout>
</template>
