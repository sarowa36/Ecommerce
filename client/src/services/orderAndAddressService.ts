import axios from 'axios'
import type { AddressDto, OrderDto, PagedList } from '@/types'

export const orderService = {
  getUserOrders(index: number) {
    return axios.get<PagedList<OrderDto>>('User/Order/GetList', { params: { index } })
  },
  cancelUserOrder(orderId: number) {
    return axios.get('User/Order/Cancel', { params: { orderId } })
  },
  getAdminOrders(orderStatus: number | null, index: number) {
    return axios.get<PagedList<OrderDto>>('Admin/Order/GetList', { params: { orderStatus, index } })
  },
  acceptOrder(id: number) {
    return axios.postForm<OrderDto>('Admin/Order/Accept', { id })
  },
  ignoreOrder(id: number) {
    return axios.postForm<OrderDto>('Admin/Order/Ignore', { id })
  },
  sendToCargo(id: number, cargoCode: string) {
    return axios.postForm<OrderDto>('Admin/Order/SendToCargo', { id, cargoCode })
  },
  deliverOrder(id: number) {
    return axios.postForm<OrderDto>('Admin/Order/Delivered', { id })
  }
}

export const addressService = {
  getList() {
    return axios.get<AddressDto[]>('User/Address/GetList')
  },
  create(payload: { name: string; cityId: number; districtId: number; zip: string | number; detail: string }) {
    return axios.postForm<{ id: number }>('User/Address/Create', payload)
  },
  update(payload: { id: number; name: string; cityId: number; districtId: number; zip: string | number; detail: string }) {
    return axios.postForm('User/Address/Update', payload)
  }
}

export const paymentService = {
  startPayment(payload: { selectedAddressId: number | null; targetName: string | null; targetPhone: string | null }) {
    return axios.postForm<{ redirect: string }>('User/Payment/StartPayment', payload)
  }
}
