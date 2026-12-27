import { Guid } from 'guid-typescript'
import { useToast } from 'vue-toastification'
import axios from 'axios'
import type { App } from 'vue'
import type { Pinia } from 'pinia'
import { useUiStore } from '@/stores/uiStore'

function readCookie(name: string): string | null {
  if (typeof document === 'undefined' || !document.cookie) return null
  const prefix = `${encodeURIComponent(name)}=`
  for (const rawPart of document.cookie.split(';')) {
    const part = rawPart.trim()
    if (part.startsWith(prefix)) {
      return decodeURIComponent(part.slice(prefix.length))
    }
  }
  return null
}

export default function setupAxios(app: App<Element>, pinia: Pinia) {
  const uiStore = useUiStore(pinia)

  axios.defaults.baseURL = location.origin + '/api/'
  axios.defaults.xsrfCookieName = 'XSRF-TOKEN'
  axios.defaults.xsrfHeaderName = 'X-XSRF-TOKEN'
  axios.defaults.validateStatus = (status) => status >= 200 && status <= 600

  axios.interceptors.request.use(
    (request) => {
      request.id = Guid.create().toString()
      const method = (request.method || 'get').toLowerCase()
      if (method !== 'get' && method !== 'head' && method !== 'options') {
        const xsrfToken = readCookie('XSRF-TOKEN')
        if (xsrfToken && request.headers) {
          request.headers['X-XSRF-TOKEN'] = xsrfToken
        }
      }
      uiStore.startRequest(request.id)
      return request
    },
    (error) => {
      uiStore.finishRequest(error?.config?.id)
      return Promise.reject(error)
    }
  )

  axios.interceptors.response.use(
    async (response) => {
      const cfg = response.config as any
      if (
        response.status === 400 &&
        response.data?.antiforgeryRequired === true &&
        cfg &&
        !cfg._xsrfRetried
      ) {
        uiStore.finishRequest(cfg.id)
        cfg._xsrfRetried = true
        if (!readCookie('XSRF-TOKEN')) {
          await axios.get('Identity/CsrfToken')
        }
        return axios.request(cfg)
      }

      const toast = useToast()
      const serverErrorGroup = response.status >= 500
      const requestErrorGroup = response.status >= 400 && response.status < 500

      if (response.data?.redirect) {
        window.location.href = response.data.redirect
      }

      if (serverErrorGroup) {
        toast.error(
          'A server error occurred. Please try again later.\n' + (response.data?.modelOnly || '')
        )
      } else if (requestErrorGroup && response.status !== 404) {
        const detail = response.data?.modelOnly || response.data?.ModelOnly || ''
        if (detail) {
          toast.warning(detail)
        } else {
          const hasFieldErrors =
            response.data &&
            typeof response.data === 'object' &&
            Object.keys(response.data).length > 0
          if (!hasFieldErrors) {
            toast.warning('Please check your request and try again.')
          }
        }
      }

      response.isSuccess = !serverErrorGroup && !requestErrorGroup
      uiStore.finishRequest(response.config?.id)
      return response
    },
    (error) => {
      uiStore.finishRequest(error?.config?.id)
      const toast = useToast()
      toast.error('Network error. Please check your connection.')
      return Promise.reject(error)
    }
  )

  Object.defineProperty(app.config.globalProperties, 'isLoading', {
    get: () => uiStore.isLoading
  })
}
