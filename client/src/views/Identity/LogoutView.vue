<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { DashboardLayout } from '@/components/dashboard'
import { authService } from '@/services'
import { useLoginStore } from '@/stores/LoginStore'
import { useCartStore } from '@/stores/CartStore'
import type { ApiErrorMap } from '@/types'

const router = useRouter()
const loginStore = useLoginStore()
const cartStore = useCartStore()
const errors = ref<ApiErrorMap>({})

onMounted(async () => {
  if (!loginStore.isLogged) {
    router.replace('/')
    return
  }

  const response = await authService.logout()
  if (response.isSuccess) {
    loginStore.clearUser()
    await cartStore.loadCart()
    router.replace('/')
  } else {
    errors.value = response.data || {}
  }
})
</script>

<template>
  <DashboardLayout>
    <div class="row h-100 justify-content-center align-content-center py-5">
      <span v-if="errors.modelOnly" class="col-12 text-danger white-space-pre-line text-center">
        {{ errors.modelOnly }}
      </span>
      <img src="/logoutimage.svg" style="max-height: 460px" alt="Logging out" />
    </div>
  </DashboardLayout>
</template>
