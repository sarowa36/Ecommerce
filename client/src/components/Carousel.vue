<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'

interface ResponsiveConfig {
  items?: number
  nav?: boolean
}

const props = withDefaults(
  defineProps<{
    items?: number
    nav?: boolean
    dots?: boolean
    loop?: boolean
    responsive?: Record<number, ResponsiveConfig>
  }>(),
  {
    items: 3,
    nav: true,
    dots: true,
    loop: false,
    responsive: undefined
  }
)

const trackRef = ref<HTMLElement | null>(null)
const windowWidth = ref(typeof window !== 'undefined' ? window.innerWidth : 1200)
const currentPage = ref(0)
const totalSlides = ref(0)

const handleResize = () => {
  windowWidth.value = window.innerWidth
  updateSlideCount()
}

const activeConfig = computed<ResponsiveConfig>(() => {
  if (!props.responsive) {
    return { items: props.items, nav: props.nav }
  }
  const breakpoints = Object.keys(props.responsive)
    .map(Number)
    .sort((a, b) => a - b)

  let matched: ResponsiveConfig = { items: props.items, nav: props.nav }
  for (const bp of breakpoints) {
    if (windowWidth.value >= bp) {
      matched = { ...matched, ...props.responsive[bp] }
    }
  }
  return matched
})

const visibleItems = computed(() => Math.max(1, activeConfig.value.items ?? props.items))
const showNav = computed(() => (activeConfig.value.nav ?? props.nav) && totalPages.value > 1)
const totalPages = computed(() => Math.max(1, Math.ceil(totalSlides.value / visibleItems.value)))

watch(totalPages, (tp) => {
  if (currentPage.value >= tp) {
    scrollToPage(Math.max(0, tp - 1))
  }
})

const updateSlideCount = () => {
  if (!trackRef.value) return
  totalSlides.value = trackRef.value.children.length
}

const scrollToPage = (pageIndex: number) => {
  if (!trackRef.value) return
  let target = pageIndex
  if (props.loop) {
    if (target < 0) target = totalPages.value - 1
    else if (target >= totalPages.value) target = 0
  } else {
    target = Math.max(0, Math.min(totalPages.value - 1, target))
  }
  currentPage.value = target
  const pageWidth = trackRef.value.clientWidth
  trackRef.value.scrollTo({
    left: target * pageWidth,
    behavior: 'smooth'
  })
}

const handleScroll = () => {
  if (!trackRef.value || trackRef.value.clientWidth === 0) return
  currentPage.value = Math.round(trackRef.value.scrollLeft / trackRef.value.clientWidth)
}

let observer: MutationObserver | null = null

onMounted(() => {
  window.addEventListener('resize', handleResize)
  updateSlideCount()
  if (trackRef.value) {
    observer = new MutationObserver(updateSlideCount)
    observer.observe(trackRef.value, { childList: true })
  }
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', handleResize)
  observer?.disconnect()
})
</script>

<template>
  <div class="vue_carousel">
    <button
      v-if="showNav"
      type="button"
      class="carousel_arrow carousel_arrow_prev"
      aria-label="Previous"
      :disabled="!loop && currentPage === 0"
      @click="scrollToPage(currentPage - 1)"
    >
      <FontAwesomeIcon icon="chevron-left" />
    </button>

    <div
      ref="trackRef"
      class="carousel_track"
      :style="{ '--carousel-items': visibleItems }"
      @scroll.passive="handleScroll"
    >
      <slot />
    </div>

    <button
      v-if="showNav"
      type="button"
      class="carousel_arrow carousel_arrow_next"
      aria-label="Next"
      :disabled="!loop && currentPage >= totalPages - 1"
      @click="scrollToPage(currentPage + 1)"
    >
      <FontAwesomeIcon icon="chevron-right" />
    </button>

    <div v-if="dots && totalPages > 1" class="carousel_dots">
      <button
        v-for="page in totalPages"
        :key="page"
        type="button"
        class="carousel_dot"
        :class="{ active: currentPage === page - 1 }"
        :aria-label="`Go to slide ${page}`"
        @click="scrollToPage(page - 1)"
      />
    </div>
  </div>
</template>

<style scoped>
.vue_carousel {
  position: relative;
  width: 100%;
}

.carousel_track {
  display: flex;
  overflow-x: auto;
  scroll-snap-type: x mandatory;
  scroll-behavior: smooth;
  scrollbar-width: none;
  -ms-overflow-style: none;
}

.carousel_track::-webkit-scrollbar {
  display: none;
}

.carousel_track :deep(> *) {
  flex: 0 0 calc(100% / var(--carousel-items, 1));
  max-width: calc(100% / var(--carousel-items, 1));
  scroll-snap-align: start;
  box-sizing: border-box;
}

.carousel_arrow {
  position: absolute;
  top: 50%;
  transform: translateY(-50%);
  z-index: 10;
  width: 40px;
  height: 40px;
  border-radius: 50%;
  border: 1px solid color-mix(in srgb, var(--first-color) 30%, transparent);
  background: rgba(255, 255, 255, 0.92);
  color: var(--first-color);
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.12);
  transition: 0.2s;
}

.carousel_arrow:hover:not(:disabled) {
  background: var(--first-color);
  color: var(--white-color);
}

.carousel_arrow:disabled {
  opacity: 0.35;
  cursor: not-allowed;
}

.carousel_arrow_prev {
  left: 8px;
}

.carousel_arrow_next {
  right: 8px;
}

.carousel_dots {
  display: flex;
  justify-content: center;
  gap: 8px;
  margin-top: 12px;
}

.carousel_dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  border: 0;
  padding: 0;
  background: color-mix(in srgb, var(--first-color) 28%, transparent);
  cursor: pointer;
  transition: 0.2s;
}

.carousel_dot.active {
  background: var(--first-color);
  transform: scale(1.15);
}
</style>
