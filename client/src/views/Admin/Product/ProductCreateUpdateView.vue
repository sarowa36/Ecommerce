<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { VCombobox, VSelect } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { router_names, RouterMethodEnum } from '@/router'
import { DashboardLayout } from '@/components/dashboard'
import { FileUploadValueArray, FileUploadComponent, FileUploadValue } from '@/components/fileUploadComponent'
import { ckeditor, ClassicEditor } from '@/components/ckeditorComponent'
import TextBox from '@/components/TextBox.vue'
import { categoryService, productService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import type { ApiErrorMap, CategoryDto, ProductVariation } from '@/types'

const route = useRoute()
const router = useRouter()
const toast = useToast()
const uiStore = useUiStore()

const isUpdateMode = computed(() => route.meta.method === RouterMethodEnum.Update)

const images = ref(new FileUploadValueArray())
const formValues = ref({
  id: 0,
  name: '',
  price: '' as string | number,
  description: '',
  variation: [] as ProductVariation[],
  categoryId: null as number | null
})
const categories = ref<CategoryDto[]>([])
const errors = ref<ApiErrorMap>({})

const resetForm = () => {
  errors.value = {}
  images.value = new FileUploadValueArray()
  formValues.value = {
    id: 0,
    name: '',
    price: '',
    description: '',
    variation: [],
    categoryId: null
  }
}

const createVariation = () => {
  formValues.value.variation.push({ name: 'Size', value: [] })
}

const removeVariation = (index: number) => {
  formValues.value.variation.splice(index, 1)
}

const loadPage = async () => {
  resetForm()
  const catRes = await categoryService.getAdminListWithParentNames()
  if (catRes.isSuccess && Array.isArray(catRes.data)) {
    categories.value = catRes.data
  }

  if (isUpdateMode.value) {
    const res = await productService.getForUpdate(String(route.params.id))
    if (res.isSuccess && res.data) {
      const val = res.data
      formValues.value = {
        id: val.id,
        name: val.name,
        price: val.price,
        description: val.description ?? '',
        variation: val.variation ?? [],
        categoryId: val.categoryId ?? null
      }
      const nextImages = new FileUploadValueArray()
      ;(val.images ?? []).forEach((img) => {
        nextImages.push(new FileUploadValue({ link: img, isUploaded: true }))
      })
      images.value = nextImages
    } else {
      router.replace({ name: router_names.admin_product_list })
    }
  }
}

const submit = async () => {
  errors.value = {}
  const data = new FormData()

  if (isUpdateMode.value) {
    data.append('id', String(formValues.value.id))
  }
  data.append('name', formValues.value.name)
  data.append('price', String(formValues.value.price))
  data.append('description', formValues.value.description ?? '')
  if (formValues.value.categoryId != null) {
    data.append('categoryId', String(formValues.value.categoryId))
  }

  formValues.value.variation.forEach((v, vIdx) => {
    if (v.id) data.append(`variation[${vIdx}].id`, v.id)
    data.append(`variation[${vIdx}].name`, v.name ?? '')
    ;(v.value ?? []).forEach((val, valIdx) => {
      data.append(`variation[${vIdx}].value[${valIdx}]`, val)
    })
  })

  images.value.AppendFilesToFormData('images', data)

  const response = isUpdateMode.value
    ? await productService.update(data)
    : await productService.create(data)

  if (response.isSuccess) {
    toast.success(isUpdateMode.value ? 'Product updated successfully.' : 'Product created successfully.')
    if (!isUpdateMode.value) {
      router.push({ name: router_names.admin_product_list })
    }
  } else {
    errors.value = response.data || {}
  }
}

onMounted(loadPage)
watch(() => route.fullPath, loadPage)
</script>

<template>
  <DashboardLayout class="dashboard_layout">
    <div class="row pt-4 ps-lg-3">
      <h2 class="theme_heading mb-3">{{ isUpdateMode ? 'Update Product' : 'Create Product' }}</h2>
      <span v-if="errors.modelOnly" class="col-12 text-danger white-space-pre-line text-center mb-2">
        {{ errors.modelOnly }}
      </span>
      <div class="col-md-6">
        <TextBox v-model="formValues.name" placeholder="Title" :errorMessage="errors.name" />
      </div>
      <div class="col-md-6">
        <TextBox v-model="formValues.price" type="number" placeholder="Price" :errorMessage="errors.price" />
      </div>

      <h5 class="theme_heading mt-4">Product Description</h5>
      <div class="mb-4">
        <ckeditor v-model="formValues.description" :editor="ClassicEditor" />
        <span v-if="errors.description" class="text-danger white-space-pre-line">{{ errors.description }}</span>
      </div>

      <div class="d-flex align-items-center gap-2 mt-3 mb-2">
        <h5 class="theme_heading mb-0">Product Variations (Optional)</h5>
        <button type="button" class="btn btn-outline-primary btn-sm" @click="createVariation">
          <FontAwesomeIcon icon="plus" class="me-1" />Add Variation
        </button>
      </div>
      <div v-if="formValues.variation.length === 0" class="col-12 small text-muted mb-2">
        No variations added — customers will be able to add this product directly to cart.
      </div>
      <div v-for="(variation, key) in formValues.variation" :key="key" class="row g-2 align-items-center mb-3">
        <TextBox
          v-model="variation.name"
          class="col-md-4"
          placeholder="Variation Name (e.g. Size)"
          :errorMessage="errors[`variation[${key}].name`]"
        />
        <v-combobox
          v-model="variation.value"
          class="col-md-6"
          label="Options (press Enter after each option)"
          multiple
          chips
          closable-chips
          :error-messages="errors[`variation[${key}].value`]"
        />
        <div class="col-md-2 text-end text-md-start">
          <button type="button" class="btn btn-outline-danger btn-sm" @click="removeVariation(key)">
            <FontAwesomeIcon icon="trash" />
          </button>
        </div>
      </div>

      <h5 class="theme_heading mt-3">Category</h5>
      <div class="col-12">
        <v-select
          v-model="formValues.categoryId"
          :items="categories"
          item-title="name"
          item-value="id"
          clearable
          label="Select a category"
          :error-messages="errors.categoryId"
        />
      </div>

      <h5 class="theme_heading mt-3">Product Images</h5>
      <div class="col-12">
        <FileUploadComponent v-model="images" />
        <span v-if="errors.images" class="text-danger small white-space-pre-line d-block mt-1">
          {{ errors.images }}
        </span>
      </div>

      <div class="col-12 mt-4">
        <button type="button" class="btn btn-primary px-5 save_product_btn" :disabled="uiStore.isLoading" @click="submit">
          {{ isUpdateMode ? 'Update Product' : 'Create Product' }}
        </button>
      </div>
    </div>
  </DashboardLayout>
</template>

<style scoped>
.dashboard_layout :deep(.ck-editor__editable) {
  height: 300px;
}

@media (max-width: 575.98px) {
  .dashboard_layout :deep(.ck-editor__editable) {
    height: 220px;
  }

  .save_product_btn {
    width: 100%;
  }
}
</style>
