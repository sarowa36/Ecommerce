import axios from 'axios'
import type { UserInfo } from '@/types'

export const authService = {
  getUser() {
    return axios.get<UserInfo | ''>('Identity/GetUser')
  },
  login(email: string, password: string) {
    return axios.postForm('Identity/Login', { email, password })
  },
  register(payload: {
    name: string
    surname: string
    email: string
    phoneNumber: string
    password: string
    passwordConfirm: string
  }) {
    return axios.postForm('Identity/Register', payload)
  },
  confirmEmail(userId: string, token: string) {
    return axios.postForm('Identity/EmailConfirm', { userId, token })
  },
  forgotPasswordRequest(email: string) {
    return axios.postForm('Identity/ForgotPasswordRequest', { email })
  },
  forgotPasswordConfirm(payload: {
    userId: string
    token: string
    newPassword: string
    newPasswordConfirm: string
  }) {
    return axios.postForm('Identity/ForgotPasswordConfirm', payload)
  },
  changePassword(payload: {
    oldPassword: string
    newPassword: string
    newPasswordConfirm: string
  }) {
    return axios.postForm('Identity/PasswordChange', payload)
  },
  updateProfile(payload: { name: string; surname: string; phoneNumber: string }) {
    return axios.postForm('Identity/UpdateProfile', payload)
  },
  logout() {
    return axios.postForm('Identity/Logout', {})
  }
}
