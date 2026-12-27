import { OrderItemValue } from '@/components/orderItemComponent/'
import OrderStatus from './OrderStatus'

class OrderAddress {
  id: number | null = null
  name: string = ''
  cityId: number | null = null
  districtId: number | null = null
  zip: string = ''
  detail: string = ''

  constructor(p?: Partial<OrderAddress> | null) {
    if (p) {
      Object.assign(this, p)
      if (p.zip != null) {
        const raw = String(p.zip).trim()
        this.zip = /^\d{1,4}$/.test(raw) ? raw.padStart(5, '0') : raw
      }
    }
  }
}

class OrderValue {
  id: number = 0
  orderItems: Array<OrderItemValue> = []
  totalPrice: number = 0
  shippingFee: number = 0
  discount: number = 0
  couponCode: string | null = null
  paidPrice: number = 0
  cargoCode: string = ''
  cargoAmount: string = 'Free'
  orderStatus: OrderStatus = OrderStatus.PaymentFail
  createDate: Date = new Date()
  deliveredDate: Date | null = null
  address: OrderAddress | null = null
  targetName: string = ''
  targetPerson: string = ''
  targetPhone: string = ''
  customerName: string | null = null
  customerEmail: string | null = null
  paymentId: string | null = null
  paymentFailureReason: string | null = null
  paymentErrorCode: string | null = null
  paymentErrorGroup: string | null = null

  constructor(p?: Partial<OrderValue> | Record<string, any> | null) {
    if (p) {
      Object.assign(this, p)
      if (typeof p.createDate === 'string') {
        this.createDate = new Date(p.createDate)
      }
      if (typeof p.deliveredDate === 'string') {
        this.deliveredDate = new Date(p.deliveredDate)
      }
      if (p.address) {
        this.address = new OrderAddress(p.address)
      }
      if (!this.targetName && p.targetPerson) {
        this.targetName = p.targetPerson
      }
      const fee = Number(p.shippingFee ?? 0)
      this.shippingFee = Number.isFinite(fee) ? fee : 0
      this.cargoAmount = this.shippingFee > 0 ? `$ ${this.shippingFee.toFixed(2)}` : 'Free'
    }
  }
}

export default OrderValue
export { OrderValue }
