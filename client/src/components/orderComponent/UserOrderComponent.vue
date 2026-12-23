<script setup lang="ts">
import { computed, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VDialog, VCard, VBtn, VCardText, VCardActions, VSpacer } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { OrderValue, OrderStatus, OrderLayout } from '.'
import { OrderItemStatus } from '@/components/orderItemComponent'
import TextBox from '@/components/TextBox.vue'
import { orderRefundService, orderService } from '@/services'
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

const value = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const showRefundDialog = ref(false)
const showCancelDialog = ref(false)
const errors = ref<ApiErrorMap>({})
const message = ref('')
const refundSelection = ref<Record<number, { selected: boolean; quantity: number }>>({})

const refundableItems = computed(() =>
  (value.value.orderItems ?? []).filter(
    (x) => x.orderItemStatus === OrderItemStatus.NotOnRefundProccess && (x.refundableQuantity ?? 0) > 0
  )
)

const canRequestRefund = computed(
  () => value.value.orderStatus === OrderStatus.Delivered && refundableItems.value.length > 0
)

const selectedRefundTotal = computed(() =>
  refundableItems.value.reduce((sum, item) => {
    const sel = refundSelection.value[item.id]
    if (!sel?.selected) return sum
    return sum + item.price * sel.quantity
  }, 0)
)

const openRefundDialog = () => {
  errors.value = {}
  message.value = ''
  const map: Record<number, { selected: boolean; quantity: number }> = {}
  refundableItems.value.forEach((item) => {
    map[item.id] = { selected: false, quantity: 1 }
  })
  refundSelection.value = map
  showRefundDialog.value = true
}

const changeRefundQty = (itemId: number, maxQty: number, delta: number) => {
  const entry = refundSelection.value[itemId]
  if (!entry) return
  entry.quantity = Math.max(1, Math.min(maxQty, entry.quantity + delta))
}

const refundOrder = async () => {
  errors.value = {}
  const itemsPayload: Record<number, number> = {}
  Object.entries(refundSelection.value).forEach(([id, entry]) => {
    if (entry.selected && entry.quantity > 0) {
      itemsPayload[Number(id)] = entry.quantity
    }
  })

  if (Object.keys(itemsPayload).length === 0) {
    errors.value = { modelOnly: 'Please select at least one item to refund.' }
    return
  }

  const response = await orderRefundService.createRefund(itemsPayload, message.value)
  if (response.isSuccess) {
    Object.entries(itemsPayload).forEach(([idStr, qty]) => {
      const target = value.value.orderItems.find((i) => i.id === Number(idStr))
      if (target) {
        target.orderItemStatus = OrderItemStatus.OnRefundProccess
        target.refundableQuantity = Math.max(0, (target.refundableQuantity ?? qty) - qty)
      }
    })
    showRefundDialog.value = false
    toast.success('Refund request submitted successfully.')
  } else {
    errors.value = response.data || {}
  }
}

const cancelOrder = async () => {
  errors.value = {}
  const response = await orderService.cancelUserOrder(value.value.id)
  if (response.isSuccess) {
    showCancelDialog.value = false
    value.value.orderStatus = OrderStatus.Cancelled
    toast.success('Order cancelled successfully.')
  } else {
    errors.value = response.data || {}
  }
}
</script>

<template>
  <OrderLayout v-model="value">
    <template #actionButtons>
      <span v-if="value.cargoCode" class="badge bg-light text-dark border px-3 py-2">
        <FontAwesomeIcon icon="truck" class="me-2 text_theme" />Cargo Code: {{ value.cargoCode }}
      </span>
      <button
        v-if="canRequestRefund"
        type="button"
        class="btn btn-outline-primary btn-sm"
        @click="openRefundDialog"
      >
        <FontAwesomeIcon icon="rotate-left" class="me-2" />Request Refund
      </button>
      <button
        v-if="value.orderStatus === OrderStatus.WaitingApprove"
        type="button"
        class="btn btn-outline-danger btn-sm"
        @click="showCancelDialog = true"
      >
        <FontAwesomeIcon icon="ban" class="me-2" />Cancel Order
      </button>
    </template>
  </OrderLayout>

  <v-dialog v-model="showRefundDialog" max-width="760" width="95%">
    <v-card title="Request Refund">
      <v-card-text>
        <p class="text-muted small mb-3">
          Select the delivered items and quantities you want to return (within 14 days of order).
        </p>
        <div v-if="errors.modelOnly" class="alert alert-danger py-2 small">{{ errors.modelOnly }}</div>
        <div v-if="errors.items" class="alert alert-danger py-2 small">{{ errors.items }}</div>

        <div class="d-flex flex-column gap-2 mb-3">
          <div
            v-for="item in refundableItems"
            :key="item.id"
            class="refund_item_row theme_border p-2 rounded d-flex align-items-center justify-content-between flex-wrap gap-2"
          >
            <label class="d-flex align-items-center gap-3 mb-0 cursor_pointer">
              <input
                v-if="refundSelection[item.id]"
                v-model="refundSelection[item.id].selected"
                type="checkbox"
                class="form-check-input m-0"
              />
              <img :src="item.productImage" :alt="item.productName" class="refund_thumb" />
              <div>
                <div class="fw-medium">{{ item.productName }}</div>
                <div class="small text-muted">
                  ${{ item.price }} · Max refundable: {{ item.refundableQuantity }}
                </div>
              </div>
            </label>

            <div v-if="refundSelection[item.id]?.selected" class="d-flex align-items-center gap-2">
              <button
                type="button"
                class="btn btn-outline-secondary btn-sm"
                :disabled="refundSelection[item.id].quantity <= 1"
                @click="changeRefundQty(item.id, item.refundableQuantity, -1)"
              >
                -
              </button>
              <span class="px-2 fw-semibold">{{ refundSelection[item.id].quantity }}</span>
              <button
                type="button"
                class="btn btn-outline-secondary btn-sm"
                :disabled="refundSelection[item.id].quantity >= item.refundableQuantity"
                @click="changeRefundQty(item.id, item.refundableQuantity, 1)"
              >
                +
              </button>
            </div>
          </div>
        </div>

        <div class="d-flex justify-content-between align-items-center mb-3 px-1">
          <span class="text-muted">Estimated Refund Amount:</span>
          <strong class="text_theme fs-5">${{ selectedRefundTotal.toFixed(2) }}</strong>
        </div>

        <TextBox
          v-model="message"
          placeholder="Reason for refund (min 10 characters)"
          :errorMessage="errors.message"
        />
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showRefundDialog = false" />
        <v-btn text="Submit Refund" color="red" :loading="uiStore.isLoading" @click="refundOrder" />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="showCancelDialog" max-width="460" width="95%">
    <v-card title="Cancel Order">
      <v-card-text>
        Are you sure you want to cancel this order? Your payment will be cancelled or refunded automatically.
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="No" @click="showCancelDialog = false" />
        <v-btn text="Yes, Cancel" color="red" :loading="uiStore.isLoading" @click="cancelOrder" />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped>
.refund_thumb {
  width: 52px;
  height: 52px;
  object-fit: cover;
  border-radius: 4px;
}
</style>
