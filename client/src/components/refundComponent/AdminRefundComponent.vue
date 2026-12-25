<script setup lang="ts">
import { computed, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VDialog, VCard, VBtn, VCardText, VCardActions, VSpacer } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { OrderRefundValue, RefundLayout, OrderRefundStatus } from '.'
import TextBox from '@/components/TextBox.vue'
import { orderRefundService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import type { ApiErrorMap } from '@/types'

const props = defineProps<{
  modelValue: OrderRefundValue
}>()

const emit = defineEmits<{
  'update:modelValue': [value: OrderRefundValue]
}>()

const toast = useToast()
const uiStore = useUiStore()

const errors = ref<ApiErrorMap>({})
const sellerMessage = ref('')
const cargoCode = ref('')
const showIgnoreDialog = ref(false)
const showApprovedDialog = ref(false)
const showAcceptDialog = ref(false)
const showUpdateSellerMessageDialog = ref(false)

const value = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const openApproveDialog = () => {
  errors.value = {}
  cargoCode.value = value.value.cargoCode || ''
  showApprovedDialog.value = true
}

const openSellerMessageDialog = () => {
  errors.value = {}
  sellerMessage.value = value.value.sellerResponse || ''
  showUpdateSellerMessageDialog.value = true
}

const ignoreRefund = async () => {
  errors.value = {}
  const response = await orderRefundService.ignoreRefund(value.value.id)
  if (response.isSuccess) {
    value.value.orderRefundStatus = OrderRefundStatus.Ignored
    showIgnoreDialog.value = false
    toast.success('Refund request rejected.')
  } else {
    errors.value = response.data || {}
  }
}

const approveRefund = async () => {
  errors.value = {}
  const response = await orderRefundService.approveRefund(value.value.id, cargoCode.value)
  if (response.isSuccess) {
    value.value.orderRefundStatus = OrderRefundStatus.ApprovedAndWaitingDelivery
    value.value.cargoCode = cargoCode.value
    showApprovedDialog.value = false
    toast.success('Refund approved with return shipping code.')
  } else {
    errors.value = response.data || {}
  }
}

const acceptRefund = async () => {
  errors.value = {}
  const response = await orderRefundService.acceptRefund(value.value.id)
  if (response.isSuccess) {
    value.value.orderRefundStatus = OrderRefundStatus.Accepted
    showAcceptDialog.value = false
    toast.success('Refund completed and payment returned.')
  } else {
    errors.value = response.data || {}
  }
}

const updateSellerMessage = async () => {
  errors.value = {}
  const response = await orderRefundService.updateSellerMessage(value.value.id, sellerMessage.value)
  if (response.isSuccess) {
    value.value.sellerResponse = sellerMessage.value
    showUpdateSellerMessageDialog.value = false
    toast.success('Seller message updated.')
  } else {
    errors.value = response.data || {}
  }
}
</script>

<template>
  <RefundLayout v-model="value">
    <template #actionButtons>
      <button
        v-if="value.orderRefundStatus == OrderRefundStatus.WaitingApprove"
        type="button"
        class="btn btn-primary btn-sm"
        @click="openApproveDialog"
      >
        <FontAwesomeIcon icon="check" class="me-1" />Approve
      </button>
      <button
        v-else-if="value.orderRefundStatus == OrderRefundStatus.ApprovedAndWaitingDelivery"
        type="button"
        class="btn btn-primary btn-sm"
        @click="showAcceptDialog = true"
      >
        <FontAwesomeIcon icon="check" class="me-1" />Accept & Pay Refund
      </button>
      <button
        v-if="
          value.orderRefundStatus == OrderRefundStatus.WaitingApprove ||
          value.orderRefundStatus == OrderRefundStatus.ApprovedAndWaitingDelivery
        "
        type="button"
        class="btn btn-outline-danger btn-sm"
        @click="showIgnoreDialog = true"
      >
        <FontAwesomeIcon icon="ban" class="me-1" />Reject
      </button>
      <button type="button" class="btn btn-outline-primary btn-sm" @click="openSellerMessageDialog">
        <FontAwesomeIcon icon="pen" class="me-1" />Seller Message
      </button>
    </template>
  </RefundLayout>

  <v-dialog v-model="showIgnoreDialog" max-width="500" width="95%">
    <v-card title="Reject Refund Request">
      <v-card-text>Are you sure you want to reject this refund request?</v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Close" @click="showIgnoreDialog = false" />
        <v-btn
          text="Reject"
          color="error"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="ignoreRefund"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="showApprovedDialog" max-width="500" width="95%">
    <v-card title="Approve Refund Request">
      <v-card-text>
        <p class="small text-muted mb-3">Provide the return shipping code for the customer:</p>
        <TextBox v-model="cargoCode" placeholder="Return Cargo Code" :errorMessage="errors.cargoCode" />
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Close" @click="showApprovedDialog = false" />
        <v-btn
          text="Approve"
          color="primary"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="approveRefund"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="showAcceptDialog" max-width="500" width="95%">
    <v-card title="Complete Refund Payment">
      <v-card-text>
        <div v-if="errors.modelOnly" class="theme_notice_danger small mb-2">{{ errors.modelOnly }}</div>
        Confirm that returned items arrived and issue the payment refund?
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Close" @click="showAcceptDialog = false" />
        <v-btn
          text="Accept & Refund"
          color="primary"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="acceptRefund"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="showUpdateSellerMessageDialog" max-width="500" width="95%">
    <v-card title="Update Seller Message">
      <v-card-text>
        <TextBox
          v-model="sellerMessage"
          placeholder="Enter Seller Message"
          :errorMessage="errors.message"
        />
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Close" @click="showUpdateSellerMessageDialog = false" />
        <v-btn
          text="Update"
          color="primary"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="updateSellerMessage"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
