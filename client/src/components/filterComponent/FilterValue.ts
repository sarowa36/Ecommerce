class FilterValue {
  value: any = null
  text: string | null = null
  selected: boolean = false

  constructor(p?: Partial<FilterValue>) {
    if (p) Object.assign(this, p)
    if (this.value != null && !this.text) {
      this.text = String(this.value)
    }
  }
}

export { FilterValue }
