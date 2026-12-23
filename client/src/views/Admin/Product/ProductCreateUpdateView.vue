<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { VCombobox } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { RouterMethodEnum } from '@/router'
import { DashboardLayout } from '@/components/dashboard'
import { FileUploadValueArray, FileUploadComponent, FileUploadValue } from '@/components/fileUploadComponent'
import { ckeditor, ClassicEditor } from '@/components/ckeditorComponent'
import TextBox from '@/components/TextBox.vue'
import { categoryService, productService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import type { ApiErrorMap, CategoryDto, ProductVariation } from '@/types'

const route = useRoute()
const toast = useToast()
const uiStore = useUiStore()

const images = ref(new FileUploadValueArray())
const formValues = ref({
  id: 0,
  name: '',
  price: '' as string | number,
  description: '',
  variation: [{ name: 'Size', value: ['XS', 'XL'] }] as ProductVariation[],
  categoryId: null as number | null
})
const categories = ref<CategoryDto[]>([])
const errors = ref<ApiErrorMap>({})

const createVariation = () => {
  formValues.value.variation.push({ name: 'New Variation', value: [] })
}

const removeVariation = (index: number) => {
  formValues.value.variation.splice(index, 1)
}

const submit = async () => {
  errors.value = {}
  const data = new FormData()

  if (route.meta.method === RouterMethodEnum.Update) {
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
    data.append(`variation[${vIdx}].name`, v.name)
    ;(v.value ?? []).forEach((val, valIdx) => {
      data.append(`variation[${vIdx}].value[${valIdx}]`, val)
    })
  })

  images.value.AppendFilesToFormData('images', data)

  const response =
    route.meta.method === RouterMethodEnum.Update
      ? await productService.update(data)
      : await productService.create(data)

  if (response.isSuccess) {
    toast.success('Product saved successfully.')
  } else {
    errors.value = response.data || {}
  }
}

onMounted(async () => {
  const catRes = await categoryService.getAdminListWithParentNames()
  if (catRes.isSuccess && Array.isArray(catRes.data)) {
    categories.value = catRes.data
  }

  if (route.meta.method === RouterMethodEnum.Update) {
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
      ;(val.images ?? []).forEach((img) => {
        images.value.push(new FileUploadValue({ link: img, isUploaded: true }))
      })
    }
  }
})
</script>

<template>
  <DashboardLayout class="dashboard_layout">
    <div class="row pt-4 ps-lg-3">
      <h2 class="text_theme mb-3">Product {{ route.meta.method }}</h2>
      <span v-if="errors.modelOnly" class="col-12 text-danger white-space-pre-line text-center mb-2">
        {{ errors.modelOnly }}
      </span>
      <div class="col-md-6">
        <TextBox v-model="formValues.name" placeholder="Title" :errorMessage="errors.name" />
      </div>
      <div class="col-md-6">
        <TextBox v-model="formValues.price" placeholder="Price" :errorMessage="errors.price" />
      </div>

      <h5 class="text_theme mt-4">Product Description</h5>
      <div class="mb-4">
        <ckeditor v-model="formValues.description" :editor="ClassicEditor" />
        <span v-if="errors.description" class="text-danger white-space-pre-line">{{ errors.description }}</span>
      </div>

      <div class="d-flex align-items-center gap-2 mt-3 mb-2">
        <h5 class="text_theme mb-0">Product Variations</h5>
        <button type="button" class="btn btn-outline-primary btn-sm" @click="createVariation">
          <FontAwesomeIcon icon="plus" />
        </button>
      </div>
      <div v-for="(variation, key) in formValues.variation" :key="key" class="row g-2 align-items-center mb-3">
        <TextBox v-model="variation.name" class="col-md-4" placeholder="Name" />
        <v-combobox
          v-model="variation.value"
          class="col-md-6"
          label="Values"
          multiple
          chips
        />
        <div class="col-md-2 text-end text-md-start">
          <button type="button" class="btn btn-outline-danger btn-sm" @click="removeVariation(key)">
            <FontAwesomeIcon icon="trash" />
          </button>
        </div>
      </div>

      <h5 class="text_theme mt-3">Category</h5>
      <v-combobox
        v-model="formValues.categoryId"
        :items="categories"
        item-title="name"
        item-value="id"
        :return-object="false"
        placeholder="Select a category"
      />

      <h5 class="text_theme mt-3">Product Images</h5>
      <FileUploadComponent v-model="images" />
      <span v-if="errors.images" class="text-danger white-space-pre-line">{{ errors.images }}</span>

      <div class="col-12 mt-4">
        <button type="button" class="btn btn-primary px-5 save_product_btn" :disabled="uiStore.isLoading" @click="submit">
          Save Product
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
