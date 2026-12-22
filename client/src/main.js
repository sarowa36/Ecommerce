import 'vuetify/styles'
import 'bootstrap/dist/css/bootstrap.min.css'
import './assets/main.css'
import 'vue-toastification/dist/index.css'
import '@mdi/font/css/materialdesignicons.css'

import { createVuetify } from 'vuetify'
import { VDataTableServer, VBtn, VCard, VImg, VRating } from 'vuetify/components'
import * as directives from 'vuetify/directives'

import { createApp } from 'vue'
import Toast from 'vue-toastification'
import VueScreen from 'vue-screen'
import App from './App.vue'
import router from './router'
import setupAxios from './configs/axios'
import FontAwasomeConfigSetter from './configs/fontawasome'
import { createAppPinia, hydrateAppStores } from './configs/pinia'

;(async () => {
  const app = createApp(App)

  const pinia = createAppPinia(app)
  setupAxios(app, pinia)
  await FontAwasomeConfigSetter(app)

  if (import.meta.env.DEV) app.config.compilerOptions.comments = true

  app.use(Toast)
  app.use(VueScreen, 'bootstrap')

  const vuetify = createVuetify({
    components: { VDataTableServer, VBtn, VCard, VImg, VRating },
    directives
  })
  app.use(vuetify)

  await hydrateAppStores(pinia)

  app.use(router)

  app.directive('OnClickOutsideHandler', {
    mounted(el, binding) {
      el.clickOutsideEvent = (e) => {
        if (!el.contains(e.target)) {
          binding.value()
        }
      }
      window.addEventListener('click', el.clickOutsideEvent)
    },
    beforeUnmount(el) {
      window.removeEventListener('click', el.clickOutsideEvent)
    }
  })

  app.mount('#app')
})()
