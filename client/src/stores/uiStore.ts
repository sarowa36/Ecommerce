import { defineStore } from 'pinia'
import { computed, ref } from 'vue'

export const useUiStore = defineStore('ui', () => {
  const activeRequestIds = ref<string[]>([])
  const dashboardMode = ref<'user' | 'admin'>('user')

  const isLoading = computed(() => activeRequestIds.value.length > 0)

  function startRequest(id: string) {
    activeRequestIds.value.push(id)
  }

  function finishRequest(id?: string) {
    if (!id) return
    activeRequestIds.value = activeRequestIds.value.filter((x) => x !== id)
  }

  function setDashboardMode(mode: 'user' | 'admin') {
    dashboardMode.value = mode
  }

  return {
    activeRequestIds,
    dashboardMode,
    isLoading,
    startRequest,
    finishRequest,
    setDashboardMode
  }
})
