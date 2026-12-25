import type { ProductVariation, SelectedProductVariation } from './common'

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
  image: string | null
  rating?: number
  reviewCount?: number
}

export interface ProductDetail {
  id: string
  name: string
  price: number
  images: string[]
  variation: ProductVariation[] | null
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
  categoryId: number | null
  images: string[]
  variation: ProductVariation[] | null
}

export interface CartItemDto {
  id: number | string
  productId: number
  productImage: string
  productName: string
  productPrice: number
  quantity: number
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
  discount: number
  paidPrice: number
  cargoCode: string | null
  orderStatus: number
  createDate: string
  deliveredDate?: string | null
  address: AddressDto | null
  targetName: string
  targetPhone: string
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
