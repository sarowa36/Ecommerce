import type { CustomerSave, CustomerSaveItem } from '@/types'

class CustomerSaveValue implements CustomerSave {
  id: number = 0
  name: string = ''
  items: CustomerSaveItem[] = []

  constructor(p?: Partial<CustomerSave> | null) {
    if (p) Object.assign(this, p)
  }
}

export { CustomerSaveValue }
