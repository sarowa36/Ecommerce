<script setup lang="ts">
import { computed, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VDialog, VCard, VBtn, VCardText, VCardActions, VSpacer } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { OrderRefundValue, RefundLayout, OrderRefundStatus } from '.'
import { orderRefundService } from '@/services'
import { useUiStore } from '@/stores/uiStore'

const props = defineProps<{
  modelValue: OrderRefundValue
}>()

const emit = defineEmits<{
  'update:modelValue': [value: OrderRefundValue]
}>()

const toast = useToast()
const uiStore = useUiStore()
const showCancelDialog = ref(false)

const value = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const cancelRefund = async () => {
  const response = await orderRefundService.cancelRefund(value.value.id)
  if (response.isSuccess) {
    value.value.orderRefundStatus = OrderRefundStatus.Canceled
    showCancelDialog.value = false
    toast.success('Refund request cancelled.')
  }
}
</script>

<template>
  <RefundLayout v-model="value">
    <template #actionButtons>
      <button
        v-if="value.orderRefundStatus == OrderRefundStatus.WaitingApprove"
        type="button"
        class="btn btn-outline-danger btn-sm"
        @click="showCancelDialog = true"
      >
        <FontAwesomeIcon icon="ban" class="me-1" />Cancel Request
      </button>
    </template>
  </RefundLayout>

  <v-dialog v-model="showCancelDialog" max-width="500" width="95%">
    <v-card title="Cancel Refund Request">
      <v-card-text>Are you sure you want to cancel this refund request?</v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Close" @click="showCancelDialog = false" />
        <v-btn
          text="Cancel Refund"
          color="error"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="cancelRefund"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
