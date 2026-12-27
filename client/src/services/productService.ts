import axios from 'axios'
import type {
  AdminPagedList,
  LowStockProductDto,
  PagedList,
  ProductDetail,
  ProductListItem,
  ProductUpdateDetail
} from '@/types'

export const productService = {
  getCatalogList(params?: {
    categories?: number[]
    sort?: number
    min?: number | string
    max?: number | string
    search?: string
    page?: number | string
    inStockOnly?: boolean
  }) {
    return axios.get<PagedList<ProductListItem>>('Anonym/Product/GetList', { params })
  },
  getById(id: number | string) {
    return axios.get<ProductDetail>('Anonym/Product/Get', { params: { id } })
  },
  getAdminList(params: {
    page: number | string
    itemsPerPage: number | string
    sortKey?: string
    sortOrder?: string
  }) {
    return axios.get<AdminPagedList<ProductListItem>>('Admin/Product/GetList', { params })
  },
  getLowStock(threshold = 5, take = 15) {
    return axios.get<LowStockProductDto[]>('Admin/Product/LowStock', { params: { threshold, take } })
  },
  getForUpdate(id: number | string) {
    return axios.get<ProductUpdateDetail>('Admin/Product/Update', { params: { id } })
  },
  create(formData: FormData) {
    return axios.postForm('Admin/Product/Create', formData)
  },
  update(formData: FormData) {
    return axios.postForm('Admin/Product/Update', formData)
  },
  remove(id: number | string) {
    return axios.postForm('Admin/Product/Delete', { id })
  }
}
