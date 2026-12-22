import axios from 'axios'
import type { CustomerSave } from '@/types'

export const customerSaveService = {
  getList() {
    return axios.get<CustomerSave[]>('User/CustomerSave/GetList')
  },
  getById(id: number | string) {
    return axios.get<CustomerSave>('User/CustomerSave/Get', { params: { id } })
  },
  create(payload: { name: string; productId?: number | null }) {
    return axios.postForm('User/CustomerSave/Create', payload)
  },
  update(payload: { id: number; name: string }) {
    return axios.postForm('User/CustomerSave/Update', payload)
  },
  remove(saveId: number) {
    return axios.postForm('User/CustomerSave/Delete', { saveId })
  },
  addItem(customerSaveId: number, productId: number | string) {
    return axios.postForm('User/CustomerSave/AddItem', { customerSaveId, productId })
  },
  removeItem(saveId: number, productId: number) {
    return axios.postForm('User/CustomerSave/DeleteItem', { saveId, productId })
  }
}
