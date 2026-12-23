import axios from 'axios'
import type { ProductReviewSummaryDto } from '@/types'

export const reviewService = {
  getByProduct(productId: number | string) {
    return axios.get<ProductReviewSummaryDto>('Anonym/ProductReview/GetByProduct', {
      params: { productId }
    })
  },
  create(payload: { productId: number | string; rating: number; comment: string }) {
    return axios.postForm('User/ProductReview/Create', payload)
  },
  remove(id: number) {
    return axios.postForm('User/ProductReview/Delete', { id })
  },
  vote(reviewId: number, isHelpful: boolean) {
    return axios.postForm('User/ProductReview/Vote', { reviewId, isHelpful })
  }
}
