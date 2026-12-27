<script setup lang="ts">
import { computed, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VDialog, VCard, VBtn, VCardText, VCardActions, VSpacer } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { OrderValue, OrderLayout, OrderStatus } from '.'
import TextBox from '../TextBox.vue'
import { orderService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import type { ApiErrorMap } from '@/types'

const props = defineProps<{
  modelValue: OrderValue
}>()

const emit = defineEmits<{
  'update:modelValue': [value: OrderValue]
}>()

const toast = useToast()
const uiStore = useUiStore()

const cargoCode = ref('')
const errors = ref<ApiErrorMap>({})
const showCancelDialog = ref(false)

const value = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const acceptOrder = async () => {
  errors.value = {}
  const response = await orderService.acceptOrder(value.value.id)
  if (response.isSuccess && response.data) {
    value.value = new OrderValue(response.data as any)
    toast.success('Order accepted.')
  } else {
    errors.value = (response.data as any) || {}
  }
}

const confirmIgnoreOrder = async () => {
  errors.value = {}
  const response = await orderService.ignoreOrder(value.value.id)
  if (response.isSuccess && response.data) {
    value.value = new OrderValue(response.data as any)
    showCancelDialog.value = false
    toast.success('Order cancelled, stock restored, and payment refunded.')
  } else {
    errors.value = (response.data as any) || {}
  }
}

const sendToCargo = async () => {
  errors.value = {}
  const response = await orderService.sendToCargo(value.value.id, cargoCode.value)
  if (response.isSuccess && response.data) {
    value.value = new OrderValue(response.data as any)
    toast.success('Cargo code saved and shipment notification sent.')
  } else {
    errors.value = (response.data as any) || {}
  }
}

const deliverOrder = async () => {
  errors.value = {}
  const response = await orderService.deliverOrder(value.value.id)
  if (response.isSuccess && response.data) {
    value.value = new OrderValue(response.data as any)
    toast.success('Order marked as delivered.')
  } else {
    errors.value = (response.data as any) || {}
  }
}
</script>

<template>
  <OrderLayout v-model="value">
    <template #diagnosticBanner>
      <div v-if="value.orderStatus === OrderStatus.PaymentFail" class="theme_notice_danger">
        <div class="d-flex align-items-start gap-2">
          <FontAwesomeIcon icon="triangle-exclamation" class="mt-1 flex-shrink-0" />
          <div class="flex-grow-1">
            <div class="fw-semibold mb-1">Payment Failure Explanation</div>
            <div>
              {{
                value.paymentFailureReason ||
                'Customer left the payment page before completing checkout (no payment callback received).'
              }}
            </div>
            <div v-if="value.paymentErrorCode || value.paymentErrorGroup" class="d-flex flex-wrap gap-2 mt-2 small">
              <span v-if="value.paymentErrorCode" class="badge bg-danger-subtle text-danger border border-danger-subtle">
                Error Code: {{ value.paymentErrorCode }}
              </span>
              <span v-if="value.paymentErrorGroup" class="badge bg-danger-subtle text-danger border border-danger-subtle">
                Group: {{ value.paymentErrorGroup }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <div
        v-if="value.customerName || value.customerEmail || value.paymentId"
        class="theme_notice_muted d-flex flex-wrap justify-content-between align-items-center gap-2 small"
      >
        <div v-if="value.customerName || value.customerEmail">
          <FontAwesomeIcon icon="user" class="me-1 text_theme" />
          <strong>Account:</strong> {{ value.customerName || '-' }}
          <span v-if="value.customerEmail" class="text-muted">({{ value.customerEmail }})</span>
        </div>
        <div v-if="value.paymentId">
          <FontAwesomeIcon icon="credit-card" class="me-1 text_theme" />
          <strong>Gateway Payment ID:</strong> <code>{{ value.paymentId }}</code>
        </div>
      </div>
    </template>

    <template v-if="value.orderStatus == OrderStatus.WaitingApprove" #actionButtons>
      <button type="button" class="btn btn-primary btn-sm" :disabled="uiStore.isLoading" @click="acceptOrder">
        <FontAwesomeIcon icon="check" class="me-1" /> Accept
      </button>
      <button
        type="button"
        class="btn btn-outline-danger btn-sm"
        :disabled="uiStore.isLoading"
        @click="showCancelDialog = true"
      >
        <FontAwesomeIcon icon="ban" class="me-1" /> Ignore & Refund
      </button>
    </template>

    <template v-else-if="value.orderStatus == OrderStatus.ApprovedAndPreparing" #actionButtons>
      <TextBox v-model="cargoCode" placeholder="Enter Cargo Code" :errorMessage="errors.cargoCode" />
      <button type="button" class="btn btn-primary btn-sm" :disabled="uiStore.isLoading" @click="sendToCargo">
        <FontAwesomeIcon icon="truck" class="me-1" /> Send to Cargo
      </button>
      <button
        type="button"
        class="btn btn-outline-danger btn-sm"
        :disabled="uiStore.isLoading"
        @click="showCancelDialog = true"
      >
        <FontAwesomeIcon icon="ban" class="me-1" /> Cancel & Refund
      </button>
    </template>

    <template v-else-if="value.orderStatus == OrderStatus.OnCargo" #actionButtons>
      <button type="button" class="btn btn-primary btn-sm" :disabled="uiStore.isLoading" @click="deliverOrder">
        <FontAwesomeIcon icon="check" class="me-1" /> Set Delivered
      </button>
    </template>
  </OrderLayout>

  <v-dialog v-model="showCancelDialog" max-width="480" width="95%">
    <v-card title="Cancel & Refund Order">
      <v-card-text>
        <div v-if="errors.modelOnly" class="theme_notice_danger small mb-2">{{ errors.modelOnly }}</div>
        Are you sure you want to cancel order <strong>#{{ value.id }}</strong>, restore item stock, and refund the customer's payment?
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Close" @click="showCancelDialog = false" />
        <v-btn
          text="Confirm Cancel & Refund"
          color="error"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="confirmIgnoreOrder"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped>
@media (max-width: 992px) {
  .btn {
    width: 100%;
  }
}
</style>
