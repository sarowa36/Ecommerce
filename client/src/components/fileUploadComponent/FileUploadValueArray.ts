import { FileUploadValue } from './'

class FileUploadValueArray extends Array<FileUploadValue> {
  GetFiles(): Array<File> {
    return this.map((x) => x.file).filter((f): f is File => f != null)
  }

  AppendFilesToFormData(valueName: string, formData: FormData): void {
    let idx = 0
    this.forEach((element) => {
      if (element.isUploaded && element.link) {
        formData.append(`${valueName}[${idx}].link`, element.link)
        idx++
      } else if (element.file) {
        formData.append(`${valueName}[${idx}].file`, element.file)
        idx++
      }
    })
  }
}

export { FileUploadValueArray }
