<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { ProductComponent, ProductComponentValue } from '@/components/productComponent'
import { productService } from '@/services'
import { router_names } from '@/router'

const bestSellingProducts = ref<ProductComponentValue[]>([])
const showcaseProducts = ref<ProductComponentValue[]>([])
const activeSortTab = ref<number>(0)

const showcaseTabs = [
  { label: 'New Arrivals', sort: 0 },
  { label: 'Lowest Price', sort: 2 },
  { label: 'Highest Price', sort: 1 },
  { label: 'Popular', sort: 3 }
]

const loadBestSelling = async () => {
  const res = await productService.getCatalogList({ page: 1, sort: 0 })
  if (res.isSuccess && Array.isArray(res.data?.values)) {
    bestSellingProducts.value = res.data.values
      .slice(0, 3)
      .map((x) => new ProductComponentValue(x as any))
    showcaseProducts.value = res.data.values
      .slice(0, 8)
      .map((x) => new ProductComponentValue(x as any))
  }
}

const selectShowcaseTab = async (sortValue: number) => {
  activeSortTab.value = sortValue
  const res = await productService.getCatalogList({ page: 1, sort: sortValue })
  if (res.isSuccess && Array.isArray(res.data?.values)) {
    showcaseProducts.value = res.data.values
      .slice(0, 8)
      .map((x) => new ProductComponentValue(x as any))
  }
}

onMounted(loadBestSelling)
</script>

<template>
  <div class="theme_bg">
    <div class="container pt-5 pb-5">
      <div class="row align-items-center">
        <div class="col-lg-7 introduce_letters">
          <h1 class="introduce_title">Discover and Find Your Own Fashion!</h1>
          <span class="introduce_desc">
            Explore our curated collection of stylish clothing and accessories tailored to your unique taste.
          </span>
          <RouterLink :to="{ name: router_names.shop }" class="btn btn-primary shadow mt-3">
            Explore Now
          </RouterLink>
        </div>
        <div class="col-lg-5">
          <img class="introduce_img" src="@/assets/img/greenwoman.png" alt="Featured collection" />
        </div>
      </div>
    </div>
  </div>

  <section class="container mt-5">
    <div class="row pt-5">
      <h2 class="col-12 section_title">Best Selling</h2>
      <span class="col-12 section_desc text_theme">
        Get in on the trend with our curated selection of best-selling styles.
      </span>
    </div>
    <div class="row pt-3 justify-content-center">
      <ProductComponent
        v-for="pr in bestSellingProducts"
        :key="pr.id"
        :value="pr"
        class="col-sm-6 col-md-4 mt-3"
      />
    </div>
    <div class="row pt-5 justify-content-center">
      <div class="col-auto">
        <RouterLink :to="{ name: router_names.shop }" class="btn btn-outline-primary px-5">
          See All
        </RouterLink>
      </div>
    </div>
  </section>

  <section class="container mt-5 theme_bg">
    <div class="row">
      <div class="col-lg-5 position-relative offer_img_outer">
        <div class="ellipse_group">
          <div v-for="n in 16" :key="n"></div>
        </div>
        <img src="@/assets/img/offerwoman.png" alt="Exclusive offer" />
      </div>
      <div class="col-lg-6 d-flex flex-column justify-content-evenly offer_details">
        <h3 class="offer_title">Exclusive offer</h3>
        <span class="offer_desc">
          Unlock the ultimate style upgrade with our exclusive offer. Enjoy savings of up to 40% off on our latest New Arrivals.
        </span>
        <div class="offer_timer">
          <div class="offer_day">
            <h5>06</h5>
            <span>Days</span>
          </div>
          <div class="offer_hour">
            <h5>18</h5>
            <span>Hours</span>
          </div>
          <div class="offer_minute">
            <h5>48</h5>
            <span>Minute</span>
          </div>
        </div>
        <RouterLink
          :to="{ name: router_names.shop, query: { sort: 0 } }"
          class="btn btn-primary shadow"
        >
          Shop Now
        </RouterLink>
      </div>
    </div>
  </section>

  <section class="container mt-4 mb-5">
    <div class="row">
      <h2 class="section_title">Our Products</h2>
      <div class="link_list mt-3 mb-3">
        <a
          v-for="tab in showcaseTabs"
          :key="tab.sort"
          href="#"
          class="font-xl"
          :class="{ active: activeSortTab === tab.sort }"
          @click.prevent="selectShowcaseTab(tab.sort)"
        >
          {{ tab.label }}
        </a>
      </div>
      <ProductComponent
        v-for="pr in showcaseProducts"
        :key="pr.id"
        :value="pr"
        class="col-sm-6 col-lg-3 mt-3"
      />
    </div>
  </section>
</template>

<style scoped>
.introduce_title {
  font-family: var(--second-title-font);
  color: var(--first-color);
  font-size: 86px;
  font-weight: 700;
}

.introduce_desc {
  color: var(--second-color);
  font-size: 24px;
  font-style: normal;
  font-weight: 500;
  line-height: 200%;
}

.introduce_letters {
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.btn-primary {
  width: fit-content;
  padding: 15px 35px;
}

.section_desc {
  font-size: 22px;
  font-style: normal;
  font-weight: 500;
  line-height: normal;
  text-align: center;
}

.ellipse_group {
  display: grid;
  grid-template: 's s s s';
  row-gap: 28px;
  width: calc(35px * 4);
  height: fit-content;
  bottom: 35px;
  left: 35px;
  position: absolute;
  z-index: 2;
}

.ellipse_group::before {
  background-color: var(--fifth-color);
  content: '';
  position: absolute;
  height: 100%;
  aspect-ratio: 1;
  transform: translateX(50px) translateY(-30px);
  z-index: -1;
}

.ellipse_group > div {
  padding: 3px;
  width: fit-content;
  clip-path: ellipse();
  background-color: var(--fourth-color);
}

.ellipse_group + img {
  z-index: 2;
  margin-left: 60px;
}

.offer_title {
  color: var(--first-color);
  font-family: var(--first-title-font);
  font-size: 46px;
  font-style: normal;
  font-weight: 700;
  line-height: normal;
}

.offer_desc {
  color: var(--first-color);
  font-family: var(--first-font);
  font-size: 22px;
  font-style: normal;
  font-weight: 500;
  line-height: 167%;
}

.offer_timer {
  display: flex;
  gap: 35px;
  flex-wrap: wrap;
}

.offer_timer > div {
  padding: 16px 29px;
  background-color: var(--white-color);
  border-radius: 3px;
  box-shadow: 0px 7px 30px 0px rgba(0, 0, 0, 0.05);
}

.offer_timer > div > h5 {
  font-size: 32px;
  font-weight: 600;
}

.offer_timer > div > span {
  font-size: 16px;
  font-weight: 500;
}

.offer_img_outer {
  display: flex;
}

.offer_details {
  row-gap: 15px;
  padding: 25px 35px;
}

@media (max-width: 992px) {
  .offer_img_outer,
  .introduce_img {
    display: none;
  }
}

@media (max-width: 768px) {
  .introduce_title {
    font-size: 52px;
  }

  .introduce_desc {
    font-size: 19px;
  }
}
</style>
