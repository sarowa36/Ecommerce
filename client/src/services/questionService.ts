import axios from 'axios'
import type {
  AdminProductQuestionDto,
  PagedList,
  ProductQuestionDto,
  UserProductQuestionDto
} from '@/types'

export const questionService = {
  getByProduct(productId: number | string) {
    return axios.get<ProductQuestionDto[]>('Anonym/ProductQuestion/GetByProduct', {
      params: { productId }
    })
  },
  ask(payload: { productId: number | string; questionText: string }) {
    return axios.postForm('User/ProductQuestion/Ask', payload)
  },
  getMyQuestions(page = 1, pageSize = 20) {
    return axios.get<PagedList<UserProductQuestionDto>>('User/ProductQuestion/GetMyQuestions', {
      params: { page, pageSize }
    })
  },
  getAdminList(onlyUnanswered = false, page = 1, pageSize = 20) {
    return axios.get<PagedList<AdminProductQuestionDto>>('Admin/ProductQuestion/GetList', {
      params: { onlyUnanswered, page, pageSize }
    })
  },
  answer(payload: { id: number; answerText: string }) {
    return axios.postForm('Admin/ProductQuestion/Answer', payload)
  },
  remove(id: number) {
    return axios.postForm('Admin/ProductQuestion/Delete', { id })
  }
}
