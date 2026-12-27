<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VPagination } from 'vuetify/components'
import { ProductComponentValue, ProductComponent } from '@/components/productComponent'
import { PageBannerComponent, BreadcrumbValue } from '@/components/pageBannerComponent'
import {
  NumberRangeFilter,
  SearchFilter,
  RecursiveItemValue,
  RecursiveTreeFilter,
  SelectListFilter,
  SelectListValue
} from '@/components/filterBoxComponent'
import { TabsIcon } from '@/components/icons'
import { useCategoryStore } from '@/stores/CategoryStore'
import { productService } from '@/services'
import { router_names } from '@/router'

const route = useRoute()
const router = useRouter()
const categoryStore = useCategoryStore()

const shopPageSize = 20
const products = ref<ProductComponentValue[]>([])
const recursiveItemValues = ref<RecursiveItemValue[]>([])
const totalPage = ref(1)
const showMobileFilters = ref(false)

const activeCategoryId = computed(() => Number(route.params.category) || 0)

const allCategoriesLink = computed(() => {
  const nextQuery = { ...route.query }
  delete nextQuery.page
  return { name: router_names.shop, query: nextQuery }
})

const activeFilterCount = computed(() => {
  let count = 0
  if (Number(route.params.category)) count++
  if (route.query.search) count++
  if (route.query.min || route.query.max) count++
  if (route.query.sort && Number(route.query.sort) !== 0) count++
  if (route.query.inStock === '1') count++
  return count
})

const inStockOnly = computed(() => route.query.inStock === '1')

const toggleInStockOnly = (e: Event) => {
  const checked = (e.currentTarget as HTMLInputElement).checked
  showMobileFilters.value = false
  router.push({
    query: {
      ...route.query,
      inStock: checked ? '1' : undefined,
      page: 1
    }
  })
}

const clearFilters = () => {
  showMobileFilters.value = false
  router.push({ name: router_names.shop })
}

const selectListValues = [
  new SelectListValue({ name: 'New to old', value: 0 }),
  new SelectListValue({ name: 'Higher Price', value: 1 }),
  new SelectListValue({ name: 'Lower Price', value: 2 }),
  new SelectListValue({ name: 'Higher Rate', value: 3 })
]

const breadcrumbValues = computed(() => {
  const categoryId = Number(route.params.category)
  return categoryStore
    .parentCategories(categoryId)
    .map(
      (x) =>
        new BreadcrumbValue({
          text: x.name,
          link: { name: router_names.shop, params: { category: x.id } }
        })
    )
})

const getProductList = async () => {
  const categoryId = Number(route.params.category)
  const categories = categoryId
    ? categoryStore.childCategories(categoryId).map((x) => x.id)
    : undefined

  const res = await productService.getCatalogList({
    categories,
    sort: route.query.sort ? Number(route.query.sort) : 0,
    min: route.query.min as string | undefined,
    max: route.query.max as string | undefined,
    search: route.query.search as string | undefined,
    page: route.query.page ? Number(route.query.page) : 1,
    inStockOnly: route.query.inStock === '1'
  })

  if (res.isSuccess && res.data) {
    totalPage.value = Math.max(1, Math.ceil((res.data.count ?? 0) / shopPageSize))
    products.value = (res.data.values ?? []).map((element) => new ProductComponentValue(element as any))
  }
}

const buildCategoryTree = () => {
  const expandedIds = new Set<number>()
  const collectExpanded = (items: RecursiveItemValue[]) => {
    for (const item of items) {
      if (item.showChildrens) expandedIds.add(item.id)
      if (item.childrens?.length) collectExpanded(item.childrens)
    }
  }
  collectExpanded(recursiveItemValues.value)

  const preservedQuery = { ...route.query }
  delete preservedQuery.page

  const toTreeItem = (val: any): RecursiveItemValue =>
    new RecursiveItemValue({
      id: val.id,
      name: val.name,
      link: { name: router_names.shop, params: { category: val.id }, query: preservedQuery },
      showChildrens: expandedIds.has(val.id),
      childrens: val.childrens?.length ? val.childrens.map(toTreeItem) : []
    })

  recursiveItemValues.value = categoryStore.values
    .filter((x) => x.parentId == null)
    .map(toTreeItem)
}

const paramSearch = (param: string) => {
  showMobileFilters.value = false
  const trimmed = param?.trim() || undefined
  router.push({ query: { ...route.query, search: trimmed, page: 1 } })
}

const priceRangeSearch = (minVal: number | string, maxVal: number | string) => {
  showMobileFilters.value = false
  const parsedMin = minVal !== '' && minVal != null && !Number.isNaN(Number(minVal)) ? Number(minVal) : undefined
  const parsedMax = maxVal !== '' && maxVal != null && !Number.isNaN(Number(maxVal)) ? Number(maxVal) : undefined
  router.push({
    query: {
      ...route.query,
      min: parsedMin,
      max: parsedMax,
      page: 1
    }
  })
}

const sort = (param: number | null) => {
  showMobileFilters.value = false
  router.push({ query: { ...route.query, sort: param ?? 0, page: 1 } })
}

const paginationChange = (newPage: number) => {
  router.push({ query: { ...route.query, page: newPage } })
}

onMounted(async () => {
  buildCategoryTree()
  await getProductList()
})

watch(
  () => [categoryStore.values, route.query] as const,
  () => {
    buildCategoryTree()
  },
  { deep: true }
)

watch(
  () => [route.params.category, route.query],
  () => {
    showMobileFilters.value = false
    getProductList()
  },
  { deep: true }
)
</script>

<template>
  <PageBannerComponent :breadcrumbList="breadcrumbValues" title="Shop" />
  <div class="container mb-5 mt-3 mt-md-5">
    <div class="d-flex d-md-none justify-content-between align-items-center gap-2 mb-3">
      <button
        type="button"
        class="btn btn-outline-primary btn-sm d-inline-flex align-items-center gap-2 flex-grow-1 justify-content-center py-2"
        @click="showMobileFilters = !showMobileFilters"
      >
        <FontAwesomeIcon :icon="showMobileFilters ? 'xmark' : 'filter'" />
        <span>{{ showMobileFilters ? 'Hide Filters' : 'Filters & Sort' }}</span>
        <span v-if="activeFilterCount > 0" class="theme_badge_solid">{{ activeFilterCount }}</span>
      </button>
      <button
        v-if="activeFilterCount > 0"
        type="button"
        class="btn btn-outline-secondary btn-sm py-2 px-3"
        @click="clearFilters"
      >
        Clear
      </button>
    </div>

    <div class="row">
      <div class="col-md-3" :class="showMobileFilters ? 'd-block mb-4' : 'd-none d-md-block'">
        <div class="shop_filter_panel">
          <SearchFilter :defaultValue="(route.query.search as string) || ''" @on-search="paramSearch" />
          <div class="theme_border bg-white p-3 mb-3 d-flex justify-content-between align-items-center">
            <label class="form-check-label fw-medium text_theme mb-0" for="inStockSwitch">
              In Stock Only
            </label>
            <div class="form-check form-switch m-0">
              <input
                id="inStockSwitch"
                class="form-check-input"
                type="checkbox"
                role="switch"
                :checked="inStockOnly"
                @change="toggleInStockOnly"
              />
            </div>
          </div>
          <RecursiveTreeFilter
            v-model="recursiveItemValues"
            title="Categories"
            :activeCategoryId="activeCategoryId"
            :allCategoriesLink="allCategoriesLink"
          />
          <NumberRangeFilter
            :defaultMin="route.query.min ? parseInt(String(route.query.min)) : undefined"
            :defaultMax="route.query.max ? parseInt(String(route.query.max)) : undefined"
            @on-search="priceRangeSearch"
          />
          <SelectListFilter
            title="Sort by"
            :items="selectListValues"
            :defaultValue="parseInt(String(route.query.sort)) || 0"
            @on-search="sort"
          />
        </div>
      </div>
      <div class="col-md-9">
        <div class="row g-3 g-md-4">
          <template v-if="products.length > 0">
            <ProductComponent
              v-for="pr in products"
              :key="pr.id"
              :value="pr"
              class="col-6 col-md-4 col-lg-3 mb-2 mb-md-3"
            />
          </template>
          <div v-else class="col-12 text-center py-4">
            <TabsIcon style="max-height: 280px" />
            <p class="text-muted mt-3">No products match your current filters.</p>
          </div>
          <div v-if="totalPage > 1" class="col-12 mt-3">
            <v-pagination
              :model-value="parseInt(String(route.query.page)) || 1"
              :length="totalPage"
              :total-visible="5"
              density="comfortable"
              @update:modelValue="paginationChange"
            />
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style src="@vueform/slider/themes/default.css"></style>
<style scoped>
.aside_menu {
  border: 1px solid color-mix(in srgb, var(--first-color) 25%, transparent);
  padding-top: 20px;
}
</style>
