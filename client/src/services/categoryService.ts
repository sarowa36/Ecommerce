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
    return axios.postForm('Admin/Category/UpdateSortIndex', sortIndex)
  },
  remove(id: number) {
    return axios.get('Admin/Category/Delete', { params: { id } })
  }
}
