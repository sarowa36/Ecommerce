class ProductComponentValue {
  id: number | string = 0
  image: string | Array<string> = ''
  name: string = ''
  price: number | string = ''
  compareAtPrice: number | null = null
  stock: number = 20
  rating: number = 0
  reviewCount: number = 0
  star: string = 'New'

  constructor(p?: Partial<ProductComponentValue> | null) {
    if (p) {
      Object.assign(this, p)
      if (typeof p.stock !== 'number') {
        this.stock = 20
      }
      if (typeof p.rating === 'number' && p.rating > 0) {
        this.star = p.rating.toFixed(1)
      } else if (p.star && p.star !== '5.0') {
        this.star = p.star
      } else {
        this.star = 'New'
      }
    }
  }
}

export { ProductComponentValue }
