<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { dateToDateTimeString } from '@/helpers/'
import { useCitiesAndDistrictsStore } from '@/stores/CitiesAndDistrictsStore'
import { OrderValue, OrderStatusDescriber, OrderStatus } from '.'
import { OrderItemComponent } from '@/components/orderItemComponent'

const props = defineProps<{
  modelValue: OrderValue
}>()

const emit = defineEmits<{
  'update:modelValue': [value: OrderValue]
}>()

const show = ref(false)
const citiesAndDistricts = useCitiesAndDistrictsStore()

const value = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const statusVisual = computed(() => {
  switch (value.value.orderStatus) {
    case OrderStatus.PaymentFail:
    case OrderStatus.Cancelled:
    case OrderStatus.Ignored:
      return { icon: 'circle-exclamation', colorClass: 'text-danger' }
    case OrderStatus.WaitingApprove:
      return { icon: 'clock', colorClass: 'text-warning' }
    case OrderStatus.OnCargo:
      return { icon: 'truck', colorClass: 'text_theme' }
    default:
      return { icon: 'check-circle', colorClass: 'text_theme' }
  }
})

const toggleOrder = () => {
  show.value = !show.value
}

onMounted(() => {
  citiesAndDistricts.ensureLoaded()
})
</script>

<template>
  <div :class="{ order_outer: true, active: show, order_failed_border: value.orderStatus === OrderStatus.PaymentFail }">
    <div class="order_mini" @click="toggleOrder">
      <div class="order_mini_images">
        <img
          v-for="(item, idx) in value.orderItems"
          :key="item.id ?? idx"
          :src="item.productImage"
          :alt="item.productName"
        />
      </div>
      <div class="order_mini_meta">
        <span>Order number: <strong class="text_theme">#{{ value.id }}</strong></span>
        <span>{{ dateToDateTimeString(value.createDate) }}</span>
      </div>
      <div class="order_mini_status">
        <FontAwesomeIcon :icon="statusVisual.icon" :class="statusVisual.colorClass" />
        <span :class="value.orderStatus === OrderStatus.PaymentFail ? 'text-danger fw-medium' : ''">
          {{ OrderStatusDescriber(value.orderStatus) }}
        </span>
      </div>
      <div class="order_mini_amount text_theme">${{ Number(value.paidPrice).toFixed(2) }}</div>
      <div class="order_mini_toggle_icon">
        <FontAwesomeIcon :icon="show ? 'chevron-up' : 'chevron-down'" />
      </div>
    </div>

    <Transition name="nested">
      <div v-if="show" class="order_detail_outer">
        <div class="order_detail_inner">
          <slot name="diagnosticBanner"></slot>
          <OrderItemComponent v-model="value.orderItems" />
          <div class="order_action_buttons">
            <slot name="actionButtons"></slot>
          </div>
          <div class="row">
            <div class="col-md-6">
              <div class="order_delivery_status_box">
                <FontAwesomeIcon :icon="statusVisual.icon" :class="statusVisual.colorClass" />
                <div class="order_delivery_meta">
                  <h6 class="mb-0">{{ OrderStatusDescriber(value.orderStatus) }}</h6>
                  <span v-if="value.orderStatus == OrderStatus.Delivered && value.deliveredDate" class="text-success">
                    Delivered on: <strong>{{ dateToDateTimeString(value.deliveredDate) }}</strong>
                  </span>
                </div>
              </div>
              <div v-if="value.address" class="order_delivery_detail_box mt-3">
                <h5 class="text_theme">Delivery Details</h5>
                <strong>{{ value.address.name }}</strong>
                <span>
                  {{ citiesAndDistricts.getCity(value.address.cityId!)?.name }},
                  {{ citiesAndDistricts.getDistrict(value.address.cityId!, value.address.districtId!)?.name }},
                  {{ value.address.zip }}
                </span>
                <span>{{ value.address.detail }}</span>
                <span v-if="value.cargoCode" class="fw-medium text_theme">Cargo code: {{ value.cargoCode }}</span>
                <strong>{{ value.targetName }} - {{ value.targetPhone }}</strong>
              </div>
            </div>
            <div class="col-md-6 mt-4 mt-md-0">
              <h5 class="text_theme">Payment Information</h5>
              <ul class="order_payment_detail_list">
                <li>
                  <span>Items Subtotal:</span>
                  <span>$ {{ Number(value.totalPrice).toFixed(2) }}</span>
                </li>
                <li>
                  <span>Shipping:</span>
                  <span>{{ value.cargoAmount }}</span>
                </li>
                <li v-if="value.discount > 0 || value.couponCode">
                  <span>
                    Discount
                    <span v-if="value.couponCode" class="theme_badge ms-1">{{ value.couponCode }}</span>:
                  </span>
                  <span class="text_theme">- $ {{ Number(value.discount).toFixed(2) }}</span>
                </li>
                <li class="fw-semibold">
                  <span>Total Paid:</span>
                  <span>$ {{ Number(value.paidPrice).toFixed(2) }}</span>
                </li>
              </ul>
            </div>
          </div>
        </div>
      </div>
    </Transition>
  </div>
</template>

<style scoped>
.order_outer {
  border: 1px solid color-mix(in srgb, var(--first-color) 25%, transparent);
  width: 99%;
  margin: 0 auto 20px;
  transition: 0.3s;
  background-color: var(--white-color);
  border-radius: var(--bs-border-radius);
}

.order_failed_border {
  border-color: color-mix(in srgb, var(--danger-color) 40%, transparent);
}

.order_mini {
  display: flex;
  justify-content: space-between;
  padding: 14px 15px;
  align-items: center;
  border-radius: 10px;
  font-size: 15px;
  flex-wrap: wrap;
  gap: 10px 14px;
  cursor: pointer;
}

.order_mini_images {
  display: flex;
}

.order_mini_images > img {
  aspect-ratio: 1;
  width: 50px;
  object-fit: cover;
  border: 3px solid #f5f5f5;
  border-radius: 50%;
}

.order_mini_images > img:not(:first-child) {
  margin-left: -20px;
}

.order_mini_meta {
  display: flex;
  flex-direction: column;
}

.order_mini_meta > span {
  color: black;
}

.order_mini_status > svg {
  margin-right: 10px;
}

.order_mini_toggle_icon > svg {
  background-color: #f5f5f5;
  padding: 10px;
  border-radius: 50%;
}

.order_detail_inner {
  padding-bottom: 20px;
}

.order_detail_inner > * {
  margin: 20px;
}

.order_outer.active {
  box-shadow: 0 8px 32px rgba(72, 72, 72, 0.16);
}

.order_action_buttons {
  display: flex;
  flex-wrap: wrap;
  gap: 15px;
  align-items: center;
}

.order_delivery_status_box {
  display: flex;
  align-items: center;
  padding: 10px 12px;
  background-color: color-mix(in srgb, var(--fifth-color) 45%, transparent);
  font-size: 14px;
  border-radius: var(--bs-border-radius);
}

.order_delivery_status_box > svg {
  font-size: 26px;
  margin-right: 10px;
}

.order_delivery_detail_box {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.order_payment_detail_list {
  list-style: none;
  padding-left: 5px;
}

.order_payment_detail_list > li {
  display: flex;
  justify-content: space-between;
  padding: 8px;
}

.order_payment_detail_list > li > span:first-child {
  opacity: 80%;
}

.order_payment_detail_list > li:last-child {
  border-top: 1px solid color-mix(in srgb, var(--first-color) 50%, transparent);
}

@media (max-width: 992px) {
  .order_mini_status {
    width: 100%;
    order: 99;
    margin-top: 4px;
    padding-top: 8px;
    border-top: 1px solid #f0f0f0;
    font-size: 14px;
  }

  .order_action_buttons > * {
    width: 100%;
  }
}

@media (max-width: 576px) {
  .order_outer {
    width: 100%;
  }

  .order_mini {
    padding: 12px;
    gap: 8px 10px;
  }

  .order_mini_images > img {
    width: 40px;
  }

  .order_mini_meta {
    flex: 1 1 120px;
    font-size: 13px;
  }

  .order_mini_amount {
    font-weight: 600;
    font-size: 15px;
  }

  .order_detail_inner > * {
    margin: 12px;
  }
}
</style>
