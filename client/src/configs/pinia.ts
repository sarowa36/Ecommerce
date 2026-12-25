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

  // Use allSettled/try-catch so the SPA always mounts even if the backend is temporarily unreachable.
  await Promise.allSettled([categoryStore.load(), loginStore.loadUser()])
  try {
    await cartStore.loadCart()
  } catch {
    // Guest/offline fallback: keep empty cart state.
  }
}
