<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { Tabs, Tab } from 'vue3-tabs-component'
import { VChipGroup, VChip } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import Carousel from '@/components/Carousel.vue'
import { ProductComponent, ProductComponentValue } from '@/components/productComponent'
import { QuantityCounterComponent } from '@/components/quantityCounterComponent'
import { PageBannerComponent, BreadcrumbValue } from '@/components/pageBannerComponent'
import useCartStore from '@/stores/CartStore'
import { useLoginStore } from '@/stores/LoginStore'
import { useCategoryStore } from '@/stores/CategoryStore'
import { useUiStore } from '@/stores/uiStore'
import { customerSaveService, productService } from '@/services'
import { router_names } from '@/router'
import type { CustomerSave, ProductDetail } from '@/types'

const route = useRoute()
const toast = useToast()
const cartStore = useCartStore()
const loginStore = useLoginStore()
const categoryStore = useCategoryStore()
const uiStore = useUiStore()

const productCartCount = ref(1)
const selectedVariation = ref<Record<string, string>>({})
const product = ref<ProductDetail>({
  id: '',
  images: [],
  name: '',
  description: '',
  price: 0,
  categoryId: null,
  variation: []
})
const bestSellers = ref<ProductComponentValue[]>([])
const savedLists = ref<CustomerSave[]>([])
const showListDropdown = ref(false)
const showShareDropdown = ref(false)

const breadcrumbList = computed(() => {
  const parents = product.value.categoryId
    ? categoryStore.parentCategories(product.value.categoryId)
    : []
  return parents
    .map(
      (x) =>
        new BreadcrumbValue({
          text: x.name,
          link: { name: router_names.shop, params: { category: x.id } }
        })
    )
    .concat([new BreadcrumbValue({ text: product.value.name })])
})

const currentProductId = computed(() => Number(product.value.id))

const isProductInList = (list: CustomerSave) =>
  list.items?.some((item) => item.product?.id === currentProductId.value) ?? false

const isSavedAnywhere = computed(() => savedLists.value.some(isProductInList))

const loadProduct = async () => {
  const id = String(route.params.id || '')
  if (!id) return

  selectedVariation.value = {}
  const res = await productService.getById(id)
  if (res.isSuccess && res.data) {
    product.value = res.data
    const existingCartItem = cartStore.items.find((x) => x.productId === Number(res.data.id))
    productCartCount.value = existingCartItem?.quantity ?? 1
  }
}

const loadBestSellers = async () => {
  const res = await productService.getCatalogList({ page: 1, sort: 0 })
  if (res.isSuccess && Array.isArray(res.data?.values)) {
    bestSellers.value = res.data.values
      .filter((x) => String(x.id) !== String(route.params.id))
      .slice(0, 6)
      .map((x) => new ProductComponentValue(x as any))
  }
}

const loadSavedLists = async () => {
  if (!loginStore.isLogged) {
    savedLists.value = []
    return
  }
  const res = await customerSaveService.getList()
  if (res.isSuccess && Array.isArray(res.data)) {
    savedLists.value = res.data
  }
}

const addToCart = async () => {
  const res = await cartStore.addOrUpdate(product.value.id, productCartCount.value, selectedVariation.value)
  if (res.isSuccess) {
    await cartStore.loadCart()
    toast.success('Added to your cart.')
  }
}

const toggleListDropdown = async () => {
  showListDropdown.value = !showListDropdown.value
  if (showListDropdown.value && loginStore.isLogged) {
    await loadSavedLists()
  }
}

const toggleProductInList = async (list: CustomerSave) => {
  if (!currentProductId.value) return
  const exists = isProductInList(list)
  const res = exists
    ? await customerSaveService.removeItem(list.id, currentProductId.value)
    : await customerSaveService.addItem(list.id, currentProductId.value)

  if (res.isSuccess) {
    toast.success(exists ? `Removed from "${list.name}".` : `Saved to "${list.name}".`)
    await loadSavedLists()
  }
}

const copyProductLink = async () => {
  try {
    await navigator.clipboard.writeText(window.location.href)
    toast.success('Product link copied to clipboard.')
  } catch {
    toast.info(window.location.href)
  }
  showShareDropdown.value = false
}

const whatsappShareUrl = computed(
  () => `https://wa.me/?text=${encodeURIComponent(`${product.value.name} - ${window.location.href}`)}`
)

const twitterShareUrl = computed(
  () => `https://twitter.com/intent/tweet?text=${encodeURIComponent(product.value.name)}&url=${encodeURIComponent(window.location.href)}`
)

onMounted(async () => {
  await Promise.all([loadProduct(), loadBestSellers(), loadSavedLists()])
})

watch(
  () => route.params.id,
  async () => {
    await Promise.all([loadProduct(), loadBestSellers()])
  }
)
</script>

<template>
  <PageBannerComponent :breadcrumbList="breadcrumbList" :title="product.name" />
  <div class="container mb-5">
    <div class="row justify-content-center theme_bg_3 mt-5 pt-4 pb-4">
      <div class="col-md-8 col-lg-5">
        <Carousel v-if="product.images.length > 0" :items="1" :nav="product.images.length > 1">
          <img v-for="img in product.images" :key="img" :src="img" :alt="product.name" class="product_gallery_img" />
        </Carousel>
      </div>
      <div class="col-lg-6 product_description">
        <h3 class="text_theme">{{ product.name }}</h3>
        <h4>${{ product.price }}</h4>

        <div v-for="(variation, index) in product.variation || []" :key="variation.id || index" class="mt-3">
          <h6 class="text_theme mb-1">Select {{ variation.name }}</h6>
          <v-chip-group
            v-if="variation.id"
            v-model="selectedVariation[variation.id]"
            selected-class="text-primary"
            column
          >
            <v-chip v-for="tag in variation.value" :key="tag" :value="tag" label>
              {{ tag }}
            </v-chip>
          </v-chip-group>
        </div>

        <div class="product_cart_section mt-3">
          <QuantityCounterComponent v-model="productCartCount" class="me-3" />
          <button type="button" class="btn btn-primary" :disabled="uiStore.isLoading" @click="addToCart">
            <FontAwesomeIcon icon="cart-shopping" class="me-2" />Add to Cart
          </button>
        </div>

        <div class="product_boxs_section">
          <div><FontAwesomeIcon icon="truck" /> Fast Delivery</div>
          <div><FontAwesomeIcon icon="shield-halved" /> 14-Day Return Guarantee</div>
          <div><FontAwesomeIcon icon="credit-card" /> Secure Payment</div>
        </div>

        <hr />

        <div class="product_buttons_section">
          <div class="save_btn_outer" v-on-click-outside-handler="() => (showListDropdown = false)">
            <button
              type="button"
              :class="['btn show_list_dropdown', { active: showListDropdown }]"
              @click="toggleListDropdown"
            >
              <FontAwesomeIcon :icon="[isSavedAnywhere ? 'fas' : 'far', 'bookmark']" class="me-1" />
              {{ isSavedAnywhere ? 'Saved' : 'Save' }}
            </button>
            <div v-if="showListDropdown" class="save_btn_dropdown theme_border shadow-sm">
              <h6 class="text_theme mb-2">Save to List</h6>
              <template v-if="!loginStore.isLogged">
                <p class="small text-muted mb-2">Sign in to save products to your lists.</p>
                <RouterLink :to="{ name: router_names.login }" class="btn btn-outline-primary btn-sm w-100">
                  Login
                </RouterLink>
              </template>
              <template v-else>
                <div v-if="savedLists.length === 0" class="small text-muted mb-2">
                  No lists created yet.
                </div>
                <ul v-else class="mb-2">
                  <li v-for="list in savedLists" :key="list.id">
                    <button type="button" class="btn btn-sm" @click="toggleProductInList(list)">
                      <span>{{ list.name }}</span>
                      <FontAwesomeIcon :icon="[isProductInList(list) ? 'fas' : 'far', 'bookmark']" />
                    </button>
                  </li>
                </ul>
                <RouterLink
                  :to="{ name: router_names.user_savelist }"
                  class="btn btn-outline-primary btn-sm w-100 mt-1"
                >
                  Manage Lists
                </RouterLink>
              </template>
            </div>
          </div>

          <div class="share_btn_outer" v-on-click-outside-handler="() => (showShareDropdown = false)">
            <button
              type="button"
              :class="['btn', { active: showShareDropdown }]"
              @click="showShareDropdown = !showShareDropdown"
            >
              <FontAwesomeIcon icon="share" class="me-1" />Share
            </button>
            <div v-if="showShareDropdown" class="share_btn_dropdown theme_border shadow-sm">
              <button type="button" class="share_circle_btn" title="Copy Link" @click="copyProductLink">
                <FontAwesomeIcon icon="link" />
              </button>
              <a
                :href="whatsappShareUrl"
                target="_blank"
                rel="noopener noreferrer"
                class="share_circle_btn"
                title="Share on WhatsApp"
              >
                <FontAwesomeIcon :icon="['fab', 'whatsapp']" />
              </a>
              <a
                :href="twitterShareUrl"
                target="_blank"
                rel="noopener noreferrer"
                class="share_circle_btn"
                title="Share on X"
              >
                <FontAwesomeIcon :icon="['fab', 'twitter']" />
              </a>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="row mt-4">
      <div class="col-12">
        <Tabs>
          <Tab name="Details">
            <div v-if="product.description" v-html="product.description"></div>
            <p v-else class="text-muted">No detailed description available for this product.</p>
          </Tab>
          <Tab name="Comments">
            <div class="py-4 text-center text-muted">
              No reviews yet. Customer reviews will be available soon.
            </div>
          </Tab>
          <Tab name="Questions">
            <div class="py-4 text-center text-muted">
              No questions yet. Product Q&amp;A will be available soon.
            </div>
          </Tab>
        </Tabs>
      </div>

      <template v-if="bestSellers.length > 0">
        <h2 class="text-center text_theme mt-5">You May Also Like</h2>
        <div class="divider_line mb-4"></div>
        <div class="col-12">
          <Carousel :loop="true" :responsive="{ 0: { items: 1, nav: false }, 768: { items: 2 }, 992: { items: 3 } }">
            <div v-for="pr in bestSellers" :key="pr.id" class="p-2">
              <ProductComponent :value="pr" />
            </div>
          </Carousel>
        </div>
      </template>
    </div>
  </div>
</template>

<style scoped>
.product_gallery_img {
  width: 100%;
  aspect-ratio: 4 / 5;
  object-fit: cover;
  border-radius: 4px;
}

.product_cart_section {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
  align-items: center;
}

.product_boxs_section {
  display: flex;
  width: 100%;
  justify-content: space-between;
  margin-top: 25px;
  gap: 12px;
}

.product_boxs_section > div {
  padding: 10px 14px;
  border: 1px dashed rgba(0, 0, 0, 0.35);
  display: flex;
  align-items: center;
  gap: 10px;
  font-size: 14px;
  flex: 1;
}

.product_buttons_section {
  display: flex;
  width: 100%;
  column-gap: 20px;
}

.save_btn_outer,
.share_btn_outer {
  position: relative;
}

.save_btn_dropdown {
  position: absolute;
  background-color: white;
  width: 260px;
  padding: 15px;
  left: 0;
  margin-top: 8px;
  z-index: 50;
  border-radius: 6px;
}

.save_btn_dropdown ul {
  list-style-type: none;
  padding: 0;
  margin: 0;
}

.save_btn_dropdown ul button {
  width: 100%;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.share_btn_dropdown {
  position: absolute;
  display: flex;
  justify-content: space-between;
  background-color: white;
  padding: 6px;
  column-gap: 6px;
  left: 0;
  border-radius: 30px;
  margin-top: 8px;
  z-index: 50;
}

.share_circle_btn {
  border: 1px solid var(--first-color);
  border-radius: 50%;
  width: 42px;
  height: 42px;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: 0.25s;
  color: var(--first-color);
  background: white;
  cursor: pointer;
}

.share_circle_btn:hover {
  background: var(--first-color);
  color: white;
}

@media (max-width: 768px) {
  .product_boxs_section {
    flex-direction: column;
  }
}
</style>
