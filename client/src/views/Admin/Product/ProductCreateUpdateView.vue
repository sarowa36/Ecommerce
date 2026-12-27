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
import type { ApiErrorMap, CategoryDto, ProductVariation, ProductVariantStock } from '@/types'

const route = useRoute()
const router = useRouter()
const toast = useToast()
const uiStore = useUiStore()

const isUpdateMode = computed(() => route.meta.method === RouterMethodEnum.Update)

const generateVariationId = () =>
  typeof crypto !== 'undefined' && typeof crypto.randomUUID === 'function'
    ? crypto.randomUUID()
    : `var-${Date.now()}-${Math.random().toString(36).slice(2, 9)}`

const buildVariantKey = (selections: Record<string, string>) =>
  Object.entries(selections)
    .filter(([k, v]) => k.trim() && v.trim())
    .sort(([a], [b]) => (a < b ? -1 : a > b ? 1 : 0))
    .map(([k, v]) => `${k.trim()}:${v.trim()}`)
    .join('|')

const images = ref(new FileUploadValueArray())
const formValues = ref({
  id: 0,
  name: '',
  price: '' as string | number,
  compareAtPrice: '' as string | number,
  stock: 20 as string | number,
  description: '',
  variation: [] as ProductVariation[],
  categoryId: null as number | null
})
const variantStockMap = ref<Record<string, number>>({})
const bulkStockInput = ref<string | number>(10)
const categories = ref<CategoryDto[]>([])
const errors = ref<ApiErrorMap>({})

const activeVariations = computed(() =>
  formValues.value.variation
    .filter((v) => v.name?.trim() && Array.isArray(v.value) && v.value.some((opt) => opt?.trim()))
    .map((v) => ({
      id: v.id || '',
      name: v.name.trim(),
      options: Array.from(new Set(v.value.map((o) => o?.trim()).filter(Boolean)))
    }))
)

interface VariantMatrixRow {
  key: string
  label: string
  selections: Record<string, string>
}

const variantMatrixRows = computed<VariantMatrixRow[]>(() => {
  if (activeVariations.value.length === 0) return []

  let combos: Array<{ selections: Record<string, string>; labels: string[] }> = [
    { selections: {}, labels: [] }
  ]

  for (const v of activeVariations.value) {
    const next: Array<{ selections: Record<string, string>; labels: string[] }> = []
    for (const prefix of combos) {
      for (const opt of v.options) {
        next.push({
          selections: { ...prefix.selections, [v.id]: opt },
          labels: [...prefix.labels, `${v.name}: ${opt}`]
        })
      }
    }
    combos = next
  }

  return combos.map((c) => ({
    key: buildVariantKey(c.selections),
    label: c.labels.join(' / '),
    selections: c.selections
  }))
})

watch(
  variantMatrixRows,
  (rows) => {
    for (const row of rows) {
      if (variantStockMap.value[row.key] === undefined) {
        variantStockMap.value[row.key] = 10
      }
    }
  },
  { immediate: true }
)

const totalCalculatedStock = computed(() => {
  if (variantMatrixRows.value.length === 0) {
    return Math.max(0, Number(formValues.value.stock) || 0)
  }
  return variantMatrixRows.value.reduce(
    (sum, row) => sum + Math.max(0, Math.floor(Number(variantStockMap.value[row.key]) || 0)),
    0
  )
})

const discountPercentage = computed(() => {
  const sale = Number(String(formValues.value.price).replace(',', '.'))
  const original = Number(String(formValues.value.compareAtPrice).replace(',', '.'))
  if (!Number.isFinite(sale) || !Number.isFinite(original) || sale <= 0 || original <= sale) {
    return 0
  }
  return Math.round(((original - sale) / original) * 100)
})

const applyBulkVariantStock = () => {
  const val = Math.max(0, Math.floor(Number(bulkStockInput.value) || 0))
  const next = { ...variantStockMap.value }
  for (const row of variantMatrixRows.value) {
    next[row.key] = val
  }
  variantStockMap.value = next
}

const resetForm = () => {
  errors.value = {}
  images.value = new FileUploadValueArray()
  variantStockMap.value = {}
  formValues.value = {
    id: 0,
    name: '',
    price: '',
    compareAtPrice: '',
    stock: 20,
    description: '',
    variation: [],
    categoryId: null
  }
}

const createVariation = () => {
  formValues.value.variation.push({ id: generateVariationId(), name: 'Size', value: [] })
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
      const loadedVariations = (val.variation ?? []).map((v) => ({
        ...v,
        id: v.id || generateVariationId()
      }))

      const stockMap: Record<string, number> = {}
      if (Array.isArray(val.variantStocks) && val.variantStocks.length > 0) {
        for (const vs of val.variantStocks) {
          const key = vs.key || buildVariantKey(vs.selections || {})
          if (key) stockMap[key] = Math.max(0, vs.stock ?? 0)
        }
      }
      variantStockMap.value = stockMap

      formValues.value = {
        id: val.id,
        name: val.name,
        price: val.price,
        compareAtPrice: val.compareAtPrice ?? '',
        stock: val.stock ?? 0,
        description: val.description ?? '',
        variation: loadedVariations,
        categoryId: val.categoryId ?? null
      }

      // If a legacy product had variations before VariantStocks was introduced, distribute its total stock across rows.
      if (loadedVariations.length > 0 && (!val.variantStocks || val.variantStocks.length === 0)) {
        const rows = variantMatrixRows.value
        if (rows.length > 0) {
          const total = Math.max(0, val.stock ?? 0)
          const perRow = Math.floor(total / rows.length)
          const rem = total % rows.length
          const seeded: Record<string, number> = {}
          rows.forEach((r, idx) => {
            seeded[r.key] = perRow + (idx < rem ? 1 : 0)
          })
          variantStockMap.value = seeded
        }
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
  if (formValues.value.compareAtPrice !== '' && formValues.value.compareAtPrice != null) {
    data.append('compareAtPrice', String(formValues.value.compareAtPrice))
  }
  data.append('stock', String(totalCalculatedStock.value))
  data.append('description', formValues.value.description ?? '')
  if (formValues.value.categoryId != null) {
    data.append('categoryId', String(formValues.value.categoryId))
  }

  formValues.value.variation.forEach((v, vIdx) => {
    const varId = v.id || generateVariationId()
    v.id = varId
    data.append(`variation[${vIdx}].id`, varId)
    data.append(`variation[${vIdx}].name`, v.name ?? '')
    ;(v.value ?? []).forEach((val, valIdx) => {
      data.append(`variation[${vIdx}].value[${valIdx}]`, val)
    })
  })

  if (variantMatrixRows.value.length > 0) {
    const payload: ProductVariantStock[] = variantMatrixRows.value.map((row) => ({
      key: row.key,
      selections: row.selections,
      stock: Math.max(0, Math.floor(Number(variantStockMap.value[row.key]) || 0))
    }))
    data.append('variantStocksJson', JSON.stringify(payload))
  }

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
      <div class="col-md-12">
        <TextBox v-model="formValues.name" placeholder="Product Title" :errorMessage="errors.name" />
      </div>
      <div class="col-md-4">
        <TextBox v-model="formValues.price" type="number" placeholder="Sale Price ($)" :errorMessage="errors.price" />
      </div>
      <div class="col-md-4">
        <TextBox
          v-model="formValues.compareAtPrice"
          type="number"
          placeholder="Original Price ($ - Optional)"
          :errorMessage="errors.compareAtPrice"
        />
        <div v-if="discountPercentage > 0" class="small text_theme fw-medium mt-n2 mb-2">
          <FontAwesomeIcon icon="tag" class="me-1" />On Sale: {{ discountPercentage }}% OFF badge active
        </div>
      </div>
      <div class="col-md-4">
        <div v-if="variantMatrixRows.length === 0">
          <TextBox
            v-model="formValues.stock"
            type="number"
            placeholder="Stock Quantity"
            :errorMessage="errors.stock"
          />
        </div>
        <div v-else class="theme_notice_muted py-2 px-3 mt-1">
          <div class="small text-muted">Total Variant Stock</div>
          <div class="fw-semibold text_theme">{{ totalCalculatedStock }} units across {{ variantMatrixRows.length }} variants</div>
        </div>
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
        No variations added — customers will be able to add this product directly to cart using the general stock count.
      </div>
      <div v-for="(variation, key) in formValues.variation" :key="variation.id || key" class="row g-2 align-items-center mb-3">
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

      <div v-if="variantMatrixRows.length > 0" class="col-12 mt-2 mb-3">
        <div class="theme_card p-3">
          <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
            <div>
              <h6 class="theme_heading mb-0">Variant Stock Matrix</h6>
              <span class="small text-muted">Set stock count per variation combination (`0` marks that option Out of Stock).</span>
            </div>
            <div class="d-flex align-items-center gap-2">
              <input
                v-model="bulkStockInput"
                type="number"
                min="0"
                class="form-control form-control-sm"
                style="width: 90px"
                aria-label="Bulk variant stock"
              />
              <button type="button" class="btn btn-outline-primary btn-sm text-nowrap" @click="applyBulkVariantStock">
                Set All
              </button>
            </div>
          </div>

          <div class="table-responsive">
            <table class="table table-sm align-middle mb-0">
              <thead>
                <tr>
                  <th>Variant Combination</th>
                  <th style="width: 150px">Stock</th>
                  <th style="width: 120px" class="text-end">Status</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="row in variantMatrixRows" :key="row.key">
                  <td class="fw-medium">{{ row.label }}</td>
                  <td>
                    <input
                      v-model.number="variantStockMap[row.key]"
                      type="number"
                      min="0"
                      class="form-control form-control-sm"
                    />
                  </td>
                  <td class="text-end">
                    <span
                      v-if="(variantStockMap[row.key] ?? 0) <= 0"
                      class="badge bg-danger-subtle text-danger border border-danger-subtle"
                    >
                      Out of Stock
                    </span>
                    <span
                      v-else-if="(variantStockMap[row.key] ?? 0) <= 5"
                      class="badge bg-warning-subtle text-warning-emphasis border border-warning-subtle"
                    >
                      Low Stock
                    </span>
                    <span v-else class="theme_badge">In Stock</span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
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
