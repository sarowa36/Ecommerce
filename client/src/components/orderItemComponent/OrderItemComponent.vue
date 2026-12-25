<script setup>
import { OrderItemStatus, OrderItemStatusDescriber,OrderItemArray } from '.';
import { router_names } from '@/router';
const modelValue = defineModel({ type: Array, default: () => [] });
</script>
<template>
    <div class="order_products">
         <div v-for="order_product in modelValue" v-bind:key="order_product.id" class="order_product">
            <div class="order_product_card_image">
                <RouterLink class="order_product_image_outer" :to="{ name: router_names.product, params: { id: order_product.productId } }">
                    <img :src="order_product.productImage" alt="">
                </RouterLink>
            </div>
            <div class="order_product_card_content">
                <RouterLink class="order_product_image_outer"
                    :to="{ name: router_names.product, params: { id: order_product.productId } }">
                    <h6>{{ order_product.productName }}</h6>
                </RouterLink>
                <div class="text-success">{{ order_product.price }}$ x {{ order_product.quantity }} piece </div>
                <div class="order_variation" v-for="varia in order_product.variation" :key="varia.id">{{ varia.name }}: {{ varia.value }}</div>
                <div class="text-danger" v-if="order_product.orderItemStatus != null && order_product.orderItemStatus !== OrderItemStatus.NotOnRefundProccess">{{
                    OrderItemStatusDescriber(order_product.orderItemStatus) }}</div>
            </div>
        </div>  
    </div>
</template>
<style>
.order_variation{
    font-size: 14px;
}
.order_product_card_content {
    display: flex;
    flex-direction: column;
    justify-content: center;
    min-width: 0;
    word-break: break-word;
}

.order_product {
    display: flex;
    width: 100%;
    align-items: center;
    padding: 15px 24px;
    gap: 15px;
}

.order_product:not(:last-child) {
    border-bottom: 1px solid #f0f0f0;
}

.order_product_card_image {
    width: 80px;
    flex-shrink: 0;
}

.order_products {
    border: 1px solid color-mix(in srgb, var(--first-color) 25%, transparent);
}

@media (max-width: 576px) {
    .order_product {
        padding: 12px;
        gap: 12px;
    }

    .order_product_card_image {
        width: 64px;
    }
}
</style>