import 'axios'

declare module 'axios' {
  export interface InternalAxiosRequestConfig {
    id?: string
  }
  export interface AxiosResponse {
    isSuccess: boolean
  }
}
