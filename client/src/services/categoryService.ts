import axios from 'axios'
import type { CategoryDto } from '@/types'

export const categoryService = {
  getList() {
    return axios.get<CategoryDto[]>('Anonym/Category/GetList')
  },
  getAdminList() {
    return axios.get<CategoryDto[]>('Admin/Category/GetList')
  },
  getAdminListWithParentNames(id?: number) {
    return axios.get<CategoryDto[]>('Admin/Category/GetListWithParentNames', { params: { id } })
  },
  getForUpdate(id: number | string) {
    return axios.get<{ id: number; name: string; parentId: number | null }>('Admin/Category/Update', {
      params: { id }
    })
  },
  create(payload: { name: string; parentId?: number | null }) {
    return axios.postForm('Admin/Category/Create', payload)
  },
  update(payload: { id: number; name: string; parentId?: number | null }) {
    return axios.postForm('Admin/Category/Update', payload)
  },
  updateSortIndex(sortIndex: Record<number, number>) {
    const formData = new FormData()
    Object.entries(sortIndex).forEach(([id, idx]) => {
      formData.append(`sortIndex[${id}]`, String(idx))
    })
    return axios.postForm('Admin/Category/UpdateSortIndex', formData)
  },
  remove(id: number) {
    return axios.postForm('Admin/Category/Delete', { id })
  }
}
