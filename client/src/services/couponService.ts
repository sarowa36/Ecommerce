import axios from 'axios'
import type {
  CouponCalculationDto,
  CouponDiscountType,
  CouponDto,
  CouponPagedListDto,
  PricingConfigDto
} from '@/types'

export const couponService = {
  getPricingConfig() {
    return axios.get<PricingConfigDto>('Anonym/Coupon/PricingConfig')
  },
  validate(code: string, subtotal: number) {
    return axios.postForm<CouponCalculationDto>('Anonym/Coupon/Validate', {
      code,
      subtotal: subtotal.toFixed(2)
    })
  },
  getAdminList(params?: { exhausted?: boolean; page?: number; pageSize?: number }) {
    return axios.get<CouponPagedListDto>('Admin/Coupon/GetList', {
      params: {
        exhausted: params?.exhausted ?? false,
        page: params?.page ?? 1,
        pageSize: params?.pageSize ?? 20
      }
    })
  },
  create(payload: {
    code: string
    discountType: CouponDiscountType
    discountValue: number | string
    minimumOrderAmount?: number | string | null
    maxDiscountAmount?: number | string | null
    usageLimit?: number | string | null
    expiresAt?: string | null
    isActive: boolean
  }) {
    return axios.postForm<CouponDto>('Admin/Coupon/Create', payload)
  },
  toggleActive(id: number) {
    return axios.postForm<CouponDto>('Admin/Coupon/ToggleActive', { id })
  },
  endEarly(id: number) {
    return axios.postForm<CouponDto>('Admin/Coupon/EndEarly', { id })
  },
  remove(id: number) {
    return axios.postForm('Admin/Coupon/Delete', { id })
  }
}
