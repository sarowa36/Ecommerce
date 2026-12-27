<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { useToast } from 'vue-toastification'
import { VDialog, VCard, VCardText, VSpacer, VCardActions, VBtn } from 'vuetify/components'
import { DashboardLayout } from '@/components/dashboard'
import TextBox from '@/components/TextBox.vue'
import { customerSaveService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'
import type { ApiErrorMap, CustomerSave, CustomerSaveItem } from '@/types'

const route = useRoute()
const router = useRouter()
const toast = useToast()
const uiStore = useUiStore()

const saveList = ref<CustomerSave | null>(null)
const showEditDialog = ref(false)
const showDeleteListDialog = ref(false)
const showDeleteItemDialog = ref(false)

const editName = ref('')
const editErrors = ref<ApiErrorMap>({})
const itemToDelete = ref<CustomerSaveItem | null>(null)

const loadSave = async () => {
  const id = Number(route.params.id)
  if (!id) {
    router.push({ name: router_names.user_savelist })
    return
  }
  const response = await customerSaveService.getById(id)
  if (response.isSuccess && response.data) {
    saveList.value = response.data
  } else {
    router.push({ name: router_names.user_savelist })
  }
}

const openEditDialog = () => {
  if (!saveList.value) return
  editName.value = saveList.value.name
  editErrors.value = {}
  showEditDialog.value = true
}

const updateList = async () => {
  if (!saveList.value) return
  editErrors.value = {}
  const response = await customerSaveService.update({
    id: saveList.value.id,
    name: editName.value
  })
  if (response.isSuccess) {
    toast.success('List updated successfully.')
    showEditDialog.value = false
    await loadSave()
  } else {
    editErrors.value = response.data || {}
  }
}

const deleteSaveList = async () => {
  if (!saveList.value) return
  const response = await customerSaveService.remove(saveList.value.id)
  if (response.isSuccess) {
    toast.success('List deleted successfully.')
    showDeleteListDialog.value = false
    router.push({ name: router_names.user_savelist })
  }
}

const askDeleteItem = (item: CustomerSaveItem) => {
  itemToDelete.value = item
  showDeleteItemDialog.value = true
}

const confirmDeleteItem = async () => {
  if (!saveList.value || !itemToDelete.value) return
  const response = await customerSaveService.removeItem(saveList.value.id, itemToDelete.value.product.id)
  if (response.isSuccess) {
    toast.success('Product removed from list.')
    showDeleteItemDialog.value = false
    await loadSave()
  }
}

onMounted(loadSave)
watch(() => route.params.id, loadSave)
</script>

<template>
  <DashboardLayout>
    <div v-if="saveList" class="ps-lg-3 pt-4">
      <div class="mb-3">
        <RouterLink :to="{ name: router_names.user_savelist }" class="small text-muted">
          <FontAwesomeIcon icon="arrow-left" class="me-1" />Back to My Lists
        </RouterLink>
      </div>

      <div class="row align-items-center g-3">
        <div class="col-md-6">
          <h2 class="theme_heading mb-1">{{ saveList.name }}</h2>
          <div class="text-muted small">
            {{ saveList.items.length }} {{ saveList.items.length === 1 ? 'product' : 'products' }}
          </div>
        </div>
        <div class="col-md-6 savelist_actions">
          <button type="button" class="btn btn-outline-primary btn-sm px-3" @click="openEditDialog">
            <FontAwesomeIcon icon="pen" class="me-2" />Edit List
          </button>
          <button type="button" class="btn btn-outline-danger btn-sm px-3" @click="showDeleteListDialog = true">
            <FontAwesomeIcon icon="trash" class="me-2" />Delete List
          </button>
        </div>
      </div>

      <hr class="my-4" />

      <div v-if="saveList.items.length === 0" class="theme_border bg-white p-5 text-center">
        <p class="text-muted mb-3">This list has no products yet.</p>
        <RouterLink :to="{ name: router_names.shop }" class="btn btn-primary">Browse Shop</RouterLink>
      </div>

      <div v-else class="d-flex flex-column gap-3">
        <div
          v-for="item in saveList.items"
          :key="item.id"
          class="save_product theme_border bg-white p-3"
        >
          <RouterLink :to="{ name: router_names.product, params: { id: item.product.id } }">
            <img
              :src="item.product.images?.[0] || '/logo.svg'"
              :alt="item.product.name"
              class="save_product_img"
            />
          </RouterLink>
          <div class="save_product_info">
            <RouterLink
              :to="{ name: router_names.product, params: { id: item.product.id } }"
              class="h5 text_theme d-block mb-1"
            >
              {{ item.product.name }}
            </RouterLink>
            <div v-if="item.product.price != null" class="d-flex align-items-center flex-wrap gap-2">
              <span class="fw-semibold text_theme">${{ item.product.price }}</span>
              <del
                v-if="item.product.compareAtPrice && item.product.compareAtPrice > item.product.price"
                class="small text-muted"
              >
                ${{ item.product.compareAtPrice }}
              </del>
              <span
                v-if="item.product.stock !== undefined && item.product.stock <= 0"
                class="badge bg-danger-subtle text-danger border border-danger-subtle"
              >
                Out of Stock
              </span>
            </div>
          </div>
          <div class="save_product_actions">
            <RouterLink
              :to="{ name: router_names.product, params: { id: item.product.id } }"
              class="btn btn-outline-primary btn-sm"
            >
              View Product
            </RouterLink>
            <button
              type="button"
              class="btn btn-outline-danger btn-sm"
              @click="askDeleteItem(item)"
            >
              Remove
            </button>
          </div>
        </div>
      </div>
    </div>
  </DashboardLayout>

  <v-dialog v-model="showEditDialog" max-width="480" width="95%">
    <v-card title="Edit List">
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

  <v-dialog v-model="showDeleteListDialog" max-width="460" width="95%">
    <v-card title="Delete List">
      <v-card-text>
        This <u>list</u> will be deleted forever. Are you sure?
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showDeleteListDialog = false" />
        <v-btn text="Delete" color="error" :loading="uiStore.isLoading" @click="deleteSaveList" />
      </v-card-actions>
    </v-card>
  </v-dialog>

  <v-dialog v-model="showDeleteItemDialog" max-width="460" width="95%">
    <v-card title="Remove Product">
      <v-card-text>
        Remove <strong>{{ itemToDelete?.product.name }}</strong> from this list?
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="showDeleteItemDialog = false" />
        <v-btn text="Remove" color="error" :loading="uiStore.isLoading" @click="confirmDeleteItem" />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped>
.save_product {
  display: grid;
  grid-template-columns: 110px 1fr 190px;
  gap: 20px;
  align-items: center;
  border-radius: var(--bs-border-radius);
}

.save_product_img {
  aspect-ratio: 1;
  width: 100%;
  object-fit: cover;
  border-radius: var(--bs-border-radius);
}

.save_product_actions {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.savelist_actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  flex-wrap: wrap;
}

@media (max-width: 768px) {
  .save_product {
    grid-template-columns: 90px 1fr;
  }

  .save_product_actions {
    grid-column: 1 / -1;
    flex-direction: row;
  }

  .save_product_actions > * {
    flex: 1;
  }

  .savelist_actions {
    justify-content: flex-start;
  }
}
</style>
