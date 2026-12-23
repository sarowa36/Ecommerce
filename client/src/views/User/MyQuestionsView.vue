<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { DashboardLayout } from '@/components/dashboard'
import { questionService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'
import type { UserProductQuestionDto } from '@/types'

const uiStore = useUiStore()
const questions = ref<UserProductQuestionDto[]>([])

const formatDate = (iso: string | null) => {
  if (!iso) return ''
  return new Date(iso).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  })
}

onMounted(async () => {
  const res = await questionService.getMyQuestions()
  if (res.isSuccess && Array.isArray(res.data)) {
    questions.value = res.data
  }
})
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="text_theme mb-1">My Questions</h2>
      <p class="text-muted mb-4">Questions you have asked about products and seller replies.</p>

      <div v-if="questions.length === 0 && !uiStore.isLoading" class="theme_border bg-white p-5 text-center">
        <FontAwesomeIcon icon="circle-question" class="fs-1 text_theme mb-3" />
        <h5 class="text_theme">No questions asked yet</h5>
        <p class="text-muted mb-3">Have a question about a product? Visit any product page to ask the seller.</p>
        <RouterLink :to="{ name: router_names.shop }" class="btn btn-primary">Browse Products</RouterLink>
      </div>

      <div v-else class="d-flex flex-column gap-3">
        <div v-for="q in questions" :key="q.id" class="theme_border bg-white p-3 p-md-4 rounded">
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
            <span
              class="badge"
              :class="q.answerText ? 'bg-success-subtle text-success border border-success-subtle' : 'bg-warning-subtle text-warning-emphasis border border-warning-subtle'"
            >
              {{ q.answerText ? 'Answered' : 'Waiting for Answer' }}
            </span>
          </div>

          <div class="theme_bg_3 p-3 rounded mb-2">
            <div class="small text-muted mb-1">Asked on {{ formatDate(q.createDate) }}</div>
            <div>{{ q.questionText }}</div>
          </div>

          <div v-if="q.answerText" class="answer_box p-3 rounded">
            <div class="small fw-semibold text_theme mb-1">
              Seller Answer <span v-if="q.answeredAt" class="fw-normal text-muted">· {{ formatDate(q.answeredAt) }}</span>
            </div>
            <div>{{ q.answerText }}</div>
          </div>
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
