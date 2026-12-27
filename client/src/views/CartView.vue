<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { VStepper, VSelect } from 'vuetify/components'
import { useToast } from 'vue-toastification'
import Carousel from '@/components/Carousel.vue'
import { ProductComponentValue, ProductComponent } from '@/components/productComponent'
import { QuantityCounterComponent } from '@/components/quantityCounterComponent'
import TextBox from '@/components/TextBox.vue'
import { useCartStore, type CartItem } from '@/stores/CartStore'
import { useLoginStore } from '@/stores/LoginStore'
import { useUiStore } from '@/stores/uiStore'
import { addressService, couponService, paymentService, productService } from '@/services'
import { router_names } from '@/router'
import type { AddressDto, ApiErrorMap, CouponCalculationDto, PricingConfigDto } from '@/types'

const route = useRoute()
const toast = useToast()
const cartStore = useCartStore()
const loginStore = useLoginStore()
const uiStore = useUiStore()

const currentStep = ref(route.query.step === 'checkout' ? 2 : 1)
const recommendedProducts = ref<ProductComponentValue[]>([])
const addresses = ref<AddressDto[]>([])
const pricingConfig = ref<PricingConfigDto>({
  standardShippingFee: 14.9,
  freeShippingThreshold: 150
})

const couponInput = ref('')
const couponError = ref('')
const appliedCoupon = ref<CouponCalculationDto | null>(null)

const checkoutForm = ref({
  selectedAddressId: null as number | null,
  targetName: '',
  targetPhone: ''
})
const errors = ref<ApiErrorMap>({})

const shippingFee = computed(() => {
  if (cartStore.subtotal <= 0) return 0
  return cartStore.subtotal >= pricingConfig.value.freeShippingThreshold
    ? 0
    : pricingConfig.value.standardShippingFee
})

const remainingForFreeShipping = computed(() =>
  Math.max(0, pricingConfig.value.freeShippingThreshold - cartStore.subtotal)
)

const freeShippingProgress = computed(() => {
  if (pricingConfig.value.freeShippingThreshold <= 0) return 100
  return Math.min(100, Math.round((cartStore.subtotal / pricingConfig.value.freeShippingThreshold) * 100))
})

const discountAmount = computed(() => appliedCoupon.value?.discountAmount ?? 0)

const finalPayableTotal = computed(() => {
  if (cartStore.subtotal <= 0) return 0
  return Math.max(1, cartStore.subtotal - discountAmount.value + shippingFee.value)
})

const hasOutOfStockCartItems = computed(() =>
  cartStore.items.some((item) => item.availableStock <= 0 || item.quantity > item.availableStock)
)

const applyCoupon = async () => {
  couponError.value = ''
  const code = couponInput.value.trim()
  if (!code) {
    couponError.value = 'Please enter a coupon code.'
    return
  }

  const res = await couponService.validate(code, cartStore.subtotal)
  if (res.isSuccess && res.data) {
    appliedCoupon.value = res.data
    couponInput.value = res.data.code
    toast.success(`Coupon ${res.data.code} applied!`)
  } else {
    appliedCoupon.value = null
    const errData = (res.data as any) || {}
    couponError.value = errData.couponCode || errData.modelOnly || 'Invalid coupon code.'
  }
}

const removeCoupon = () => {
  appliedCoupon.value = null
  couponInput.value = ''
  couponError.value = ''
}

watch(
  () => cartStore.subtotal,
  async (newSubtotal) => {
    if (!appliedCoupon.value) return
    if (newSubtotal <= 0) {
      appliedCoupon.value = null
      return
    }
    const res = await couponService.validate(appliedCoupon.value.code, newSubtotal)
    if (res.isSuccess && res.data) {
      appliedCoupon.value = res.data
    } else {
      appliedCoupon.value = null
      couponError.value = 'Coupon removed because cart subtotal no longer meets requirements.'
    }
  }
)

const updateItemQuantity = async (item: CartItem, newQuantity: number) => {
  if (newQuantity < 1) return
  const res = await cartStore.updateQuantity(item.id, newQuantity)
  if (res.isSuccess) {
    await cartStore.loadCart()
  }
}

const deleteCartItem = async (item: CartItem) => {
  const res = await cartStore.delete(item.id)
  if (res.isSuccess) {
    await cartStore.loadCart()
  }
}

const checkout = async () => {
  errors.value = {}
  const response = await paymentService.startPayment({
    ...checkoutForm.value,
    couponCode: appliedCoupon.value?.code || null
  })
  if (!response.isSuccess) {
    errors.value = response.data || {}
    if (errors.value.couponCode) {
      couponError.value = errors.value.couponCode
    }
  }
}

const loadPricingConfig = async () => {
  const res = await couponService.getPricingConfig()
  if (res.isSuccess && res.data) {
    pricingConfig.value = res.data
  }
}

const loadProducts = async () => {
  const res = await productService.getCatalogList({ page: 1, sort: 0 })
  if (res.isSuccess && Array.isArray(res.data?.values)) {
    recommendedProducts.value = res.data.values
      .slice(0, 6)
      .map((x) => new ProductComponentValue(x as any))
  }
}

const loadAddresses = async () => {
  if (!loginStore.isLogged) {
    addresses.value = []
    return
  }
  const response = await addressService.getList()
  if (response.isSuccess && Array.isArray(response.data)) {
    addresses.value = response.data
    if (!checkoutForm.value.selectedAddressId && addresses.value.length > 0) {
      checkoutForm.value.selectedAddressId = addresses.value[0].id
    }
  }
}

watch(
  () => route.query.step,
  (step) => {
    currentStep.value = step === 'checkout' ? 2 : 1
  }
)

onMounted(async () => {
  if (loginStore.isLogged) {
    checkoutForm.value.targetName = loginStore.fullName
    checkoutForm.value.targetPhone = loginStore.user.phoneNumber || ''
  }
  await Promise.all([loadPricingConfig(), loadProducts(), loadAddresses()])
})
</script>

<template>
  <div class="theme_bg_3 mb-5">
    <div class="container-lg py-3 py-md-5 cart_stepper_wrapper">
      <v-stepper v-model="currentStep" :items="['Items', 'Address & Payment']" editable elevation="0" class="theme_border">
        <template v-slot:item.1>
          <div class="row py-2 py-md-4">
            <div class="col-xl-8">
              <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
                <h3 class="mb-0 theme_heading">Your Cart</h3>
              </div>

              <div v-if="cartStore.items.length > 0 && pricingConfig.freeShippingThreshold > 0" class="free_shipping_box mb-3 p-3 bg-white theme_border">
                <div class="d-flex justify-content-between align-items-center small mb-2">
                  <span v-if="remainingForFreeShipping > 0">
                    <FontAwesomeIcon icon="truck" class="text_theme me-1" />
                    Add <strong>${{ remainingForFreeShipping.toFixed(2) }}</strong> more to unlock <strong>FREE Shipping</strong>!
                  </span>
                  <span v-else class="text_theme fw-semibold">
                    <FontAwesomeIcon icon="check-circle" class="me-1" />
                    You have unlocked FREE Shipping!
                  </span>
                  <span class="text-muted">{{ freeShippingProgress }}%</span>
                </div>
                <div class="progress" style="height: 7px">
                  <div
                    class="progress-bar"
                    role="progressbar"
                    :style="{ width: `${freeShippingProgress}%`, backgroundColor: 'var(--first-color)' }"
                  ></div>
                </div>
              </div>

              <div v-if="cartStore.items.length === 0" class="theme_card p-4 p-md-5 text-center">
                <FontAwesomeIcon icon="bag-shopping" class="fs-1 text_theme mb-3" />
                <h5 class="theme_heading">Your cart is empty</h5>
                <p class="text-muted mb-3">Discover our collection and add items to your cart.</p>
                <RouterLink :to="{ name: router_names.shop }" class="btn btn-primary">
                  Start Shopping
                </RouterLink>
              </div>

              <div v-else class="cart_products">
                <div v-for="item in cartStore.items" :key="item.id" class="cart_product bg-white p-3 theme_border">
                  <RouterLink
                    :to="{ name: router_names.product, params: { id: item.productId } }"
                    class="cart_product_img_link"
                  >
                    <img class="cart_product_image" :src="item.productImage" :alt="item.productName" />
                  </RouterLink>
                  <div class="cart_product_meta">
                    <RouterLink
                      :to="{ name: router_names.product, params: { id: item.productId } }"
                      class="h5 cart_product_title text_theme d-block mb-1"
                    >
                      {{ item.productName }}
                    </RouterLink>
                    <div
                      v-for="variation in item.variation"
                      :key="variation.id"
                      class="cart_product_variation small"
                    >
                      {{ variation.name }}: {{ variation.value }}
                    </div>
                    <div v-if="item.availableStock <= 0" class="small text-danger fw-medium mt-1">
                      Out of stock — please remove this item
                    </div>
                    <div v-else-if="item.quantity > item.availableStock" class="small text-danger fw-medium mt-1">
                      Only {{ item.availableStock }} left — please reduce quantity
                    </div>
                    <div v-else-if="item.availableStock <= 5" class="small text-warning-emphasis mt-1">
                      Only {{ item.availableStock }} left in stock
                    </div>
                  </div>
                  <div class="cart_product_price">
                    <span class="small text-muted d-md-block">Price</span>
                    <span class="fw-medium ms-1 ms-md-0">${{ item.productPrice }}</span>
                    <del
                      v-if="item.compareAtPrice && item.compareAtPrice > item.productPrice"
                      class="small text-muted d-block"
                    >
                      ${{ item.compareAtPrice }}
                    </del>
                  </div>
                  <div class="cart_product_qty">
                    <QuantityCounterComponent
                      :model-value="item.quantity"
                      :max="Math.max(1, Math.min(99, item.availableStock || 99))"
                      @update:model-value="(val) => updateItemQuantity(item, val)"
                    />
                  </div>
                  <div class="cart_product_total">
                    <span class="small text-muted d-md-block">Total</span>
                    <span class="fw-semibold text_theme ms-1 ms-md-0">
                      ${{ (item.productPrice * item.quantity).toFixed(2) }}
                    </span>
                  </div>
                  <button
                    type="button"
                    class="btn btn-outline-danger btn-sm cart_product_remove"
                    title="Remove item"
                    @click="deleteCartItem(item)"
                  >
                    <FontAwesomeIcon icon="trash" />
                  </button>
                </div>
              </div>
            </div>

            <div class="col-xl-4 ps-xl-4 mt-4 mt-xl-0">
              <div class="theme_card cart_amount_section p-4">
                <h4 class="theme_heading">Summary</h4>

                <div v-if="cartStore.items.length > 0" class="mt-3 mb-2">
                  <div v-if="appliedCoupon" class="d-flex justify-content-between align-items-center theme_notice_muted py-2 px-3">
                    <div>
                      <FontAwesomeIcon icon="ticket" class="text_theme me-1" />
                      <strong class="text_theme">{{ appliedCoupon.code }}</strong>
                      <span class="small text-muted ms-1">(-${{ appliedCoupon.discountAmount.toFixed(2) }})</span>
                    </div>
                    <button type="button" class="btn btn-sm text-danger p-0" title="Remove coupon" @click="removeCoupon">
                      <FontAwesomeIcon icon="xmark" />
                    </button>
                  </div>
                  <form v-else class="d-flex gap-2" @submit.prevent="applyCoupon">
                    <input
                      v-model="couponInput"
                      type="text"
                      class="form-control form-control-sm"
                      placeholder="Promo / Coupon code"
                    />
                    <button type="submit" class="btn btn-outline-primary btn-sm px-3" :disabled="uiStore.isLoading">
                      Apply
                    </button>
                  </form>
                  <div v-if="couponError" class="text-danger small mt-1">{{ couponError }}</div>
                </div>

                <ul class="cart_summary_list pt-2">
                  <li>
                    <div>Subtotal ({{ cartStore.totalItemCount }} items)</div>
                    <div>${{ cartStore.subtotal.toFixed(2) }}</div>
                  </li>
                  <li v-if="discountAmount > 0">
                    <div>Discount ({{ appliedCoupon?.code }})</div>
                    <div class="text_theme fw-medium">-${{ discountAmount.toFixed(2) }}</div>
                  </li>
                  <li>
                    <div>Shipping</div>
                    <div class="text_theme fw-medium">
                      {{ shippingFee > 0 ? `$${shippingFee.toFixed(2)}` : 'Free' }}
                    </div>
                  </li>
                  <li class="fw-bold text_theme">
                    <div>Total</div>
                    <div>${{ finalPayableTotal.toFixed(2) }}</div>
                  </li>
                </ul>
                <button
                  v-if="cartStore.items.length > 0"
                  type="button"
                  class="btn btn-primary mt-3"
                  :disabled="hasOutOfStockCartItems"
                  @click="currentStep = 2"
                >
                  {{ hasOutOfStockCartItems ? 'Resolve Stock Limits First' : 'Proceed to Checkout' }}
                </button>
              </div>
            </div>
          </div>
        </template>

        <template v-slot:item.2>
          <div class="py-4">
            <div v-if="!loginStore.isLogged" class="text-center py-4">
              <h5 class="text_theme mb-2">Sign in to complete your order</h5>
              <p class="text-muted mb-3">
                Your guest cart items will automatically transfer to your account after signing in.
              </p>
              <RouterLink
                :to="{ name: router_names.login, query: { ReturnUrl: '/User/Cart?step=checkout' } }"
                class="btn btn-primary px-4"
              >
                Sign In to Continue
              </RouterLink>
            </div>

            <div v-else-if="cartStore.items.length === 0" class="text-center py-4">
              <p class="text-muted mb-3">Your cart is empty.</p>
              <RouterLink :to="{ name: router_names.shop }" class="btn btn-primary">Browse Shop</RouterLink>
            </div>

            <div v-else class="row g-3">
              <div v-if="route.query.paymentError === '1'" class="col-12">
                <div class="theme_notice_danger">
                  Payment could not be completed. Your cart items are still saved — please check your card details and try again.
                </div>
              </div>
              <div v-if="errors.modelOnly || errors.couponCode" class="col-12 text-danger text-center">
                {{ errors.modelOnly || errors.couponCode }}
              </div>
              <TextBox
                v-model="checkoutForm.targetName"
                class="col-xl-6"
                :errorMessage="errors.targetName"
                placeholder="Recipient full name"
              />
              <TextBox
                v-model="checkoutForm.targetPhone"
                class="col-xl-6"
                :errorMessage="errors.targetPhone"
                placeholder="Recipient phone number"
              />
              <div class="col-12">
                <div v-if="addresses.length === 0" class="theme_notice_muted d-flex justify-content-between align-items-center flex-wrap gap-2">
                  <span>You don't have a saved delivery address yet.</span>
                  <RouterLink :to="{ name: router_names.user_address }" class="btn btn-outline-primary btn-sm">
                    Add Delivery Address
                  </RouterLink>
                </div>
                <v-select
                  v-else
                  v-model="checkoutForm.selectedAddressId"
                  label="Select Delivery Address"
                  :items="addresses"
                  item-title="name"
                  item-value="id"
                  :error-messages="errors.selectedAddressId"
                />
              </div>

              <div class="col-12">
                <div class="theme_notice_muted d-flex flex-wrap justify-content-between align-items-center gap-2 small">
                  <span>
                    Subtotal: <strong>${{ cartStore.subtotal.toFixed(2) }}</strong>
                    <template v-if="discountAmount > 0">
                      · Coupon ({{ appliedCoupon?.code }}): <strong class="text_theme">-${{ discountAmount.toFixed(2) }}</strong>
                    </template>
                    · Shipping: <strong>{{ shippingFee > 0 ? `$${shippingFee.toFixed(2)}` : 'Free' }}</strong>
                  </span>
                  <span class="fs-6 text_theme fw-bold">Total: ${{ finalPayableTotal.toFixed(2) }}</span>
                </div>
              </div>

              <div class="col-12 d-flex justify-content-between align-items-center flex-wrap gap-2">
                <button
                  type="button"
                  class="btn btn-outline-primary px-4"
                  @click="currentStep = 1"
                >
                  <FontAwesomeIcon icon="arrow-left" class="me-2" />Back to Cart
                </button>
                <button
                  type="button"
                  class="btn btn-primary px-5 w-100 w-sm-auto pay_submit_btn"
                  :disabled="uiStore.isLoading || addresses.length === 0 || hasOutOfStockCartItems"
                  @click="checkout"
                >
                  Pay ${{ finalPayableTotal.toFixed(2) }}
                </button>
              </div>
            </div>
          </div>
        </template>
      </v-stepper>
    </div>
  </div>

  <div v-if="recommendedProducts.length > 0" class="container">
    <div class="row">
      <h2 class="text-center theme_heading">Best Sellers</h2>
      <div class="divider_line"></div>
      <div class="col-12 mt-4 mb-5">
        <Carousel
          :loop="true"
          :responsive="{ 0: { items: 1, nav: false }, 768: { items: 3 }, 992: { items: 4 } }"
        >
          <div v-for="pr in recommendedProducts" :key="pr.id" class="p-2">
            <ProductComponent :value="pr" />
          </div>
        </Carousel>
      </div>
    </div>
  </div>
</template>

<style scoped>
.free_shipping_box {
  border-radius: var(--bs-border-radius);
}

.cart_product {
  display: grid;
  grid-template-columns: 100px 1fr 85px 135px 95px 44px;
  gap: 12px;
  width: 100%;
  align-items: center;
  margin-bottom: 16px;
  border-radius: var(--bs-border-radius);
}

.cart_summary_list {
  padding: 0;
  list-style: none;
}

.cart_summary_list > li {
  display: flex;
  justify-content: space-between;
  padding: 8px 4px;
}

.cart_summary_list > li:last-child {
  border-top: 1px solid color-mix(in srgb, var(--first-color) 25%, transparent);
  margin-top: 10px;
  padding-top: 14px;
}

.cart_amount_section > .btn {
  padding: 12px;
  width: 100%;
}

.cart_product_variation {
  opacity: 0.75;
}

.cart_product_image {
  aspect-ratio: 1;
  width: 100%;
  object-fit: cover;
  border-radius: 4px;
}

@media (min-width: 576px) {
  .pay_submit_btn {
    width: auto !important;
  }
}

@media (max-width: 767.98px) {
  .cart_stepper_wrapper :deep(.v-stepper-window) {
    margin: 12px;
  }

  .cart_stepper_wrapper :deep(.v-stepper-item) {
    padding: 12px 10px;
  }

  .cart_product {
    grid-template-columns: 76px 1fr auto;
    grid-template-areas:
      'img meta remove'
      'img price price'
      'qty qty total';
    align-items: center;
    gap: 8px 12px;
  }

  .cart_product_img_link {
    grid-area: img;
    align-self: start;
  }

  .cart_product_meta {
    grid-area: meta;
    min-width: 0;
  }

  .cart_product_title {
    font-size: 1rem;
  }

  .cart_product_remove {
    grid-area: remove;
    align-self: start;
  }

  .cart_product_price {
    grid-area: price;
    font-size: 0.9rem;
  }

  .cart_product_qty {
    grid-area: qty;
    padding-top: 6px;
    border-top: 1px solid #f0f0f0;
  }

  .cart_product_total {
    grid-area: total;
    text-align: right;
    padding-top: 6px;
    border-top: 1px solid #f0f0f0;
    white-space: nowrap;
  }

  .cart_product_image {
    width: 76px;
    height: 76px;
  }
}
</style>
