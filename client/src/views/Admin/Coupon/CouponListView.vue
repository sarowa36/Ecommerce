<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import {
  VDialog,
  VCard,
  VCardText,
  VCardActions,
  VSpacer,
  VBtn,
  VSelect,
  VPagination
} from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { DashboardLayout } from '@/components/dashboard'
import TextBox from '@/components/TextBox.vue'
import { couponService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'
import { CouponDiscountType, type ApiErrorMap, type CouponDto } from '@/types'

const pageSize = 20
const route = useRoute()
const toast = useToast()
const uiStore = useUiStore()

const coupons = ref<CouponDto[]>([])
const page = ref(1)
const totalPage = ref(1)
const activeCount = ref(0)
const exhaustedCount = ref(0)

const errors = ref<ApiErrorMap>({})
const deleteDialog = ref(false)
const endDialog = ref(false)
const targetCoupon = ref<CouponDto | null>(null)

const discountTypeOptions = [
  { title: 'Percentage (%)', value: CouponDiscountType.Percentage },
  { title: 'Fixed Amount ($)', value: CouponDiscountType.FixedAmount }
]

const form = ref({
  code: '',
  discountType: CouponDiscountType.Percentage,
  discountValue: '' as string | number,
  minimumOrderAmount: '' as string | number,
  maxDiscountAmount: '' as string | number,
  usageLimit: '' as string | number,
  expiresAt: '',
  isActive: true
})

const resetForm = () => {
  errors.value = {}
  form.value = {
    code: '',
    discountType: CouponDiscountType.Percentage,
    discountValue: '',
    minimumOrderAmount: '',
    maxDiscountAmount: '',
    usageLimit: '',
    expiresAt: '',
    isActive: true
  }
}

const loadCoupons = async () => {
  const res = await couponService.getAdminList({
    exhausted: false,
    page: page.value,
    pageSize
  })
  if (res.isSuccess && res.data) {
    coupons.value = res.data.values ?? []
    activeCount.value = res.data.activeCount ?? 0
    exhaustedCount.value = res.data.exhaustedCount ?? 0
    totalPage.value = Math.max(1, Math.ceil((res.data.count ?? 0) / pageSize))
  }
}

const paginationChange = async (newPage: number) => {
  page.value = newPage
  await loadCoupons()
}

const createCoupon = async () => {
  errors.value = {}
  const res = await couponService.create({
    code: form.value.code.trim().toUpperCase(),
    discountType: form.value.discountType,
    discountValue: form.value.discountValue,
    minimumOrderAmount: form.value.minimumOrderAmount !== '' ? form.value.minimumOrderAmount : null,
    maxDiscountAmount:
      form.value.discountType === CouponDiscountType.Percentage && form.value.maxDiscountAmount !== ''
        ? form.value.maxDiscountAmount
        : null,
    usageLimit: form.value.usageLimit !== '' ? form.value.usageLimit : null,
    expiresAt: form.value.expiresAt || null,
    isActive: form.value.isActive
  })

  if (res.isSuccess) {
    toast.success('Coupon created.')
    resetForm()
    page.value = 1
    await loadCoupons()
  } else {
    errors.value = (res.data as any) || {}
  }
}

const toggleCoupon = async (coupon: CouponDto) => {
  const res = await couponService.toggleActive(coupon.id)
  if (res.isSuccess && res.data) {
    coupon.isActive = res.data.isActive
    toast.success(coupon.isActive ? `Coupon ${coupon.code} enabled.` : `Coupon ${coupon.code} paused.`)
  }
}

const confirmEndEarly = (coupon: CouponDto) => {
  targetCoupon.value = coupon
  endDialog.value = true
}

const endCouponEarly = async () => {
  if (!targetCoupon.value) return
  const res = await couponService.endEarly(targetCoupon.value.id)
  if (res.isSuccess) {
    endDialog.value = false
    toast.success(`Coupon ${targetCoupon.value.code} moved to Exhausted Codes. You can now reuse this code.`)
    await loadCoupons()
  }
}

const confirmDelete = (coupon: CouponDto) => {
  targetCoupon.value = coupon
  deleteDialog.value = true
}

const deleteCoupon = async () => {
  if (!targetCoupon.value) return
  const res = await couponService.remove(targetCoupon.value.id)
  if (res.isSuccess) {
    deleteDialog.value = false
    toast.success('Coupon deleted.')
    await loadCoupons()
  }
}

const formatDate = (iso: string | null) => {
  if (!iso) return 'No expiry'
  return new Date(iso).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  })
}

watch(
  () => route.query.reuseCode,
  (reuseCode) => {
    if (typeof reuseCode === 'string' && reuseCode.trim()) {
      form.value.code = reuseCode.trim().toUpperCase()
    }
  },
  { immediate: true }
)

onMounted(loadCoupons)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="theme_heading mb-1">Active Coupons</h2>
          <p class="text-muted mb-0">Create promo codes and manage currently active campaigns.</p>
        </div>
        <div class="d-flex gap-2 flex-wrap">
          <RouterLink :to="{ name: router_names.admin_coupon_list }" class="btn btn-primary btn-sm px-3">
            <FontAwesomeIcon icon="ticket" class="me-1" />Active ({{ activeCount }})
          </RouterLink>
          <RouterLink
            :to="{ name: router_names.admin_coupon_exhausted_list }"
            class="btn btn-outline-primary btn-sm px-3"
          >
            <FontAwesomeIcon icon="clock-rotate-left" class="me-1" />Exhausted Codes ({{ exhaustedCount }})
          </RouterLink>
        </div>
      </div>

      <form class="theme_card p-3 p-md-4 mb-4" @submit.prevent="createCoupon">
        <h5 class="theme_heading mb-3">Create New Coupon</h5>
        <div v-if="errors.modelOnly" class="theme_notice_danger small mb-3">{{ errors.modelOnly }}</div>
        <div class="row g-3 align-items-start">
          <div class="col-md-4">
            <TextBox v-model="form.code" placeholder="Code (e.g. WELCOME15)" :errorMessage="errors.code" />
          </div>
          <div class="col-md-4">
            <v-select
              v-model="form.discountType"
              :items="discountTypeOptions"
              item-title="title"
              item-value="value"
              label="Discount Type"
              density="comfortable"
            />
          </div>
          <div class="col-md-4">
            <TextBox
              v-model="form.discountValue"
              type="number"
              :placeholder="
                form.discountType === CouponDiscountType.Percentage ? 'Discount (%)' : 'Discount Amount ($)'
              "
              :errorMessage="errors.discountValue"
            />
          </div>
          <div class="col-md-4">
            <TextBox
              v-model="form.minimumOrderAmount"
              type="number"
              placeholder="Min. Subtotal ($ - Optional)"
              :errorMessage="errors.minimumOrderAmount"
            />
          </div>
          <div v-if="form.discountType === CouponDiscountType.Percentage" class="col-md-4">
            <TextBox
              v-model="form.maxDiscountAmount"
              type="number"
              placeholder="Max Discount Cap ($ - Optional)"
              :errorMessage="errors.maxDiscountAmount"
            />
          </div>
          <div class="col-md-4">
            <TextBox
              v-model="form.usageLimit"
              type="number"
              placeholder="Total Usage Limit (Optional)"
              :errorMessage="errors.usageLimit"
            />
          </div>
          <div class="col-md-4">
            <label class="form-label small text-muted mb-1">Expiration Date (Optional)</label>
            <input v-model="form.expiresAt" type="date" class="form-control" />
            <span v-if="errors.expiresAt" class="text-danger small">{{ errors.expiresAt }}</span>
          </div>
          <div class="col-12 d-flex justify-content-end">
            <button type="submit" class="btn btn-primary px-4" :disabled="uiStore.isLoading">
              <FontAwesomeIcon icon="plus" class="me-2" />Create Coupon
            </button>
          </div>
        </div>
      </form>

      <div class="theme_card p-3 p-md-4">
        <h5 class="theme_heading mb-3">Active & Usable Coupons</h5>
        <div v-if="coupons.length === 0 && !uiStore.isLoading" class="text-muted py-3">
          No active coupons right now. Once a coupon reaches its usage limit or expires, it moves automatically to
          <RouterLink :to="{ name: router_names.admin_coupon_exhausted_list }">Exhausted Codes</RouterLink>.
        </div>
        <div v-else class="table-responsive">
          <table class="table table-hover align-middle mb-0">
            <thead>
              <tr>
                <th>Code</th>
                <th>Discount</th>
                <th>Conditions</th>
                <th>Usage</th>
                <th>Expires</th>
                <th>Enabled</th>
                <th class="text-end">Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="c in coupons" :key="c.id">
                <td>
                  <span class="theme_badge fw-semibold">{{ c.code }}</span>
                </td>
                <td class="fw-medium">
                  <span v-if="c.discountType === CouponDiscountType.Percentage">
                    {{ c.discountValue }}% OFF
                    <span v-if="c.maxDiscountAmount" class="small text-muted d-block">
                      Up to ${{ c.maxDiscountAmount }}
                    </span>
                  </span>
                  <span v-else>${{ c.discountValue }} OFF</span>
                </td>
                <td class="small text-muted">
                  {{ c.minimumOrderAmount ? `Min. $${c.minimumOrderAmount}` : 'No minimum' }}
                </td>
                <td class="small">{{ c.usedCount }} / {{ c.usageLimit ?? '∞' }}</td>
                <td class="small">{{ formatDate(c.expiresAt) }}</td>
                <td>
                  <div class="form-check form-switch m-0">
                    <input
                      class="form-check-input"
                      type="checkbox"
                      role="switch"
                      :checked="c.isActive"
                      @change="toggleCoupon(c)"
                    />
                  </div>
                </td>
                <td class="text-end">
                  <div class="d-inline-flex gap-1">
                    <button
                      type="button"
                      class="btn btn-outline-secondary btn-sm"
                      title="End campaign & move to Exhausted Codes"
                      @click="confirmEndEarly(c)"
                    >
                      End
                    </button>
                    <button
                      type="button"
                      class="btn btn-outline-danger btn-sm"
                      title="Delete coupon"
                      @click="confirmDelete(c)"
                    >
                      <FontAwesomeIcon icon="trash" />
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <div v-if="totalPage > 1" class="mt-3">
          <v-pagination
            v-model="page"
            :length="totalPage"
            :total-visible="5"
            density="comfortable"
            @update:modelValue="paginationChange"
          />
        </div>
      </div>
    </div>
  </DashboardLayout>

  <v-dialog v-model="endDialog" max-width="460" width="95%">
    <v-card title="End Coupon Campaign">
      <v-card-text>
        End <strong>{{ targetCoupon?.code }}</strong> now and archive it under <strong>Exhausted Codes</strong>? Its
        usage history will be preserved and you will immediately be able to create a new coupon with the same code.
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="endDialog = false" />
        <v-btn
          text="End Campaign"
          color="primary"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="endCouponEarly"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="deleteDialog" max-width="440" width="95%">
    <v-card title="Delete Coupon">
      <v-card-text>
        Are you sure you want to delete coupon <strong>{{ targetCoupon?.code }}</strong>?
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="deleteDialog = false" />
        <v-btn
          text="Delete"
          color="error"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="deleteCoupon"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
