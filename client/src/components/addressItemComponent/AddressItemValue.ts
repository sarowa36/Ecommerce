class AddressItemValue {
  id: number | null = null
  name: string = ''
  cityId: number | null = null
  districtId: number | null = null
  zip: string = ''
  detail: string = ''

  constructor(p?: Partial<AddressItemValue> | null) {
    if (p) {
      Object.assign(this, p)
      if (p.zip != null) {
        const raw = String(p.zip).trim()
        this.zip = /^\d{1,4}$/.test(raw) ? raw.padStart(5, '0') : raw
      }
    }
  }
}

export { AddressItemValue }
