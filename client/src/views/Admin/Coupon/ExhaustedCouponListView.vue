<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VDialog, VCard, VCardText, VCardActions, VSpacer, VBtn, VPagination } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { DashboardLayout } from '@/components/dashboard'
import { couponService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'
import { CouponDiscountType, type CouponDto } from '@/types'

const pageSize = 20
const toast = useToast()
const uiStore = useUiStore()

const coupons = ref<CouponDto[]>([])
const page = ref(1)
const totalPage = ref(1)
const activeCount = ref(0)
const exhaustedCount = ref(0)

const deleteDialog = ref(false)
const deletingCoupon = ref<CouponDto | null>(null)

const loadExhaustedCoupons = async () => {
  const res = await couponService.getAdminList({
    exhausted: true,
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
  await loadExhaustedCoupons()
}

const confirmDelete = (coupon: CouponDto) => {
  deletingCoupon.value = coupon
  deleteDialog.value = true
}

const deleteCoupon = async () => {
  if (!deletingCoupon.value) return
  const res = await couponService.remove(deletingCoupon.value.id)
  if (res.isSuccess) {
    deleteDialog.value = false
    toast.success('Archived coupon deleted.')
    if (coupons.value.length === 1 && page.value > 1) {
      page.value -= 1
    }
    await loadExhaustedCoupons()
  }
}

const formatDate = (iso: string | null) => {
  if (!iso) return '-'
  return new Date(iso).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  })
}

onMounted(loadExhaustedCoupons)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="theme_heading mb-1">Exhausted & Expired Codes</h2>
          <p class="text-muted mb-0">
            Completed or expired coupon campaigns. You can freely create new campaigns reusing any code listed here.
          </p>
        </div>
        <div class="d-flex gap-2 flex-wrap">
          <RouterLink :to="{ name: router_names.admin_coupon_list }" class="btn btn-outline-primary btn-sm px-3">
            <FontAwesomeIcon icon="ticket" class="me-1" />Active ({{ activeCount }})
          </RouterLink>
          <RouterLink :to="{ name: router_names.admin_coupon_exhausted_list }" class="btn btn-primary btn-sm px-3">
            <FontAwesomeIcon icon="clock-rotate-left" class="me-1" />Exhausted Codes ({{ exhaustedCount }})
          </RouterLink>
        </div>
      </div>

      <div class="theme_card p-3 p-md-4">
        <div v-if="coupons.length === 0 && !uiStore.isLoading" class="text-center text-muted py-5">
          <FontAwesomeIcon icon="clock-rotate-left" class="fs-2 text_theme mb-2 opacity-75" />
          <h6 class="theme_heading">No exhausted coupons yet</h6>
          <p class="small mb-0">
            Coupons automatically appear here once their usage limit is reached, their expiration date passes, or you
            end them early.
          </p>
        </div>

        <div v-else class="table-responsive">
          <table class="table table-hover align-middle mb-0">
            <thead>
              <tr>
                <th>Code</th>
                <th>Discount</th>
                <th>Total Used</th>
                <th>Reason</th>
                <th>Created</th>
                <th class="text-end">Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="c in coupons" :key="c.id">
                <td>
                  <span class="badge bg-secondary-subtle text-secondary-emphasis border border-secondary-subtle px-2 py-1">
                    {{ c.code }}
                  </span>
                </td>
                <td class="fw-medium">
                  <span v-if="c.discountType === CouponDiscountType.Percentage">
                    {{ c.discountValue }}% OFF
                    <span v-if="c.maxDiscountAmount" class="small text-muted d-block">
                      Cap: ${{ c.maxDiscountAmount }}
                    </span>
                  </span>
                  <span v-else>${{ c.discountValue }} OFF</span>
                </td>
                <td class="small fw-medium">{{ c.usedCount }} / {{ c.usageLimit ?? '∞' }}</td>
                <td class="small text-muted">{{ c.exhaustedReason || 'Ended / Expired' }}</td>
                <td class="small text-muted">{{ formatDate(c.createDate) }}</td>
                <td class="text-end">
                  <div class="d-inline-flex gap-1">
                    <RouterLink
                      :to="{ name: router_names.admin_coupon_list, query: { reuseCode: c.code } }"
                      class="btn btn-outline-primary btn-sm"
                      title="Create a new active coupon with this code"
                    >
                      <FontAwesomeIcon icon="rotate-right" class="me-1" />Reuse Code
                    </RouterLink>
                    <button
                      type="button"
                      class="btn btn-outline-danger btn-sm"
                      title="Delete archived record"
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

  <v-dialog v-model="deleteDialog" max-width="440" width="95%">
    <v-card title="Delete Archived Coupon">
      <v-card-text>
        Delete this historical record for <strong>{{ deletingCoupon?.code }}</strong>?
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
