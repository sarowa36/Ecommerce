export type ApiErrorMap = Record<string, string>

export interface SelectedProductVariation {
  id: string
  name: string
  value: string
}

export interface ProductVariation {
  id?: string
  name: string
  value: string[]
}

export interface ProductVariantStock {
  key: string
  selections: Record<string, string>
  stock: number
}

export interface PagedList<T> {
  values: T[]
  count: number
}

export interface AdminPagedList<T> {
  values: T[]
  totalCount: number
}
