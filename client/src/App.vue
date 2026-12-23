<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink, RouterView } from 'vue-router'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { useToast } from 'vue-toastification'
import Navbar from './components/layout/Navbar.vue'
import { router_names } from '@/router'

const toast = useToast()
const newsletterEmail = ref('')

const subscribeNewsletter = () => {
  if (!newsletterEmail.value.trim() || !newsletterEmail.value.includes('@')) {
    toast.warning('Please enter a valid email address.')
    return
  }
  toast.success('Thank you for subscribing to our newsletter!')
  newsletterEmail.value = ''
}
</script>

<template>
  <Navbar />
  <RouterView class="main" />
  <footer class="theme_bg_2">
    <div class="container">
      <div class="row footer_menu_row justify-content-between pt-5">
        <div class="col-md-6 col-lg-3">
          <RouterLink :to="{ name: router_names.home }" class="logo_white d-inline-block">
            Salsha
          </RouterLink>
          <div class="footer_title mt-2">Social Media</div>
          <div class="social_list mt-3">
            <a href="https://instagram.com" target="_blank" rel="noopener noreferrer" aria-label="Instagram">
              <FontAwesomeIcon icon="fa-brands fa-instagram" />
            </a>
            <a href="https://twitter.com" target="_blank" rel="noopener noreferrer" aria-label="Twitter">
              <FontAwesomeIcon icon="fa-brands fa-square-twitter" />
            </a>
            <a href="https://facebook.com" target="_blank" rel="noopener noreferrer" aria-label="Facebook">
              <FontAwesomeIcon icon="fa-brands fa-square-facebook" />
            </a>
          </div>
        </div>
        <div class="col-md-6 col-lg-2">
          <div class="footer_border"></div>
          <div class="footer_title">Shop</div>
          <div class="footer_link_list">
            <RouterLink :to="{ name: router_names.shop }">All Products</RouterLink>
            <RouterLink :to="{ name: router_names.shop, query: { sort: 0 } }">New Arrivals</RouterLink>
            <RouterLink :to="{ name: router_names.shop, query: { sort: 2 } }">Best Prices</RouterLink>
            <RouterLink :to="{ name: router_names.user_cart }">Shopping Cart</RouterLink>
          </div>
        </div>
        <div class="col-md-6 col-lg-2">
          <div class="footer_border"></div>
          <div class="footer_title">Company</div>
          <div class="footer_link_list">
            <RouterLink :to="{ name: router_names.about }">About Us</RouterLink>
            <RouterLink :to="{ name: router_names.contact }">Contact</RouterLink>
            <RouterLink :to="{ name: router_names.user_orders }">Track Orders</RouterLink>
            <RouterLink :to="{ name: router_names.user_savelist }">Saved Lists</RouterLink>
          </div>
        </div>
        <div class="col-md-6 col-lg-4">
          <div class="footer_border"></div>
          <div class="footer_title">Stay up to date</div>
          <form class="mail_subscription pt-3" @submit.prevent="subscribeNewsletter">
            <input v-model="newsletterEmail" type="email" placeholder="Enter your email" />
            <button type="submit">Submit</button>
          </form>
        </div>
      </div>
      <div class="row align-items-center pb-4 pb-md-5 pt-4 pt-md-5 footer_bottom">
        <div class="col-12 col-sm-6 col-md-7 col-lg-8 footer_bottom_border mb-3 mb-sm-0"></div>
        <div class="col-12 col-sm-6 col-md-5 col-lg-4 footer_bottom_links">
          <RouterLink :to="{ name: router_names.terms }">Terms</RouterLink>
          <RouterLink :to="{ name: router_names.privacy }">Privacy</RouterLink>
          <RouterLink :to="{ name: router_names.cookies }">Cookies</RouterLink>
        </div>
      </div>
    </div>
  </footer>
</template>

<style scoped>
.main {
  min-height: 55vh;
}

.footer_bottom_links {
  display: flex;
  justify-content: flex-end;
  flex-wrap: wrap;
  gap: 8px 18px;
}

.footer_bottom_links > a {
  color: var(--white-color);
  font-family: var(--first-font);
  font-size: 15px;
  font-style: normal;
  font-weight: 500;
  line-height: normal;
  text-transform: capitalize;
}

.footer_bottom_border {
  border: 1px solid var(--seventh-color);
  height: 0;
}

.mail_subscription {
  display: flex;
  width: 100%;
}

.mail_subscription > input {
  flex: 1 1 auto;
  min-width: 0;
  background-color: transparent;
  color: var(--white-color);
  padding: 10px 14px;
  font-size: 15px;
  border-radius: 3px 0px 0px 3px;
  border: 2px solid var(--seventh-color);
  outline: none;
}

.mail_subscription > input::placeholder {
  color: rgba(255, 255, 255, 0.75);
  opacity: 1;
}

.mail_subscription > button {
  flex-shrink: 0;
  padding: 10px 18px;
  font-size: 15px;
  font-weight: 600;
  background: var(--seventh-color);
  border: 2px solid var(--seventh-color);
  border-radius: 0 var(--bs-border-radius) var(--bs-border-radius) 0;
  color: var(--first-color);
  cursor: pointer;
}

.footer_link_list {
  display: flex;
  flex-direction: column;
}

.footer_link_list > a:first-child {
  padding-top: 12px;
}

.footer_link_list > a {
  color: var(--sixth-color);
  font-family: var(--first-font);
  font-size: 17px;
  font-style: normal;
  font-weight: 500;
  line-height: normal;
  padding-bottom: 10px;
}

.footer_link_list > a:hover {
  color: var(--white-color);
}

.social_list {
  display: flex;
  gap: 14px;
}

.social_list > a {
  color: var(--sixth-color);
  font-size: 22px;
}

.social_list > a:hover {
  color: var(--white-color);
}

.footer_title {
  color: var(--white-color);
  font-family: var(--first-title-font);
  font-size: 22px;
  font-style: normal;
  font-weight: 500;
  line-height: normal;
}

@media (min-width: 768px) and (max-width: 992px) {
  .footer_menu_row > div:where(:last-child, :nth-last-child(2)) > .footer_border {
    border-bottom: 1px solid var(--seventh-color);
    margin: 25px 0;
  }
}

@media (max-width: 768px) {
  .footer_border {
    border-bottom: 1px solid var(--seventh-color);
    margin: 20px 0;
  }
}

@media (max-width: 575.98px) {
  .footer_bottom_links {
    justify-content: center;
  }
}
</style>
