import { defineStore } from 'pinia'
import { categoryService } from '@/services'
import type { CategoryDto } from '@/types'

class Category implements CategoryDto {
  id: number = 0
  name: string = ''
  parentId: number | null = null
  childrens: Array<Category> = []
  isDeleted: boolean = false
  sortIndex: number = 0

  constructor(p?: Partial<CategoryDto> | null) {
    if (p) Object.assign(this, p)
  }
}

const useCategoryStore = defineStore('categoryStore', {
  state: () => ({
    values: new Array<Category>()
  }),
  actions: {
    async load() {
      const response = await categoryService.getList()
      if (response.isSuccess && Array.isArray(response.data)) {
        this.values = response.data.map((c) => new Category(c))
      }
    },
    parentCategories(id: number, includeSelf: boolean = true): Array<Category> {
      const result: Category[] = []
      if (id && this.values.length > 0) {
        let categoryId: number | null = id
        const visited = new Set<number>()
        while (categoryId != null && !visited.has(categoryId)) {
          visited.add(categoryId)
          const category = this.values.find((x) => x.id === categoryId)
          if (!category) break
          if (!(categoryId === id && !includeSelf)) {
            result.push(category)
          }
          categoryId = category.parentId
        }
      }
      result.reverse()
      return result
    },
    childCategories(id: number, includeSelf: boolean = true): Array<Category> {
      let result: Category[] = []
      if (id && this.values.length > 0) {
        if (includeSelf) {
          const self = this.values.find((x) => x.id === id)
          if (self) result.push(self)
        }
        const children = this.values.filter((x) => x.parentId === id)
        children.forEach((child) => {
          result.push(child)
          if (this.values.some((y) => y.parentId === child.id)) {
            result = result.concat(this.childCategories(child.id, false))
          }
        })
      }
      return result
    },
    categoriesWithParentNams(id: number): Array<Category> {
      let list: Category[] = []
      if (id) {
        const excluded = this.childCategories(id)
        list = this.values.filter((item) => !excluded.some((child) => child.id === item.id))
      } else {
        list = this.values
      }

      const cloned: Category[] = JSON.parse(JSON.stringify(list))
      cloned.forEach((item) => {
        const parentList = this.parentCategories(item.id)
        if (parentList.length >= 4) {
          item.name = parentList
            .slice(0, 2)
            .concat(parentList.slice(parentList.length - 2))
            .map((x) => x.name)
            .join('/')
        } else {
          item.name = parentList.map((x) => x.name).join('/')
        }
      })
      return cloned
    },
    get(id: number): Category | undefined {
      return this.values.find((x) => x.id === id)
    }
  }
})

export { Category, useCategoryStore }
