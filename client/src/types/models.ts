import type { ProductVariation, ProductVariantStock, SelectedProductVariation } from './common'

export interface UserInfo {
  name: string
  surname: string
  phoneNumber: string
  roles: string[]
}

export interface CategoryDto {
  id: number
  name: string
  parentId: number | null
  sortIndex: number
  childrens: CategoryDto[]
}

export interface ProductListItem {
  id: string
  name: string
  price: number
  compareAtPrice?: number | null
  stock?: number
  image: string | null
  rating?: number
  reviewCount?: number
}

export interface LowStockProductDto {
  id: number
  name: string
  price: number
  stock: number
  image: string | null
  variantCount: number
  outOfStockVariantCount: number
}

export interface ProductDetail {
  id: string
  name: string
  price: number
  compareAtPrice?: number | null
  stock: number
  images: string[]
  variation: ProductVariation[] | null
  variantStocks?: ProductVariantStock[] | null
  categoryId: number | null
  description: string
  rating?: number
  reviewCount?: number
}

export interface ProductUpdateDetail {
  id: number
  name: string
  description: string
  price: number
  compareAtPrice?: number | null
  stock: number
  categoryId: number | null
  images: string[]
  variation: ProductVariation[] | null
  variantStocks?: ProductVariantStock[] | null
}

export interface CartItemDto {
  id: number | string
  productId: number
  productImage: string
  productName: string
  productPrice: number
  compareAtPrice?: number | null
  quantity: number
  availableStock?: number
  variation: SelectedProductVariation[]
  selectedVariation?: SelectedProductVariation[]
}

export interface AddressDto {
  id: number
  name: string
  cityId: number
  districtId: number
  zip: string | number
  detail: string
}

export interface CustomerSaveItemProduct {
  id: number
  name: string
  price?: number
  compareAtPrice?: number | null
  stock?: number
  images: string[]
}

export interface CustomerSaveItem {
  id: number
  product: CustomerSaveItemProduct
}

export interface CustomerSave {
  id: number
  name: string
  items: CustomerSaveItem[]
}

export interface OrderItemDto {
  id: number
  productId: number
  productName: string
  productImage: string
  price: number
  quantity: number
  refundableQuantity: number
  orderItemStatus: number
  variation: SelectedProductVariation[]
}

export interface OrderDto {
  id: number
  orderItems: OrderItemDto[]
  totalPrice: number
  shippingFee?: number
  discount: number
  couponCode?: string | null
  paidPrice: number
  cargoCode: string | null
  orderStatus: number
  createDate: string
  deliveredDate?: string | null
  address: AddressDto | null
  targetName: string
  targetPhone: string
  customerName?: string | null
  customerEmail?: string | null
  paymentId?: string | null
  paymentFailureReason?: string | null
  paymentErrorCode?: string | null
  paymentErrorGroup?: string | null
}

export enum CouponDiscountType {
  Percentage = 0,
  FixedAmount = 1
}

export interface CouponDto {
  id: number
  code: string
  discountType: CouponDiscountType
  discountValue: number
  minimumOrderAmount: number | null
  maxDiscountAmount: number | null
  usageLimit: number | null
  usedCount: number
  expiresAt: string | null
  isActive: boolean
  isExhausted?: boolean
  exhaustedReason?: string | null
  createDate: string
}

export interface CouponPagedListDto {
  values: CouponDto[]
  count: number
  activeCount: number
  exhaustedCount: number
}

export interface PricingConfigDto {
  standardShippingFee: number
  freeShippingThreshold: number
}

export interface CouponCalculationDto {
  code: string
  discountType: CouponDiscountType
  discountValue: number
  discountAmount: number
  shippingFee: number
  finalTotal: number
}

export interface ProductReviewDto {
  id: number
  productId: number
  userName: string
  rating: number
  comment: string
  createDate: string
  helpfulCount: number
  notHelpfulCount: number
  userVote: boolean | null
  isOwner: boolean
}

export interface ProductReviewSummaryDto {
  averageRating: number
  reviewCount: number
  canReview: boolean
  hasReviewed: boolean
  reviews: ProductReviewDto[]
}

export interface ProductQuestionDto {
  id: number
  productId: number
  userName: string
  questionText: string
  answerText: string | null
  createDate: string
  answeredAt: string | null
}

export interface UserProductQuestionDto extends ProductQuestionDto {
  productName: string
  productImage: string | null
}

export interface AdminProductQuestionDto extends UserProductQuestionDto {
  userEmail: string
}

export interface ContactMessageDto {
  id: number
  name: string
  surname: string
  phone: string
  email: string
  subject: string
  message: string
  isRead: boolean
  createDate: string
}

export interface ContactPagedListDto {
  values: ContactMessageDto[]
  count: number
  unreadCount: number
}
