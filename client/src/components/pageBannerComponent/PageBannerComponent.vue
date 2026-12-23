<script setup lang="ts">
import type { BreadcrumbValue } from './BreadcrumbValue'

withDefaults(
  defineProps<{
    img?: string
    title?: string
    breadcrumbList?: BreadcrumbValue[]
  }>(),
  {
    img: '/123.svg',
    title: '',
    breadcrumbList: () => []
  }
)
</script>
<template>
    <section class="text-center position-relative overflow-hidden">
      <img class="background_image" :src="img" alt="">
      <div class="banner_text_container container-fluid">
        <div class="row py-4 py-md-5">
          <div class="col-12 px-3">
            <span class="pagetitle__subheading"></span>
            <h1 class="banner_title text_theme mb-2">{{ title }}</h1>
            <nav aria-label="breadcrumb" v-if="breadcrumbList && breadcrumbList.length>0">
              <ol class="breadcrumb justify-content-center flex-wrap mb-0 small">
                <li v-for="(item,index) in breadcrumbList" :key="index" class="breadcrumb-item" :class="{'active':breadcrumbList.length-1==index}">
                  <RouterLink v-if="breadcrumbList.length-1!=index" :to="item.link">{{ item.text }}</RouterLink>
                  <template v-else>{{ item.text }}</template>
                </li>
                
              </ol>
            </nav>
          </div>
        </div>
      </div>
    </section>
</template>
<style scoped>
.background_image{
  position: absolute;
  width: 100%;
  height: 100%;
  left: 0;
  top: 0;
  z-index: -1;
  object-fit: cover;
}
.banner_text_container{
    background-color: color-mix(in srgb, var(--fifth-color) 55%, transparent);
}
.banner_title {
  font-size: clamp(1.5rem, 5vw, 2.5rem);
  font-weight: 600;
  line-height: 1.25;
  word-break: break-word;
}
</style>