<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { VProgressCircular } from 'vuetify/components'
import { IdentityPageLayout } from '@/components/identityPageLayout'
import { authService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'

const route = useRoute()
const uiStore = useUiStore()
const isSuccess = ref(false)
const isDone = ref(false)

onMounted(async () => {
  const userId = String(route.params.userId || '')
  const token = String(route.params.token || '')
  if (typeof window !== 'undefined' && token) {
    window.history.replaceState(window.history.state, '', '/EmailConfirm')
  }
  const response = await authService.confirmEmail(userId, token)
  isSuccess.value = response.isSuccess
  isDone.value = true
})
</script>

<template>
  <IdentityPageLayout img="/registerimage.svg">
    <div class="text-center p-3">
      <v-progress-circular v-if="uiStore.isLoading && !isDone" indeterminate />
      <template v-else-if="isSuccess">
        <h4 class="text_theme mb-3">Email Confirmed</h4>
        <p class="font_roboto_mono text-muted mb-4">
          Your email address has been verified successfully. You can now sign in to your account.
        </p>
        <RouterLink :to="{ name: router_names.login }" class="btn btn-primary px-4">
          Sign In
        </RouterLink>
      </template>
      <template v-else>
        <h4 class="text-danger mb-3">Verification Failed</h4>
        <p class="font_roboto_mono text-muted mb-4">
          We couldn't verify your email address. The confirmation link may have expired. Please try again or contact support.
        </p>
        <RouterLink :to="{ name: router_names.contact }" class="btn btn-outline-primary px-4">
          Contact Support
        </RouterLink>
      </template>
    </div>
  </IdentityPageLayout>
</template>
