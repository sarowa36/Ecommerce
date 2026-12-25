<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VDialog, VCard, VCardText, VCardActions, VSpacer, VBtn } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import draggable from 'vuedraggable'
import { CategoryItemComponent } from '@/components/categoryItemComponent'
import { DashboardLayout } from '@/components/dashboard'
import { useCategoryStore } from '@/stores/CategoryStore'
import { useUiStore } from '@/stores/uiStore'
import { categoryService } from '@/services'
import { router_names } from '@/router'

const route = useRoute()
const toast = useToast()
const categoryStore = useCategoryStore()
const uiStore = useUiStore()

const onDeleteId = ref(0)
const toggleDeleteDialog = ref(false)
const localCategories = ref<any[]>([])

const currentParentId = computed(() => {
  const parsed = Number(route.params.id)
  return Number.isFinite(parsed) && parsed > 0 ? parsed : null
})

const currentParentCategory = computed(() =>
  currentParentId.value ? categoryStore.get(currentParentId.value) : null
)

const syncCategories = () => {
  if (currentParentId.value) {
    localCategories.value = [...(currentParentCategory.value?.childrens ?? [])]
  } else {
    localCategories.value = [...categoryStore.values.filter((x) => x.parentId == null)]
  }
}

watch(
  () => [route.params.id, categoryStore.values],
  () => {
    syncCategories()
  },
  { immediate: true, deep: true }
)

const showDeleteDialog = (id: number) => {
  onDeleteId.value = id
  toggleDeleteDialog.value = true
}

const deleteCategory = async () => {
  const res = await categoryService.remove(onDeleteId.value)
  if (res.isSuccess) {
    toggleDeleteDialog.value = false
    await categoryStore.load()
    toast.success('Category deleted.')
  }
}

const draggableUpdate = async (ary: any[]) => {
  localCategories.value = ary
  const itemsWithSortIndex: Record<number, number> = {}
  ary.forEach((item, index) => {
    itemsWithSortIndex[item.id] = index
  })
  const res = await categoryService.updateSortIndex(itemsWithSortIndex)
  if (res.isSuccess) {
    await categoryStore.load()
    toast.success('Category sort order updated.')
  }
}
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
          <RouterLink
            v-if="currentParentId"
            :to="{
              name: router_names.admin_category_list,
              params: currentParentCategory?.parentId ? { id: currentParentCategory.parentId } : {}
            }"
            class="small text-muted d-inline-block mb-1"
          >
            <FontAwesomeIcon icon="arrow-left" class="me-1" />Back to Parent Categories
          </RouterLink>
          <h2 class="theme_heading mb-1">
            {{ currentParentCategory ? `${currentParentCategory.name} — Subcategories` : 'Categories' }}
          </h2>
          <p class="text-muted mb-0">Drag to reorder or manage your catalog hierarchy.</p>
        </div>
        <RouterLink :to="{ name: router_names.admin_category_create }" class="btn btn-primary btn-sm px-3">
          <FontAwesomeIcon icon="plus" class="me-1" />New Category
        </RouterLink>
      </div>

      <draggable
        v-if="localCategories.length > 0"
        :model-value="localCategories"
        handle=".btn-sortable"
        item-key="id"
        @update:modelValue="draggableUpdate"
      >
        <template #item="{ element, index }">
          <CategoryItemComponent
            v-model="localCategories[index]"
            @delete-category="showDeleteDialog(element.id)"
          />
        </template>
      </draggable>

      <div v-else class="theme_card p-5 text-center text-muted">
        No categories found in this level.
      </div>
    </div>
  </DashboardLayout>

  <v-dialog v-model="toggleDeleteDialog" max-width="480" width="95%">
    <v-card title="Delete Category">
      <v-card-text>Are you sure you want to delete this category?</v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text="Cancel" @click="toggleDeleteDialog = false" />
        <v-btn
          text="Delete"
          color="error"
          :loading="uiStore.isLoading"
          :disabled="uiStore.isLoading"
          @click="deleteCategory"
        />
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
