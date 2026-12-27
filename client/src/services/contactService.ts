import axios from 'axios'
import type { ContactPagedListDto } from '@/types'

export const contactService = {
  send(payload: {
    name: string
    surname: string
    phone: string
    email: string
    subject: string
    message: string
  }) {
    return axios.postForm('Anonym/Contact/Send', payload)
  },
  getAdminList(page = 1, pageSize = 20) {
    return axios.get<ContactPagedListDto>('Admin/Contact/GetList', {
      params: { page, pageSize }
    })
  },
  markAsRead(id: number) {
    return axios.postForm('Admin/Contact/MarkAsRead', { id })
  },
  remove(id: number) {
    return axios.postForm('Admin/Contact/Delete', { id })
  }
}
