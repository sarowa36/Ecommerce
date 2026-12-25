<script setup lang="ts">
import { ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { useLoginStore } from '@/stores/LoginStore'
import { useCartStore } from '@/stores/CartStore'
import { useUiStore } from '@/stores/uiStore'
import { router_names } from '@/router'

const route = useRoute()
const loginStore = useLoginStore()
const cartStore = useCartStore()
const uiStore = useUiStore()

const isMobileMenuOpen = ref(false)
const isAccountMenuOpen = ref(false)

watch(
  () => route.fullPath,
  () => {
    isMobileMenuOpen.value = false
    isAccountMenuOpen.value = false
  }
)
</script>

<template>
  <div class="theme_bg navigation_outer">
    <div
      v-if="isMobileMenuOpen"
      class="mobile_nav_backdrop d-lg-none"
      @click="isMobileMenuOpen = false"
    ></div>
    <div class="container position-relative">
      <div class="row navbar py-2 py-lg-4 align-items-center">
        <RouterLink :to="{ name: router_names.home }" class="col-6 col-lg-4 logo">
          Salsha
        </RouterLink>
        <div class="col-6 d-flex d-lg-none justify-content-end align-items-center gap-3">
          <RouterLink class="nav_link mobile_cart_btn position-relative" :to="{ name: router_names.user_cart }" aria-label="Cart">
            <FontAwesomeIcon icon="bag-shopping" />
            <span v-if="cartStore.totalItemCount > 0" class="cart_badge">{{ cartStore.totalItemCount }}</span>
          </RouterLink>
          <button
            class="btn btn-outline-primary mobile_menu_btn"
            type="button"
            aria-label="Toggle navigation"
            :aria-expanded="isMobileMenuOpen"
            @click="isMobileMenuOpen = !isMobileMenuOpen"
          >
            <FontAwesomeIcon :icon="isMobileMenuOpen ? 'xmark' : 'bars'" />
          </button>
        </div>

        <div class="col-lg-8" :class="{ 'd-none d-lg-block': !isMobileMenuOpen }" id="navigation">
          <div class="navigation">
            <RouterLink class="nav_link" :to="{ name: router_names.home }" @click="isMobileMenuOpen = false">Home</RouterLink>
            <RouterLink class="nav_link" :to="{ name: router_names.shop }" @click="isMobileMenuOpen = false">Shop</RouterLink>
            <RouterLink class="nav_link" :to="{ name: router_names.about }" @click="isMobileMenuOpen = false">About</RouterLink>
            <RouterLink class="nav_link" :to="{ name: router_names.contact }" @click="isMobileMenuOpen = false">Contact</RouterLink>

            <div class="nav_link_with_dropdown nav_cart d-none d-lg-block">
              <RouterLink class="nav_link position-relative" :to="{ name: router_names.user_cart }">
                <FontAwesomeIcon icon="bag-shopping" />
                <span v-if="cartStore.totalItemCount > 0" class="cart_badge">{{ cartStore.totalItemCount }}</span>
              </RouterLink>
              <div class="nav_submenu_outer nav_cart_dropdown">
                <div class="nav_submenu_inner">
                  <h6 class="nav_submenu_title">Cart ({{ cartStore.items.length }})</h6>
                  <div v-if="cartStore.items.length === 0" class="text-muted small py-2">
                    Your cart is empty.
                  </div>
                  <div v-else class="nav_cart_products">
                    <RouterLink
                      v-for="(item, key) in cartStore.items"
                      :key="key"
                      :to="{ name: router_names.product, params: { id: item.productId } }"
                      class="nav_cart_product"
                    >
                      <img :src="item.productImage" :alt="item.productName" />
                      <div class="nav_cart_product_info">
                        <span class="nav_cart_product_title">{{ item.productName }}</span>
                        <span
                          v-for="variation in item.variation"
                          :key="variation.id"
                          class="nav_cart_product_detail"
                        >
                          {{ variation.name }}: {{ variation.value }}
                        </span>
                        <span class="nav_cart_product_price">
                          {{ item.productPrice }} $ x {{ item.quantity }}
                        </span>
                      </div>
                    </RouterLink>
                  </div>
                  <div class="nav_submenu_buttons">
                    <RouterLink :to="{ name: router_names.user_cart }" class="btn btn-outline-primary btn-sm">
                      View Cart
                    </RouterLink>
                    <RouterLink
                      v-if="cartStore.items.length > 0"
                      :to="{ name: router_names.user_cart, query: { step: 'checkout' } }"
                      class="btn btn-primary btn-sm"
                    >
                      Checkout
                    </RouterLink>
                  </div>
                </div>
              </div>
            </div>

            <RouterLink
              v-if="!loginStore.isLogged"
              :to="{ name: router_names.login }"
              class="btn btn-outline-primary btn_login nav_link"
            >
              Login
            </RouterLink>

            <div
              v-else
              class="nav_link_with_dropdown nav_links"
              :class="{ active: isAccountMenuOpen }"
            >
              <RouterLink class="nav_link" :to="{ name: router_names.user_profile }">
                {{ loginStore.user.name || 'Profile' }}
              </RouterLink>
              <button
                type="button"
                class="btn"
                aria-label="Toggle account menu"
                @click="isAccountMenuOpen = !isAccountMenuOpen"
              >
                <FontAwesomeIcon icon="chevron-down" />
              </button>
              <div class="nav_submenu_outer">
                <div class="nav_submenu_inner">
                  <div class="nav_submenu_links" @click="isMobileMenuOpen = false; isAccountMenuOpen = false">
                    <RouterLink class="nav_link" :to="{ name: router_names.user_profile }">Profile</RouterLink>
                    <RouterLink class="nav_link" :to="{ name: router_names.user_orders }">Orders</RouterLink>
                    <RouterLink class="nav_link" :to="{ name: router_names.user_savelist }">My Lists</RouterLink>
                    <RouterLink class="nav_link" :to="{ name: router_names.user_address }">Addresses</RouterLink>
                    <RouterLink class="nav_link" :to="{ name: router_names.admin_dashboard }">Admin Panel</RouterLink>
                    <RouterLink class="nav_link text-danger" :to="{ name: router_names.logout }">Logout</RouterLink>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
    <div v-if="uiStore.isLoading" class="loading_bar"></div>
  </div>
</template>

<style scoped>
.navigation_outer {
  position: sticky;
  top: 0;
  z-index: 999;
}

.navigation {
  display: flex;
  justify-content: space-evenly;
  align-items: center;
  gap: 20px;
  z-index: 9999;
}

.navigation a:not(.btn) {
  transition: 0.3s;
  color: var(--first-color);
}

.navigation a:not(.btn):hover {
  color: var(--second-color);
}

a.nav_link {
  font-family: var(--first-font);
  font-size: 18px;
  font-style: normal;
  font-weight: 500;
  line-height: normal;
  text-transform: uppercase;
}

.cart_badge {
  position: absolute;
  top: -8px;
  right: -12px;
  min-width: 20px;
  height: 20px;
  padding: 0 5px;
  border-radius: 999px;
  background-color: var(--first-color);
  color: var(--white-color);
  font-size: 11px;
  font-weight: 600;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.loading_bar {
  width: 100%;
  height: 3px;
  position: relative;
  overflow: hidden;
}

.loading_bar::before {
  content: '';
  display: block;
  position: absolute;
  width: 100%;
  height: 100%;
  background-color: var(--first-color);
  animation: loading 2s ease-in-out infinite;
}

@keyframes loading {
  0% {
    left: -100%;
  }
  100% {
    left: 100%;
  }
}

.nav_link_with_dropdown {
  position: relative;
}

.nav_submenu_inner {
  padding: 15px;
  background-color: white;
  width: 100%;
  border: 1px solid #e6e6e6;
  box-shadow: 0 3px 10px 0 rgba(0, 0, 0, 0.07);
}

@media (min-width: 992px) {
  .nav_submenu_outer {
    position: absolute;
    width: 280px;
    right: -20px;
    z-index: 999;
    opacity: 0;
    visibility: hidden;
    padding-top: 15px;
  }

  .nav_submenu_inner,
  .nav_submenu_outer {
    transition: 0.2s linear 0.2s;
  }

  .nav_link_with_dropdown:hover > .nav_submenu_outer {
    opacity: 1;
    visibility: visible;
  }

  .nav_link_with_dropdown:hover :where(.nav_submenu_outer, .nav_submenu_inner) {
    transition: 0.2s linear 0s;
  }
}

.nav_submenu_title {
  padding: 4px 0 8px;
}

.nav_submenu_buttons {
  margin-top: 10px;
  border-top: 1px solid #e6e6e6;
  padding-top: 10px;
  display: flex;
  justify-content: space-between;
  column-gap: 10px;
}

.nav_cart_dropdown {
  right: -40px;
  width: 310px;
}

.nav_cart_products {
  max-height: 260px;
  overflow-y: auto;
}

.nav_cart_product {
  display: flex;
  align-items: center;
}

.nav_cart_product:not(:first-child) {
  margin-top: 10px;
}

.nav_cart_product > img {
  width: 55px;
  margin-right: 12px;
  border-radius: 3px;
  object-fit: cover;
  aspect-ratio: 1;
}

.nav_cart_product_info {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
}

.nav_cart_product_detail {
  opacity: 0.65;
  font-size: 13px;
}

.nav_cart_product_price {
  color: var(--second-color);
  font-weight: 600;
  font-size: 14px;
}

.nav_cart .nav_submenu_buttons > * {
  width: 50%;
}

.nav_submenu_links > a {
  display: block;
  padding: 8px 0;
  font-size: 15px;
}

.nav_submenu_links > a:not(:first-child) {
  border-top: 1px solid #e6e6e6;
}

.nav_links > .btn {
  display: none;
}

.btn_login {
  padding-left: 25px;
  padding-right: 25px;
}

.mobile_nav_backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.35);
  z-index: 998;
}

.mobile_menu_btn {
  width: 40px;
  height: 40px;
  padding: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 18px;
}

.mobile_cart_btn {
  padding: 6px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

@media (max-width: 991.98px) {
  .navigation_outer .container {
    z-index: 1000;
  }

  .nav_links {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
  }

  .nav_links > a:first-child {
    width: 82%;
  }

  .nav_links > .btn {
    display: inline-flex;
    justify-content: center;
    align-items: center;
    width: 18%;
    min-height: 38px;
    border: 1px solid #e6e6e6;
    padding: 6px;
    font-size: 15px;
  }

  .nav_links > .nav_submenu_outer {
    width: 100%;
    display: none;
    margin-top: 8px;
  }

  .nav_links.active > .nav_submenu_outer {
    display: block;
  }

  .navigation {
    position: absolute;
    left: 0;
    right: 0;
    flex-direction: column;
    gap: 4px;
    margin-top: 10px;
    width: 100%;
    max-height: calc(100vh - 76px);
    overflow-y: auto;
    background-color: white;
    padding: 14px 16px;
    border-radius: var(--bs-border-radius);
    border: 1px solid color-mix(in srgb, var(--first-color) 25%, transparent);
    box-shadow: 0px 12px 40px rgba(0, 0, 0, 0.16);
  }

  .navigation > * {
    width: 100%;
    text-align: left;
  }

  .navigation > a.nav_link:not(.btn) {
    padding: 10px 4px;
    font-size: 16px;
    border-bottom: 1px solid #f0f0f0;
  }

  .navigation > .btn_login {
    margin-top: 8px;
    text-align: center;
  }

  .nav_links {
    padding-top: 6px;
  }

  .nav_submenu_links > a {
    padding: 10px 4px;
  }

  #navigation {
    position: relative;
  }
}
</style>
