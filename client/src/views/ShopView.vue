<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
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

const products = ref<ProductComponentValue[]>([])
const recursiveItemValues = ref<RecursiveItemValue[]>([])
const totalPage = ref(1)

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
    page: route.query.page ? Number(route.query.page) : 1
  })

  if (res.isSuccess && res.data) {
    totalPage.value = Math.max(1, Math.ceil((res.data.count ?? 0) / 24))
    products.value = (res.data.values ?? []).map((element) => new ProductComponentValue(element as any))
  }
}

const buildCategoryTree = () => {
  const toTreeItem = (val: any): RecursiveItemValue =>
    new RecursiveItemValue({
      id: val.id,
      name: val.name,
      link: { name: router_names.shop, params: { category: val.id } },
      childrens: val.childrens?.length ? val.childrens.map(toTreeItem) : []
    })

  recursiveItemValues.value = categoryStore.values
    .filter((x) => x.parentId == null)
    .map(toTreeItem)
}

const paramSearch = (param: string) => {
  router.push({ query: { ...route.query, search: param || undefined, page: 1 } })
}

const priceRangeSearch = (minVal: number, maxVal: number) => {
  router.push({ query: { ...route.query, min: minVal, max: maxVal, page: 1 } })
}

const sort = (param: number) => {
  router.push({ query: { ...route.query, sort: param, page: 1 } })
}

const paginationChange = (newPage: number) => {
  router.push({ query: { ...route.query, page: newPage } })
}

onMounted(async () => {
  buildCategoryTree()
  await getProductList()
})

watch(
  () => [route.params.category, route.query],
  () => {
    getProductList()
  },
  { deep: true }
)
</script>

<template>
  <PageBannerComponent :breadcrumbList="breadcrumbValues" title="Shop" />
  <div class="container mb-5 mt-5">
    <div class="row">
      <div class="col-md-3">
        <SearchFilter :defaultValue="(route.query.search as string) || ''" @on-search="paramSearch" />
        <RecursiveTreeFilter v-model="recursiveItemValues" title="Categories" />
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
      <div class="col-md-9">
        <div class="row">
          <template v-if="products.length > 0">
            <ProductComponent
              v-for="pr in products"
              :key="pr.id"
              :value="pr"
              class="col-sm-6 col-md-4 col-lg-3 mb-5"
            />
          </template>
          <div v-else class="col-12 text-center py-4">
            <TabsIcon style="max-height: 360px" />
            <p class="text-muted mt-3">No products match your current filters.</p>
          </div>
          <v-pagination
            v-if="totalPage > 1"
            :model-value="parseInt(String(route.query.page)) || 1"
            :length="totalPage"
            :total-visible="7"
            @update:modelValue="paginationChange"
          />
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
