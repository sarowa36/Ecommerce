import { Guid } from 'guid-typescript'
import { useToast } from 'vue-toastification'
import axios from 'axios'
import type { App } from 'vue'
import type { Pinia } from 'pinia'
import { useUiStore } from '@/stores/uiStore'

export default function setupAxios(app: App<Element>, pinia: Pinia) {
  const uiStore = useUiStore(pinia)

  axios.defaults.baseURL = location.origin + '/api/'
  axios.defaults.validateStatus = (status) => status >= 200 && status <= 600

  axios.interceptors.request.use(
    (request) => {
      request.id = Guid.create().toString()
      uiStore.startRequest(request.id)
      return request
    },
    (error) => {
      uiStore.finishRequest(error?.config?.id)
      return Promise.reject(error)
    }
  )

  axios.interceptors.response.use(
    (response) => {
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
