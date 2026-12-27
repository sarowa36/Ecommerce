<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { Tabs, Tab } from 'vue3-tabs-component'
import { VChipGroup, VChip, VRating } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import Carousel from '@/components/Carousel.vue'
import { ProductComponent, ProductComponentValue } from '@/components/productComponent'
import { QuantityCounterComponent } from '@/components/quantityCounterComponent'
import { PageBannerComponent, BreadcrumbValue } from '@/components/pageBannerComponent'
import useCartStore from '@/stores/CartStore'
import { useLoginStore } from '@/stores/LoginStore'
import { useCategoryStore } from '@/stores/CategoryStore'
import { useUiStore } from '@/stores/uiStore'
import { customerSaveService, productService, questionService, reviewService } from '@/services'
import { router_names } from '@/router'
import type {
  ApiErrorMap,
  CustomerSave,
  ProductDetail,
  ProductQuestionDto,
  ProductReviewSummaryDto
} from '@/types'

const route = useRoute()
const router = useRouter()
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
  compareAtPrice: null,
  stock: 20,
  categoryId: null,
  variation: [],
  variantStocks: null,
  rating: 0,
  reviewCount: 0
})

const buildVariantKey = (selections: Record<string, string>) =>
  Object.entries(selections)
    .filter(([k, v]) => k && v)
    .sort(([a], [b]) => (a < b ? -1 : a > b ? 1 : 0))
    .map(([k, v]) => `${k.trim()}:${v.trim()}`)
    .join('|')

const activeVariations = computed(() =>
  (product.value.variation || []).filter((v) => v.id && v.value && v.value.length > 0)
)

const discountPercentage = computed(() => {
  const sale = Number(product.value.price)
  const orig = Number(product.value.compareAtPrice ?? 0)
  if (!Number.isFinite(sale) || !Number.isFinite(orig) || sale <= 0 || orig <= sale) return 0
  return Math.round(((orig - sale) / orig) * 100)
})

const selectedAvailableStock = computed(() => {
  const totalStock = Math.max(0, Number(product.value.stock ?? 0))
  const vStocks = product.value.variantStocks
  if (activeVariations.value.length === 0 || !Array.isArray(vStocks) || vStocks.length === 0) {
    return totalStock
  }

  const chosenEntries = Object.entries(selectedVariation.value).filter(([, val]) => Boolean(val))
  if (chosenEntries.length === 0) return totalStock

  if (chosenEntries.length === activeVariations.value.length) {
    const key = buildVariantKey(selectedVariation.value)
    const found = vStocks.find((vs) => vs.key === key || buildVariantKey(vs.selections || {}) === key)
    return found ? Math.max(0, found.stock) : 0
  }

  // Partial selection: sum matching combinations so customer immediately sees remaining stock for their partial pick.
  return vStocks
    .filter((vs) => chosenEntries.every(([k, val]) => vs.selections?.[k] === val))
    .reduce((sum, vs) => sum + Math.max(0, vs.stock), 0)
})

const isOptionOutOfStock = (variationId: string, optionValue: string) => {
  const vStocks = product.value.variantStocks
  if (!Array.isArray(vStocks) || vStocks.length === 0) {
    return (product.value.stock ?? 0) <= 0
  }

  const otherSelections = Object.entries(selectedVariation.value).filter(
    ([k, val]) => k !== variationId && Boolean(val)
  )

  const matching = vStocks.filter(
    (vs) =>
      vs.selections?.[variationId] === optionValue &&
      otherSelections.every(([k, val]) => vs.selections?.[k] === val)
  )

  return matching.length > 0 && matching.every((vs) => (vs.stock ?? 0) <= 0)
}

watch(selectedAvailableStock, (avail) => {
  if (avail > 0 && productCartCount.value > avail) {
    productCartCount.value = avail
  } else if (avail === 0) {
    productCartCount.value = 1
  }
})
const bestSellers = ref<ProductComponentValue[]>([])
const savedLists = ref<CustomerSave[]>([])
const showListDropdown = ref(false)
const showShareDropdown = ref(false)

// Reviews state
const reviewSummary = ref<ProductReviewSummaryDto>({
  averageRating: 0,
  reviewCount: 0,
  canReview: false,
  hasReviewed: false,
  reviews: []
})
const reviewForm = ref({ rating: 5, comment: '' })
const reviewErrors = ref<ApiErrorMap>({})

// Questions state
const questions = ref<ProductQuestionDto[]>([])
const questionText = ref('')
const questionErrors = ref<ApiErrorMap>({})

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

const currentProductId = computed(() => Number(product.value.id || route.params.id))

const isProductInList = (list: CustomerSave) =>
  list.items?.some((item) => item.product?.id === currentProductId.value) ?? false

const isSavedAnywhere = computed(() => savedLists.value.some(isProductInList))

const formatDate = (iso: string | null) => {
  if (!iso) return ''
  return new Date(iso).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  })
}

const sanitizedDescription = computed(() => {
  const raw = product.value.description
  if (!raw) return ''
  if (typeof DOMParser === 'undefined') return raw
  const doc = new DOMParser().parseFromString(raw, 'text/html')
  doc.querySelectorAll('script, iframe, object, embed, link, meta').forEach((el) => el.remove())
  doc.querySelectorAll('*').forEach((el) => {
    Array.from(el.attributes).forEach((attr) => {
      const name = attr.name.toLowerCase()
      const val = attr.value.trim().toLowerCase()
      if (name.startsWith('on') || ((name === 'href' || name === 'src') && val.startsWith('javascript:'))) {
        el.removeAttribute(attr.name)
      }
    })
  })
  return doc.body.innerHTML
})

const loadProduct = async () => {
  const id = String(route.params.id || '')
  if (!id) return

  selectedVariation.value = {}
  productCartCount.value = 1
  const res = await productService.getById(id)
  if (res.isSuccess && res.data) {
    product.value = res.data
  } else if (res.status === 404) {
    router.replace({ name: router_names.not_found })
  }
}

const loadReviews = async () => {
  const id = String(route.params.id || '')
  if (!id) return
  const res = await reviewService.getByProduct(id)
  if (res.isSuccess && res.data) {
    reviewSummary.value = res.data
  }
}

const loadQuestions = async () => {
  const id = String(route.params.id || '')
  if (!id) return
  const res = await questionService.getByProduct(id)
  if (res.isSuccess && Array.isArray(res.data)) {
    questions.value = res.data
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
  const cleanedVariation: Record<string, string> = {}
  Object.entries(selectedVariation.value).forEach(([key, val]) => {
    if (key && val) cleanedVariation[key] = val
  })
  const res = await cartStore.addOrUpdate(product.value.id, productCartCount.value, cleanedVariation)
  if (res.isSuccess) {
    await cartStore.loadCart()
    toast.success('Added to your cart.')
  }
}

const submitReview = async () => {
  reviewErrors.value = {}
  const res = await reviewService.create({
    productId: currentProductId.value,
    rating: reviewForm.value.rating,
    comment: reviewForm.value.comment
  })
  if (res.isSuccess) {
    toast.success('Thank you for your review!')
    reviewForm.value = { rating: 5, comment: '' }
    await loadReviews()
  } else {
    reviewErrors.value = res.data || {}
  }
}

const deleteReview = async (reviewId: number) => {
  const res = await reviewService.remove(reviewId)
  if (res.isSuccess) {
    toast.success('Your review was deleted.')
    await loadReviews()
  }
}

const voteReview = async (reviewId: number, isHelpful: boolean) => {
  if (!loginStore.isLogged) {
    toast.warning('Please sign in to vote on reviews.')
    return
  }
  const res = await reviewService.vote(reviewId, isHelpful)
  if (res.isSuccess) {
    await loadReviews()
  }
}

const submitQuestion = async () => {
  questionErrors.value = {}
  const res = await questionService.ask({
    productId: currentProductId.value,
    questionText: questionText.value
  })
  if (res.isSuccess) {
    toast.success('Question submitted! You can track answers in My Questions.')
    questionText.value = ''
  } else {
    questionErrors.value = res.data || {}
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

const loadAll = async () => {
  await Promise.all([loadProduct(), loadReviews(), loadQuestions(), loadBestSellers(), loadSavedLists()])
}

onMounted(loadAll)
watch(() => route.params.id, loadAll)
</script>

<template>
  <PageBannerComponent :breadcrumbList="breadcrumbList" :title="product.name" />
  <div class="container mb-5">
    <div class="row justify-content-center theme_bg_3 mt-3 mt-md-5 py-3 py-md-4 px-1 px-md-2 rounded">
      <div class="col-md-8 col-lg-5">
        <Carousel v-if="product.images.length > 0" :items="1" :nav="product.images.length > 1">
          <img v-for="img in product.images" :key="img" :src="img" :alt="product.name" class="product_gallery_img" />
        </Carousel>
      </div>
      <div class="col-lg-6 product_description mt-4 mt-lg-0">
        <h3 class="theme_heading">{{ product.name }}</h3>
        <div class="d-flex align-items-center flex-wrap gap-2">
          <h4 class="text_theme fw-semibold mb-0">${{ product.price }}</h4>
          <del v-if="discountPercentage > 0" class="text-muted fs-5">${{ product.compareAtPrice }}</del>
          <span v-if="discountPercentage > 0" class="theme_badge_solid">Save {{ discountPercentage }}%</span>
        </div>

        <div class="mt-2">
          <span
            v-if="selectedAvailableStock <= 0"
            class="badge bg-danger-subtle text-danger border border-danger-subtle px-2 py-1"
          >
            <FontAwesomeIcon icon="circle-exclamation" class="me-1" />Out of Stock
          </span>
          <span
            v-else-if="selectedAvailableStock <= 5"
            class="badge bg-warning-subtle text-warning-emphasis border border-warning-subtle px-2 py-1"
          >
            <FontAwesomeIcon icon="triangle-exclamation" class="me-1" />Only {{ selectedAvailableStock }} left in stock
          </span>
          <span v-else class="theme_badge">
            <FontAwesomeIcon icon="check" class="me-1" />In Stock ({{ selectedAvailableStock }} available)
          </span>
        </div>

        <div class="d-flex align-items-center gap-2 my-2">
          <v-rating
            :model-value="reviewSummary.averageRating"
            color="#c8922a"
            density="compact"
            size="small"
            half-increments
            readonly
          />
          <span class="fw-semibold">{{ reviewSummary.averageRating.toFixed(1) }}</span>
          <span class="text-muted small">
            ({{ reviewSummary.reviewCount }} {{ reviewSummary.reviewCount === 1 ? 'review' : 'reviews' }})
          </span>
        </div>

        <div
          v-for="(variation, index) in activeVariations"
          :key="variation.id || index"
          class="mt-3"
        >
          <h6 class="text_theme mb-1">Select {{ variation.name }}</h6>
          <v-chip-group
            v-if="variation.id"
            v-model="selectedVariation[variation.id]"
            selected-class="variation_chip_active"
            column
          >
            <v-chip
              v-for="tag in variation.value"
              :key="tag"
              :value="tag"
              variant="outlined"
              label
              :class="{ 'text-decoration-line-through opacity-75': isOptionOutOfStock(variation.id, tag) }"
            >
              {{ tag }}
              <span v-if="isOptionOutOfStock(variation.id, tag)" class="ms-1 small">(Out)</span>
            </v-chip>
          </v-chip-group>
        </div>

        <div class="product_cart_section mt-3">
          <QuantityCounterComponent
            v-model="productCartCount"
            :max="Math.max(1, Math.min(99, selectedAvailableStock))"
          />
          <button
            type="button"
            class="btn btn-primary product_add_cart_btn"
            :disabled="uiStore.isLoading || selectedAvailableStock <= 0"
            @click="addToCart"
          >
            <FontAwesomeIcon icon="cart-shopping" class="me-2" />
            {{ selectedAvailableStock <= 0 ? 'Out of Stock' : 'Add to Cart' }}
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
        <Tabs :options="{ useUrlFragment: false }">
          <Tab id="details" name="Details">
            <div v-if="sanitizedDescription" v-html="sanitizedDescription"></div>
            <p v-else class="text-muted">No detailed description available for this product.</p>
          </Tab>

          <Tab id="comments" :name="`Comments (${reviewSummary.reviewCount})`">
            <div class="mb-4">
              <div v-if="reviewSummary.canReview" class="theme_card p-3 p-md-4 mb-4">
                <h5 class="theme_heading mb-2">Write a Review</h5>
                <div class="mb-2 d-flex align-items-center gap-2">
                  <span class="small text-muted">Your Rating:</span>
                  <v-rating v-model="reviewForm.rating" color="#c8922a" density="compact" hover />
                </div>
                <textarea
                  v-model="reviewForm.comment"
                  class="form-control mb-2"
                  rows="3"
                  placeholder="Share your experience with this product..."
                ></textarea>
                <div v-if="reviewErrors.comment" class="text-danger small mb-2">{{ reviewErrors.comment }}</div>
                <div v-if="reviewErrors.modelOnly" class="text-danger small mb-2">{{ reviewErrors.modelOnly }}</div>
                <button
                  type="button"
                  class="btn btn-primary btn-sm px-4"
                  :disabled="uiStore.isLoading"
                  @click="submitReview"
                >
                  Submit Review
                </button>
              </div>

              <div v-else-if="reviewSummary.hasReviewed" class="theme_notice small">
                You have already submitted a review for this product.
              </div>

              <div v-else-if="loginStore.isLogged" class="theme_notice_muted small">
                Only verified customers who have received this product can write a review.
              </div>

              <div v-else class="theme_notice_muted small d-flex justify-content-between align-items-center flex-wrap gap-2">
                <span>Purchased this item? Sign in to leave a verified review.</span>
                <RouterLink :to="{ name: router_names.login, query: { ReturnUrl: route.fullPath } }" class="btn btn-outline-primary btn-sm">
                  Sign In
                </RouterLink>
              </div>
            </div>

            <div v-if="reviewSummary.reviews.length === 0" class="py-4 text-center text-muted">
              No customer reviews yet.
            </div>

            <div v-else class="d-flex flex-column gap-3">
              <div v-for="rev in reviewSummary.reviews" :key="rev.id" class="theme_card p-3 p-md-4">
                <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-2">
                  <div class="d-flex align-items-center gap-2">
                    <v-rating :model-value="rev.rating" color="#c8922a" density="compact" size="x-small" readonly />
                    <span class="fw-medium text_theme">{{ rev.userName }}</span>
                    <span class="text-muted small">· {{ formatDate(rev.createDate) }}</span>
                  </div>
                  <button
                    v-if="rev.isOwner"
                    type="button"
                    class="btn btn-outline-danger btn-sm"
                    @click="deleteReview(rev.id)"
                  >
                    <FontAwesomeIcon icon="trash" class="me-1" />Delete
                  </button>
                </div>

                <p class="theme_bg_3 p-3 mb-2 white-space-pre-line">{{ rev.comment }}</p>

                <div class="d-flex align-items-center gap-2 small">
                  <span class="text-muted">Helpful?</span>
                  <button
                    type="button"
                    class="btn btn-sm"
                    :class="rev.userVote === true ? 'btn-primary' : 'btn-outline-secondary'"
                    @click="voteReview(rev.id, true)"
                  >
                    <FontAwesomeIcon :icon="[rev.userVote === true ? 'fas' : 'far', 'thumbs-up']" class="me-1" />
                    {{ rev.helpfulCount }}
                  </button>
                  <button
                    type="button"
                    class="btn btn-sm"
                    :class="rev.userVote === false ? 'btn-danger' : 'btn-outline-secondary'"
                    @click="voteReview(rev.id, false)"
                  >
                    <FontAwesomeIcon :icon="[rev.userVote === false ? 'fas' : 'far', 'thumbs-down']" class="me-1" />
                    {{ rev.notHelpfulCount }}
                  </button>
                </div>
              </div>
            </div>
          </Tab>

          <Tab id="questions" :name="`Questions (${questions.length})`">
            <div class="mb-4">
              <div v-if="loginStore.isLogged" class="theme_card p-3 p-md-4 mb-4">
                <h5 class="theme_heading mb-2">Ask a Question</h5>
                <textarea
                  v-model="questionText"
                  class="form-control mb-2"
                  rows="3"
                  placeholder="Ask the seller about sizing, materials, delivery..."
                ></textarea>
                <div v-if="questionErrors.questionText" class="text-danger small mb-2">
                  {{ questionErrors.questionText }}
                </div>
                <button
                  type="button"
                  class="btn btn-primary btn-sm px-4"
                  :disabled="uiStore.isLoading"
                  @click="submitQuestion"
                >
                  Submit Question
                </button>
              </div>
              <div v-else class="theme_notice_muted small d-flex justify-content-between align-items-center flex-wrap gap-2">
                <span>Have a question about this product? Sign in to ask the seller.</span>
                <RouterLink :to="{ name: router_names.login, query: { ReturnUrl: route.fullPath } }" class="btn btn-outline-primary btn-sm">
                  Sign In
                </RouterLink>
              </div>
            </div>

            <div v-if="questions.length === 0" class="py-4 text-center text-muted">
              No answered questions for this product yet.
            </div>

            <div v-else class="d-flex flex-column gap-3">
              <div v-for="q in questions" :key="q.id" class="theme_card p-3 p-md-4">
                <div class="small text-muted mb-1">{{ q.userName }} · {{ formatDate(q.createDate) }}</div>
                <div class="fw-medium mb-2">{{ q.questionText }}</div>
                <div v-if="q.answerText" class="question_answer_box p-3">
                  <div class="small fw-semibold text_theme mb-1">
                    Seller Answer <span v-if="q.answeredAt" class="fw-normal text-muted">· {{ formatDate(q.answeredAt) }}</span>
                  </div>
                  <div>{{ q.answerText }}</div>
                </div>
              </div>
            </div>
          </Tab>
        </Tabs>
      </div>

      <template v-if="bestSellers.length > 0">
        <h2 class="text-center theme_heading mt-5">You May Also Like</h2>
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
  border-radius: var(--bs-border-radius);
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
  max-width: calc(100vw - 32px);
  padding: 15px;
  left: 0;
  margin-top: 8px;
  z-index: 50;
  border-radius: var(--bs-border-radius);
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

.question_answer_box {
  background-color: var(--fifth-color);
  border-left: 3px solid var(--first-color);
}

@media (max-width: 768px) {
  .product_boxs_section {
    flex-direction: column;
  }

  .product_add_cart_btn {
    flex: 1 1 160px;
  }
}
</style>
