<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { useToast } from 'vue-toastification'
import { VDialog, VCard, VCardText, VCardActions, VSpacer, VBtn, VPagination } from 'vuetify/components'
import { DashboardLayout } from '@/components/dashboard'
import { questionService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'
import type { AdminProductQuestionDto, ApiErrorMap } from '@/types'

const pageSize = 20
const toast = useToast()
const uiStore = useUiStore()

const questions = ref<AdminProductQuestionDto[]>([])
const onlyUnanswered = ref(false)
const page = ref(1)
const totalPage = ref(0)

const showAnswerDialog = ref(false)
const showDeleteDialog = ref(false)
const selectedQuestion = ref<AdminProductQuestionDto | null>(null)
const answerText = ref('')
const errors = ref<ApiErrorMap>({})

const loadQuestions = async () => {
  const res = await questionService.getAdminList(onlyUnanswered.value, page.value, pageSize)
  if (res.isSuccess && res.data && Array.isArray(res.data.values)) {
    questions.value = res.data.values
    totalPage.value = Math.ceil((res.data.count || 0) / pageSize)
  } else {
    questions.value = []
    totalPage.value = 0
  }
}

const onToggleUnanswered = async () => {
  page.value = 1
  await loadQuestions()
}

const paginationChange = async (newPage: number) => {
  page.value = newPage
  await loadQuestions()
}

const openAnswerDialog = (q: AdminProductQuestionDto) => {
  selectedQuestion.value = q
  answerText.value = q.answerText || ''
  errors.value = {}
  showAnswerDialog.value = true
}

const submitAnswer = async () => {
  if (!selectedQuestion.value) return
  errors.value = {}
  const res = await questionService.answer({
    id: selectedQuestion.value.id,
    answerText: answerText.value
  })
  if (res.isSuccess) {
    toast.success('Answer saved successfully.')
    showAnswerDialog.value = false
    await loadQuestions()
  } else {
    errors.value = res.data || {}
  }
}

const openDeleteDialog = (q: AdminProductQuestionDto) => {
  selectedQuestion.value = q
  showDeleteDialog.value = true
}

const confirmDelete = async () => {
  if (!selectedQuestion.value) return
  const res = await questionService.remove(selectedQuestion.value.id)
  if (res.isSuccess) {
    toast.success('Question deleted.')
    showDeleteDialog.value = false
    if (questions.value.length === 1 && page.value > 1) {
      page.value -= 1
    }
    await loadQuestions()
  }
}

const formatDate = (iso: string | null) => {
  if (!iso) return ''
  return new Date(iso).toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' })
}

onMounted(loadQuestions)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="theme_heading mb-1">Product Questions</h2>
          <p class="text-muted mb-0">Answer customer inquiries about your products.</p>
        </div>
        <div class="form-check form-switch">
          <input
            id="unansweredSwitch"
            v-model="onlyUnanswered"
            class="form-check-input"
            type="checkbox"
            @change="onToggleUnanswered"
          />
          <label class="form-check-label" for="unansweredSwitch">Unanswered only</label>
        </div>
      </div>

      <div v-if="questions.length === 0 && !uiStore.isLoading" class="theme_card p-5 text-center text-muted">
        No product questions found.
      </div>

      <div v-else class="d-flex flex-column gap-3">
        <div v-for="q in questions" :key="q.id" class="theme_card p-3 p-md-4">
          <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-2">
            <div>
              <RouterLink
                :to="{ name: router_names.product, params: { id: q.productId } }"
                class="fw-semibold text_theme"
              >
                {{ q.productName }}
              </RouterLink>
              <div class="small text-muted">
                Asked by {{ q.userName }} ({{ q.userEmail }}) · {{ formatDate(q.createDate) }}
              </div>
            </div>
            <div class="d-flex gap-2">
              <button type="button" class="btn btn-outline-primary btn-sm" @click="openAnswerDialog(q)">
                <FontAwesomeIcon icon="reply" class="me-1" />{{ q.answerText ? 'Edit Answer' : 'Answer' }}
              </button>
              <button type="button" class="btn btn-outline-danger btn-sm" @click="openDeleteDialog(q)">
                <FontAwesomeIcon icon="trash" />
              </button>
            </div>
          </div>

          <div class="theme_bg_3 p-3 mb-2">{{ q.questionText }}</div>

          <div v-if="q.answerText" class="answer_box p-3">
            <div class="small fw-semibold text_theme mb-1">
              Answer · {{ formatDate(q.answeredAt) }}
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

  <v-dialog v-model="showAnswerDialog" max-width="560" width="95%">
    <v-card title="Answer Product Question">
      <v-card-text>
        <div class="small text-muted mb-2">Question:</div>
        <div class="theme_bg_3 p-2 rounded mb-3">{{ selectedQuestion?.questionText }}</div>
        <label class="form-label fw-medium">Your Answer</label>
        <textarea v-model="answerText" class="form-control" rows="4" placeholder="Write your answer..."></textarea>
        <div v-if="errors.answerText" class="text-danger small mt-1">{{ errors.answerText }}</div>
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showAnswerDialog = false" />
        <v-btn text="Save Answer" color="primary" :loading="uiStore.isLoading" @click="submitAnswer" />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="showDeleteDialog" max-width="460" width="95%">
    <v-card title="Delete Question">
      <v-card-text>Are you sure you want to delete this customer question?</v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showDeleteDialog = false" />
        <v-btn text="Delete" color="error" :loading="uiStore.isLoading" @click="confirmDelete" />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped>
.answer_box {
  background-color: var(--fifth-color);
  border-left: 3px solid var(--first-color);
}
</style>
