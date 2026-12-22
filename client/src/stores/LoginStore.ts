import { defineStore } from 'pinia'
import { authService } from '@/services'
import type { UserInfo } from '@/types'

enum UserRole {
  Admin = 'Admin',
  User = 'User'
}

const useLoginStore = defineStore('login', {
  state: () => ({
    user: {
      name: '',
      surname: '',
      phoneNumber: '',
      roles: [] as string[]
    } as UserInfo,
    isLogged: false
  }),
  actions: {
    async loadUser() {
      const response = await authService.getUser()
      if (response.isSuccess && response.data && typeof response.data === 'object') {
        this.user = response.data
        this.isLogged = true
      } else {
        this.clearUser()
      }
    },
    clearUser() {
      this.user = { name: '', surname: '', phoneNumber: '', roles: [] }
      this.isLogged = false
    }
  },
  getters: {
    isAdmin(state) {
      return state.isLogged && state.user.roles.includes(UserRole.Admin)
    },
    fullName(state) {
      return `${state.user.name} ${state.user.surname}`.trim()
    }
  }
})

export { UserRole, useLoginStore }
