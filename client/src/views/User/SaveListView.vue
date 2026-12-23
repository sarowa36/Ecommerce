<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { useToast } from 'vue-toastification'
import { VDialog, VCard, VCardText, VSpacer, VCardActions, VBtn } from 'vuetify/components'
import { DashboardLayout } from '@/components/dashboard'
import { CustomerSaveComponent } from '@/components/customerSaveComponent'
import TextBox from '@/components/TextBox.vue'
import { customerSaveService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import type { ApiErrorMap, CustomerSave } from '@/types'

const toast = useToast()
const uiStore = useUiStore()

const lists = ref<CustomerSave[]>([])
const showCreateDialog = ref(false)
const showEditDialog = ref(false)
const showDeleteDialog = ref(false)

const createName = ref('')
const createErrors = ref<ApiErrorMap>({})

const editingList = ref<CustomerSave | null>(null)
const editName = ref('')
const editErrors = ref<ApiErrorMap>({})

const deletingList = ref<CustomerSave | null>(null)

const loadLists = async () => {
  const response = await customerSaveService.getList()
  if (response.isSuccess && Array.isArray(response.data)) {
    lists.value = response.data
  }
}

const openCreateDialog = () => {
  createName.value = ''
  createErrors.value = {}
  showCreateDialog.value = true
}

const createList = async () => {
  createErrors.value = {}
  const response = await customerSaveService.create({ name: createName.value })
  if (response.isSuccess) {
    toast.success('List created successfully.')
    showCreateDialog.value = false
    await loadLists()
  } else {
    createErrors.value = response.data || {}
  }
}

const openEditDialog = (save: CustomerSave) => {
  editingList.value = save
  editName.value = save.name
  editErrors.value = {}
  showEditDialog.value = true
}

const updateList = async () => {
  if (!editingList.value) return
  editErrors.value = {}
  const response = await customerSaveService.update({
    id: editingList.value.id,
    name: editName.value
  })
  if (response.isSuccess) {
    toast.success('List updated successfully.')
    showEditDialog.value = false
    await loadLists()
  } else {
    editErrors.value = response.data || {}
  }
}

const openDeleteDialog = (save: CustomerSave) => {
  deletingList.value = save
  showDeleteDialog.value = true
}

const confirmDeleteList = async () => {
  if (!deletingList.value) return
  const response = await customerSaveService.remove(deletingList.value.id)
  if (response.isSuccess) {
    toast.success('List deleted successfully.')
    showDeleteDialog.value = false
    await loadLists()
  }
}

onMounted(loadLists)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="text_theme mb-1">My Saved Lists</h2>
          <p class="text-muted mb-0">Organize your favorite products into custom collections.</p>
        </div>
        <button type="button" class="btn btn-outline-primary" @click="openCreateDialog">
          <FontAwesomeIcon icon="plus" class="me-2" />Create List
        </button>
      </div>

      <div v-if="lists.length === 0 && !uiStore.isLoading" class="theme_border bg-white p-5 text-center">
        <FontAwesomeIcon icon="bookmark" class="fs-1 text_theme mb-3" />
        <h5 class="text_theme">No saved lists yet</h5>
        <p class="text-muted mb-3">Create your first list to start bookmarking products you love.</p>
        <button type="button" class="btn btn-primary" @click="openCreateDialog">Create Your First List</button>
      </div>

      <div v-else class="row g-3">
        <div v-for="save in lists" :key="save.id" class="col-md-6">
          <CustomerSaveComponent
            :value="save"
            @edit="openEditDialog"
            @delete="openDeleteDialog"
          />
        </div>
      </div>
    </div>
  </DashboardLayout>

  <v-dialog v-model="showCreateDialog" max-width="480" width="95%">
    <v-card title="Create New List">
      <v-card-text>
        <TextBox
          v-model="createName"
          placeholder="List Name"
          :errorMessage="createErrors.name"
          @pressEnter="createList"
        />
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showCreateDialog = false" />
        <v-btn text="Create" color="primary" :loading="uiStore.isLoading" @click="createList" />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="showEditDialog" max-width="480" width="95%">
    <v-card title="Rename List">
      <v-card-text>
        <TextBox
          v-model="editName"
          placeholder="List Name"
          :errorMessage="editErrors.name"
          @pressEnter="updateList"
        />
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showEditDialog = false" />
        <v-btn text="Save" color="primary" :loading="uiStore.isLoading" @click="updateList" />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="showDeleteDialog" max-width="460" width="95%">
    <v-card title="Delete List">
      <v-card-text>
        Are you sure you want to permanently delete <strong>{{ deletingList?.name }}</strong>?
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showDeleteDialog = false" />
        <v-btn text="Delete" color="red" :loading="uiStore.isLoading" @click="confirmDeleteList" />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
