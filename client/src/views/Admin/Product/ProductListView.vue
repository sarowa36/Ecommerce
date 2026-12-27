<script setup lang="ts">
import { ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VDialog, VCard, VCardText, VCardActions, VSpacer, VBtn } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { DashboardLayout } from '@/components/dashboard/'
import { router_names } from '@/router'
import { productService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import type { ProductListItem } from '@/types'

const route = useRoute()
const router = useRouter()
const toast = useToast()
const uiStore = useUiStore()

const initiated = ref(false)
const itemsPerPage = ref(Number(route.query.itemsPerPage) || 20)
const page = ref(Number(route.query.page) || 1)
const serverItems = ref<ProductListItem[]>([])
const totalItems = ref(0)
const toggleDeleteDialog = ref(false)
const deletingProductId = ref<string | number | null>(null)

const headers = [
  { title: 'Image', key: 'image', align: 'center' as const, sortable: false },
  { title: 'Name', key: 'name', align: 'center' as const },
  { title: 'Price', key: 'price', align: 'center' as const },
  { title: 'Stock', key: 'stock', align: 'center' as const },
  { title: 'Rating', key: 'rating', align: 'center' as const, sortable: false },
  { title: 'Actions', key: 'actions', align: 'center' as const, sortable: false }
]

const fetchProducts = async (
  targetPage = page.value,
  targetPerPage = itemsPerPage.value,
  sortByKey?: string,
  sortByOrder?: string
) => {
  const safePage = Math.max(1, Number(targetPage) || 1)
  const safePerPage = Number(targetPerPage) || 20
  const response = await productService.getAdminList({
    page: safePage,
    itemsPerPage: safePerPage,
    sortKey: sortByKey || undefined,
    sortOrder: sortByOrder || undefined
  })
  if (response.isSuccess && response.data) {
    serverItems.value = response.data.values ?? []
    totalItems.value = response.data.totalCount ?? 0
  }
  page.value = safePage
  itemsPerPage.value = safePerPage
}

const loadItems = (opts: { page: number; itemsPerPage: number; sortBy: Array<{ key: string; order: string }> }) => {
  if (initiated.value) {
    const query: Record<string, string | number> = {
      page: opts.page,
      itemsPerPage: opts.itemsPerPage
    }
    if (opts.sortBy?.length > 0) {
      query.sortByKey = opts.sortBy[0].key
      query.sortByOrder = opts.sortBy[0].order
    }
    router.push({ query })
  } else {
    initiated.value = true
    fetchProducts(
      Number(route.query.page) || opts.page,
      Number(route.query.itemsPerPage) || opts.itemsPerPage,
      route.query.sortByKey as string | undefined,
      route.query.sortByOrder as string | undefined
    )
  }
}

const showDeleteDialog = (id: string | number) => {
  deletingProductId.value = id
  toggleDeleteDialog.value = true
}

const deleteProduct = async () => {
  if (deletingProductId.value == null) return
  const res = await productService.remove(deletingProductId.value)
  if (res.isSuccess) {
    toggleDeleteDialog.value = false
    toast.success('Product deleted.')
    await fetchProducts(
      page.value,
      itemsPerPage.value,
      route.query.sortByKey as string | undefined,
      route.query.sortByOrder as string | undefined
    )
  }
}

watch(
  () => route.query,
  (q) => {
    fetchProducts(
      Number(q.page) || 1,
      Number(q.itemsPerPage) || itemsPerPage.value,
      q.sortByKey as string | undefined,
      q.sortByOrder as string | undefined
    )
  }
)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <h2 class="theme_heading mb-1">Products</h2>
          <p class="text-muted mb-0">View, edit, or delete catalog products.</p>
        </div>
        <RouterLink :to="{ name: router_names.admin_product_create }" class="btn btn-primary btn-sm px-3">
          <FontAwesomeIcon icon="plus" class="me-1" />New Product
        </RouterLink>
      </div>

      <div class="admin_table_scroll theme_card">
        <v-data-table-server
          v-model:items-per-page="itemsPerPage"
          :items-per-page-options="[
            { value: 10, title: '10' },
            { value: 20, title: '20' },
            { value: 50, title: '50' },
            { value: 100, title: '100' }
          ]"
          :headers="headers"
          :items-length="totalItems"
          :items="serverItems"
          :loading="uiStore.isLoading"
          item-value="id"
          :page="page"
          @update:options="loadItems"
        >
          <template v-slot:item.image="{ item }">
            <v-card class="my-2 mx-auto" elevation="0" rounded max-width="64">
              <v-img :src="item.image || '/logo.svg'" height="64"></v-img>
            </v-card>
          </template>
          <template v-slot:item.price="{ item }">
            <div>
              <span class="fw-medium text_theme">${{ item.price }}</span>
              <del
                v-if="item.compareAtPrice && item.compareAtPrice > item.price"
                class="small text-muted ms-1"
              >
                ${{ item.compareAtPrice }}
              </del>
            </div>
          </template>
          <template v-slot:item.stock="{ item }">
            <span
              v-if="(item.stock ?? 0) <= 0"
              class="badge bg-danger-subtle text-danger border border-danger-subtle"
            >
              Out of Stock (0)
            </span>
            <span
              v-else-if="(item.stock ?? 0) <= 5"
              class="badge bg-warning-subtle text-warning-emphasis border border-warning-subtle"
            >
              Low: {{ item.stock }}
            </span>
            <span v-else class="theme_badge">{{ item.stock }} in stock</span>
          </template>
          <template v-slot:item.rating="{ item }">
            <v-rating :model-value="item.rating ?? 0" color="#c8922a" density="compact" size="small" readonly></v-rating>
          </template>
          <template v-slot:item.actions="{ item }">
            <div class="d-flex flex-wrap justify-content-center gap-1 py-1">
              <v-btn
                size="small"
                variant="outlined"
                color="primary"
                :to="{ name: router_names.product, params: { id: item.id } }"
                target="_blank"
              >
                Show
              </v-btn>
              <v-btn
                size="small"
                color="primary"
                :to="{ name: router_names.admin_product_update, params: { id: item.id } }"
              >
                Edit
              </v-btn>
              <v-btn size="small" variant="outlined" color="error" @click="showDeleteDialog(item.id)">
                Delete
              </v-btn>
            </div>
          </template>
        </v-data-table-server>
      </div>
    </div>
  </DashboardLayout>

  <v-dialog v-model="toggleDeleteDialog" max-width="460" width="95%">
    <v-card title="Delete Product">
      <v-card-text>Are you sure you want to delete this product?</v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="toggleDeleteDialog = false" />
        <v-btn
          text="Delete"
          color="error"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="deleteProduct"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped>
.admin_table_scroll {
  width: 100%;
  overflow-x: auto;
  -webkit-overflow-scrolling: touch;
}
</style>
