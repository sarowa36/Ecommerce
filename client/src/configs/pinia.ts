import { createPinia, type Pinia } from 'pinia'
import type { App } from 'vue'
import useCartStore from '@/stores/CartStore'
import { useCategoryStore } from '@/stores/CategoryStore'
import { useLoginStore } from '@/stores/LoginStore'

export function createAppPinia(app: App<Element>): Pinia {
  const pinia = createPinia()
  app.use(pinia)
  return pinia
}

export async function hydrateAppStores(pinia: Pinia) {
  const categoryStore = useCategoryStore(pinia)
  const loginStore = useLoginStore(pinia)
  const cartStore = useCartStore(pinia)

  // Load auth state before cart so authenticated users always load DB cart instead of cookie cart
  await Promise.all([categoryStore.load(), loginStore.loadUser()])
  await cartStore.loadCart()
}
