import axios from 'axios'
import type { ContactMessageDto } from '@/types'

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
  getAdminList() {
    return axios.get<ContactMessageDto[]>('Admin/Contact/GetList')
  },
  markAsRead(id: number) {
    return axios.postForm('Admin/Contact/MarkAsRead', { id })
  },
  remove(id: number) {
    return axios.postForm('Admin/Contact/Delete', { id })
  }
}
