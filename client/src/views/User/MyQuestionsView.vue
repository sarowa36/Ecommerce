<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VPagination } from 'vuetify/components'
import { DashboardLayout } from '@/components/dashboard'
import { questionService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'
import type { UserProductQuestionDto } from '@/types'

const pageSize = 20
const uiStore = useUiStore()
const questions = ref<UserProductQuestionDto[]>([])
const page = ref(1)
const totalPage = ref(0)

const formatDate = (iso: string | null) => {
  if (!iso) return ''
  return new Date(iso).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  })
}

const loadMyQuestions = async () => {
  const res = await questionService.getMyQuestions(page.value, pageSize)
  if (res.isSuccess && res.data && Array.isArray(res.data.values)) {
    questions.value = res.data.values
    totalPage.value = Math.ceil((res.data.count || 0) / pageSize)
  } else {
    questions.value = []
    totalPage.value = 0
  }
}

const paginationChange = async (newPage: number) => {
  page.value = newPage
  await loadMyQuestions()
}

onMounted(loadMyQuestions)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="theme_heading mb-1">My Questions</h2>
      <p class="text-muted mb-4">Questions you have asked about products and seller replies.</p>

      <div v-if="questions.length === 0 && !uiStore.isLoading" class="theme_card p-5 text-center">
        <FontAwesomeIcon icon="circle-question" class="fs-1 text_theme mb-3" />
        <h5 class="theme_heading">No questions asked yet</h5>
        <p class="text-muted mb-3">Have a question about a product? Visit any product page to ask the seller.</p>
        <RouterLink :to="{ name: router_names.shop }" class="btn btn-primary">Browse Products</RouterLink>
      </div>

      <div v-else class="d-flex flex-column gap-3">
        <div v-for="q in questions" :key="q.id" class="theme_card p-3 p-md-4">
          <div class="d-flex align-items-center justify-content-between flex-wrap gap-2 mb-3">
            <RouterLink
              :to="{ name: router_names.product, params: { id: q.productId } }"
              class="d-flex align-items-center gap-3 text_theme fw-semibold"
            >
              <img
                v-if="q.productImage"
                :src="q.productImage"
                :alt="q.productName"
                class="question_product_img"
              />
              <span>{{ q.productName }}</span>
            </RouterLink>
            <span :class="q.answerText ? 'theme_badge' : 'theme_badge_warn'">
              {{ q.answerText ? 'Answered' : 'Waiting for Answer' }}
            </span>
          </div>

          <div class="theme_bg_3 p-3 mb-2">
            <div class="small text-muted mb-1">Asked on {{ formatDate(q.createDate) }}</div>
            <div>{{ q.questionText }}</div>
          </div>

          <div v-if="q.answerText" class="answer_box p-3">
            <div class="small fw-semibold text_theme mb-1">
              Seller Answer <span v-if="q.answeredAt" class="fw-normal text-muted">· {{ formatDate(q.answeredAt) }}</span>
            </div>
            <div>{{ q.answerText }}</div>
          </div>
        </div>

        <div v-if="totalPage > 1" class="mt-2">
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
</template>

<style scoped>
.question_product_img {
  width: 48px;
  height: 48px;
  object-fit: cover;
  border-radius: 4px;
}

.answer_box {
  background-color: var(--fifth-color);
  border-left: 3px solid var(--first-color);
}
</style>
