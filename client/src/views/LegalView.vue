<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { PageBannerComponent, BreadcrumbValue } from '@/components/pageBannerComponent'

const route = useRoute()

interface LegalSection {
  heading: string
  body: string
}

const contentMap: Record<string, { title: string; updated: string; sections: LegalSection[] }> = {
  terms: {
    title: 'Terms of Service',
    updated: 'Last updated: 2026',
    sections: [
      {
        heading: '1. Using Our Store',
        body: 'By browsing or placing an order on Salsha, you agree to provide accurate contact and delivery details and to use the platform in accordance with applicable laws.'
      },
      {
        heading: '2. Orders & Pricing',
        body: 'All prices are displayed clearly before checkout. Orders are confirmed once payment is verified and approved by our fulfillment team.'
      },
      {
        heading: '3. Shipping & Cancellations',
        body: 'Pending orders can be cancelled prior to preparation. Delivered items are eligible for return within 14 days in unused condition.'
      }
    ]
  },
  privacy: {
    title: 'Privacy Policy',
    updated: 'Last updated: 2026',
    sections: [
      {
        heading: '1. Information We Collect',
        body: 'We collect only the information needed to fulfill your orders and manage your account: your name, email address, phone number, and saved shipping addresses.'
      },
      {
        heading: '2. Payment Security',
        body: 'Card details are processed securely through our payment provider (Iyzipay) and are never stored on our servers.'
      },
      {
        heading: '3. Your Rights',
        body: 'You can review your saved information anytime from your Profile and Addresses pages or request updates through our Contact page.'
      }
    ]
  },
  cookies: {
    title: 'Cookie Policy',
    updated: 'Last updated: 2026',
    sections: [
      {
        heading: '1. Essential Cookies',
        body: 'We use strictly necessary cookies to keep you signed in and to preserve your shopping cart while browsing as a guest.'
      },
      {
        heading: '2. Managing Cookies',
        body: 'You can control or clear cookies from your browser settings at any time; disabling essential cookies may affect cart and login functionality.'
      }
    ]
  }
}

const legalDoc = computed(() => {
  const key = (route.meta.legalType as string) || 'terms'
  return contentMap[key] ?? contentMap.terms
})

const breadcrumbs = computed(() => [new BreadcrumbValue({ text: legalDoc.value.title })])
</script>

<template>
  <PageBannerComponent :breadcrumbList="breadcrumbs" :title="legalDoc.title" />
  <div class="container py-5">
    <div class="legal_box theme_border bg-white p-4 p-md-5 mx-auto">
      <div class="text-muted small mb-4">{{ legalDoc.updated }}</div>
      <div v-for="section in legalDoc.sections" :key="section.heading" class="mb-4">
        <h5 class="text_theme mb-2">{{ section.heading }}</h5>
        <p class="text-muted lh-lg mb-0">{{ section.body }}</p>
      </div>
    </div>
  </div>
</template>

<style scoped>
.legal_box {
  max-width: 820px;
  border-radius: 6px;
}
</style>
