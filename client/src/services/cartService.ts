import axios from 'axios'
import type { CartItemDto } from '@/types'

export const cartService = {
  getList(isLogged: boolean) {
    const path = isLogged ? 'User/ShoppingCart/GetList' : 'Anonym/ShoppingCart/GetList'
    return axios.get<CartItemDto[]>(path)
  },
  addOrUpdate(isLogged: boolean, productId: number | string, quantity: number, variation: Record<string, string>) {
    const path = isLogged ? 'User/ShoppingCart/AddOrUpdate' : 'Anonym/ShoppingCart/AddOrUpdate'
    return axios.postForm(path, { productId, quantity, variation })
  },
  updateQuantity(isLogged: boolean, cartId: number | string, quantity: number) {
    const path = isLogged ? 'User/ShoppingCart/UpdateQuantity' : 'Anonym/ShoppingCart/UpdateQuantity'
    return axios.postForm(path, { cartId, quantity })
  },
  remove(isLogged: boolean, cartId: number | string) {
    const path = isLogged ? 'User/ShoppingCart/Delete' : 'Anonym/ShoppingCart/Delete'
    return axios.postForm(path, { cartId })
  }
}
