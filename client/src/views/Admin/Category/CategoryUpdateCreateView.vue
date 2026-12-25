<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { VSelect } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import DashboardLayout from '@/components/dashboard/DashboardLayout.vue'
import TextBox from '@/components/TextBox.vue'
import { router_names, RouterMethodEnum } from '@/router'
import { categoryService } from '@/services'
import { useCategoryStore } from '@/stores/CategoryStore'
import { useUiStore } from '@/stores/uiStore'
import type { ApiErrorMap } from '@/types'

const route = useRoute()
const router = useRouter()
const toast = useToast()
const categoryStore = useCategoryStore()
const uiStore = useUiStore()

const formValue = ref<{ id: number; name: string; parentId: number | null }>({
  id: 0,
  name: '',
  parentId: null
})
const parentOptions = ref<Array<{ id: number | null; name: string }>>([
  { id: null, name: 'Main Category (No Parent)' }
])
const errors = ref<ApiErrorMap>({})

const isUpdateMode = computed(() => route.meta.method === RouterMethodEnum.Update)

const loadForm = async () => {
  errors.value = {}
  const currentId = isUpdateMode.value ? Number(route.params.id) : undefined
  const parentsRes = await categoryService.getAdminListWithParentNames(currentId)
  const items: Array<{ id: number | null; name: string }> = [
    { id: null, name: 'Main Category (No Parent)' }
  ]
  if (parentsRes.isSuccess && Array.isArray(parentsRes.data)) {
    parentsRes.data.forEach((c) => items.push({ id: c.id, name: c.name }))
  }
  parentOptions.value = items

  if (isUpdateMode.value && currentId) {
    const res = await categoryService.getForUpdate(currentId)
    if (res.isSuccess && res.data) {
      formValue.value = {
        id: res.data.id,
        name: res.data.name,
        parentId: res.data.parentId ?? null
      }
    } else {
      router.replace({ name: router_names.admin_category_list })
    }
  } else {
    formValue.value = { id: 0, name: '', parentId: null }
  }
}

const sendRequest = async () => {
  errors.value = {}
  const response = isUpdateMode.value
    ? await categoryService.update(formValue.value)
    : await categoryService.create({ name: formValue.value.name, parentId: formValue.value.parentId })

  if (response.isSuccess) {
    await categoryStore.load()
    toast.success(isUpdateMode.value ? 'Category updated successfully.' : 'Category created successfully.')
    router.push({ name: router_names.admin_category_list })
  } else {
    errors.value = response.data || {}
  }
}

onMounted(loadForm)
watch(() => route.fullPath, loadForm)
</script>

<template>
  <DashboardLayout>
    <div class="ps-lg-3 pt-4">
      <h2 class="theme_heading mb-3">{{ isUpdateMode ? 'Update Category' : 'Create Category' }}</h2>
      <div class="theme_card p-4">
        <form class="row g-3" @submit.prevent="sendRequest">
          <div v-if="errors.modelOnly" class="col-12 text-danger small">
            {{ errors.modelOnly }}
          </div>
          <div class="col-12">
            <TextBox v-model="formValue.name" placeholder="Category Name" :error-message="errors.name" />
          </div>
          <div class="col-12">
            <v-select
              v-model="formValue.parentId"
              :items="parentOptions"
              item-title="name"
              item-value="id"
              label="Parent Category"
              :error-messages="errors.parentId"
            />
          </div>
          <div class="col-12">
            <button type="submit" class="btn btn-primary px-5" :disabled="uiStore.isLoading">
              {{ isUpdateMode ? 'Update Category' : 'Create Category' }}
            </button>
          </div>
        </form>
      </div>
    </div>
  </DashboardLayout>
</template>
