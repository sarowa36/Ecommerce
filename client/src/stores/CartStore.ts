import { defineStore } from 'pinia'
import type { AxiosResponse } from 'axios'
import { cartService } from '@/services'
import { useLoginStore, UserRole } from './LoginStore'
import type { CartItemDto, SelectedProductVariation } from '@/types'

class SelectedVariation implements SelectedProductVariation {
  id: string = ''
  name: string = ''
  value: string = ''
  constructor(p?: Partial<SelectedProductVariation>) {
    if (p) Object.assign(this, p)
  }
}

class CartItem {
  id: number | string = 0
  productId: number = 0
  productImage: string = ''
  productName: string = ''
  productPrice: number = 0
  compareAtPrice: number | null = null
  quantity: number = 0
  availableStock: number = 99
  variation: Array<SelectedVariation> = []

  constructor(p?: Partial<CartItemDto>) {
    if (p) {
      Object.assign(this, p)
      if (typeof p.availableStock !== 'number') {
        this.availableStock = 99
      }
      const rawVariations = p.variation ?? p.selectedVariation ?? []
      this.variation = rawVariations.map((v) => new SelectedVariation(v))
    }
  }
}

const useCartStore = defineStore('cart', {
  state: () => ({
    items: new Array<CartItem>()
  }),
  getters: {
    totalItemCount(state): number {
      return state.items.reduce((sum, item) => sum + item.quantity, 0)
    },
    subtotal(state): number {
      return state.items.reduce((sum, item) => sum + item.quantity * item.productPrice, 0)
    }
  },
  actions: {
    async loadCart() {
      const loginStore = useLoginStore()
      const useUserCart = loginStore.isLogged && loginStore.user.roles.includes(UserRole.User)
      const res = await cartService.getList(useUserCart)
      this.items = new Array<CartItem>()
      if (res.isSuccess && Array.isArray(res.data)) {
        res.data.forEach((element) => {
          this.items.push(new CartItem(element))
        })
      }
    },
    async addOrUpdate(
      productId: number | string,
      quantity: number,
      variation: Record<string, string>
    ): Promise<AxiosResponse<any, any>> {
      const loginStore = useLoginStore()
      const useUserCart = loginStore.isLogged && loginStore.user.roles.includes(UserRole.User)
      return await cartService.addOrUpdate(useUserCart, productId, quantity, variation)
    },
    async updateQuantity(
      cartId: number | string,
      quantity: number
    ): Promise<AxiosResponse<any, any>> {
      const loginStore = useLoginStore()
      const useUserCart = loginStore.isLogged && loginStore.user.roles.includes(UserRole.User)
      return await cartService.updateQuantity(useUserCart, cartId, quantity)
    },
    async delete(cartId: number | string): Promise<AxiosResponse<any, any>> {
      const loginStore = useLoginStore()
      const useUserCart = loginStore.isLogged && loginStore.user.roles.includes(UserRole.User)
      return await cartService.remove(useUserCart, cartId)
    }
  }
})

export { CartItem, SelectedVariation, useCartStore }
export default useCartStore
