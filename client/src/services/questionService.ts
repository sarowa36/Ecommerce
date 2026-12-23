import axios from 'axios'
import type { AdminProductQuestionDto, ProductQuestionDto, UserProductQuestionDto } from '@/types'

export const questionService = {
  getByProduct(productId: number | string) {
    return axios.get<ProductQuestionDto[]>('Anonym/ProductQuestion/GetByProduct', {
      params: { productId }
    })
  },
  ask(payload: { productId: number | string; questionText: string }) {
    return axios.postForm('User/ProductQuestion/Ask', payload)
  },
  getMyQuestions() {
    return axios.get<UserProductQuestionDto[]>('User/ProductQuestion/GetMyQuestions')
  },
  getAdminList(onlyUnanswered = false) {
    return axios.get<AdminProductQuestionDto[]>('Admin/ProductQuestion/GetList', {
      params: { onlyUnanswered }
    })
  },
  answer(payload: { id: number; answerText: string }) {
    return axios.postForm('Admin/ProductQuestion/Answer', payload)
  },
  remove(id: number) {
    return axios.postForm('Admin/ProductQuestion/Delete', { id })
  }
}
