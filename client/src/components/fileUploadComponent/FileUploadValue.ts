import { Guid } from 'guid-typescript'

class FileUploadValue {
  id: string = Guid.create().toString()
  file: File | null = null
  link: string = ''
  isUploaded: boolean = false

  constructor(p?: Partial<FileUploadValue>) {
    if (p) Object.assign(this, p)
    if (!this.id) this.id = Guid.create().toString()
  }
}

export { FileUploadValue }
