<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { useToast } from 'vue-toastification'
import { VDialog, VCard, VCardText, VCardActions, VSpacer, VBtn, VPagination } from 'vuetify/components'
import { DashboardLayout } from '@/components/dashboard'
import { contactService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import type { ContactMessageDto } from '@/types'

const pageSize = 20
const toast = useToast()
const uiStore = useUiStore()

const messages = ref<ContactMessageDto[]>([])
const page = ref(1)
const totalPage = ref(0)
const showDeleteDialog = ref(false)
const deletingMessage = ref<ContactMessageDto | null>(null)

const loadMessages = async () => {
  const res = await contactService.getAdminList(page.value, pageSize)
  if (res.isSuccess && res.data && Array.isArray(res.data.values)) {
    messages.value = res.data.values
    totalPage.value = Math.ceil((res.data.count || 0) / pageSize)
  } else {
    messages.value = []
    totalPage.value = 0
  }
}

const paginationChange = async (newPage: number) => {
  page.value = newPage
  await loadMessages()
}

const markAsRead = async (msg: ContactMessageDto) => {
  const res = await contactService.markAsRead(msg.id)
  if (res.isSuccess) {
    msg.isRead = true
    toast.success('Marked as read.')
  }
}

const openDeleteDialog = (msg: ContactMessageDto) => {
  deletingMessage.value = msg
  showDeleteDialog.value = true
}

const confirmDelete = async () => {
  if (!deletingMessage.value) return
  const res = await contactService.remove(deletingMessage.value.id)
  if (res.isSuccess) {
    toast.success('Message deleted.')
    showDeleteDialog.value = false
    if (messages.value.length === 1 && page.value > 1) {
      page.value -= 1
    }
    await loadMessages()
  }
}

const formatDate = (iso: string) =>
  new Date(iso).toLocaleString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })

onMounted(loadMessages)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="theme_heading mb-1">Contact Messages</h2>
      <p class="text-muted mb-4">Customer messages submitted via the Contact Us page.</p>

      <div v-if="messages.length === 0 && !uiStore.isLoading" class="theme_card p-5 text-center text-muted">
        No contact messages yet.
      </div>

      <div v-else class="d-flex flex-column gap-3">
        <div
          v-for="msg in messages"
          :key="msg.id"
          class="theme_card p-3 p-md-4"
          :class="{ unread_card: !msg.isRead }"
        >
          <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-2">
            <div>
              <div class="d-flex align-items-center gap-2">
                <h5 class="theme_heading mb-0">{{ msg.subject }}</h5>
                <span v-if="!msg.isRead" class="theme_badge_solid">New</span>
              </div>
              <div class="small text-muted mt-1">
                {{ msg.name }} {{ msg.surname }} · {{ msg.email }}
                <span v-if="msg.phone"> · {{ msg.phone }}</span>
                · {{ formatDate(msg.createDate) }}
              </div>
            </div>
            <div class="d-flex gap-2">
              <button
                v-if="!msg.isRead"
                type="button"
                class="btn btn-outline-primary btn-sm"
                @click="markAsRead(msg)"
              >
                <FontAwesomeIcon icon="check" class="me-1" />Mark Read
              </button>
              <button type="button" class="btn btn-outline-danger btn-sm" @click="openDeleteDialog(msg)">
                <FontAwesomeIcon icon="trash" />
              </button>
            </div>
          </div>
          <p class="mb-0 mt-2 white-space-pre-line">{{ msg.message }}</p>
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

  <v-dialog v-model="showDeleteDialog" max-width="460" width="95%">
    <v-card title="Delete Message">
      <v-card-text>Are you sure you want to delete this message?</v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showDeleteDialog = false" />
        <v-btn text="Delete" color="error" :loading="uiStore.isLoading" @click="confirmDelete" />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped>
.unread_card {
  border-left: 4px solid var(--first-color);
}
</style>
