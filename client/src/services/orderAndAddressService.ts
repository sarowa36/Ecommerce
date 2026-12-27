import axios from 'axios'
import type { AddressDto, OrderDto, PagedList } from '@/types'

export const orderService = {
  getUserOrders(index: number, count = 20) {
    return axios.get<PagedList<OrderDto>>('User/Order/GetList', { params: { index, count } })
  },
  cancelUserOrder(orderId: number) {
    return axios.postForm('User/Order/Cancel', { orderId })
  },
  getAdminOrders(orderStatus: number | null, index: number, count = 20) {
    return axios.get<PagedList<OrderDto>>('Admin/Order/GetList', { params: { orderStatus, index, count } })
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
  },
  remove(id: number) {
    return axios.postForm('User/Address/Delete', { id })
  }
}

export const orderRefundService = {
  getUserRefunds(page = 1, pageSize = 20) {
    return axios.get<PagedList<any>>('User/OrderRefund/GetList', { params: { page, pageSize } })
  },
  createRefund(items: Record<number, number>, message: string) {
    const formData = new FormData()
    Object.entries(items).forEach(([itemId, qty]) => {
      formData.append(`items[${itemId}]`, String(qty))
    })
    formData.append('message', message)
    return axios.postForm('User/OrderRefund/CreateRefund', formData)
  },
  cancelRefund(id: number) {
    return axios.postForm('User/OrderRefund/CancelRefund', { id })
  },
  getAdminRefunds(page = 1, pageSize = 20, status?: number | null) {
    return axios.get<PagedList<any>>('Admin/OrderRefund/GetList', { params: { status, page, pageSize } })
  },
  approveRefund(id: number, cargoCode: string) {
    return axios.postForm('Admin/OrderRefund/Approve', { id, cargoCode })
  },
  acceptRefund(id: number) {
    return axios.postForm('Admin/OrderRefund/Accept', { id })
  },
  ignoreRefund(id: number) {
    return axios.postForm('Admin/OrderRefund/Ignore', { id })
  },
  updateSellerMessage(id: number, message: string) {
    return axios.postForm('Admin/OrderRefund/UpdateSellerMessage', { id, message })
  }
}

export const paymentService = {
  startPayment(payload: {
    selectedAddressId: number | null
    targetName: string | null
    targetPhone: string | null
    couponCode?: string | null
  }) {
    return axios.postForm<{ redirect: string }>('User/Payment/StartPayment', payload)
  }
}
