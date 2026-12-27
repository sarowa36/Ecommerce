import { createRouter, createWebHistory } from 'vue-router'
import RouterMethodEnum from './RouterMethodEnum'
import { useLoginStore } from '@/stores/LoginStore'

import HomeView from '@/views/HomeView.vue'
import ShopView from '@/views/ShopView.vue'
import ProductView from '@/views/ProductView.vue'
import ContactView from '@/views/ContactView.vue'
import AboutView from '@/views/AboutView.vue'
import LegalView from '@/views/LegalView.vue'
import NotFoundView from '@/views/NotFoundView.vue'
import LoginView from '@/views/Identity/LoginView.vue'
import ProfileView from '@/views/ProfileView.vue'
import OrdersView from '@/views/User/OrdersView.vue'
import RegisterView from '@/views/Identity/RegisterView.vue'
import CartView from '@/views/CartView.vue'
import AdminDashboardView from '@/views/Admin/AdminDashboardView.vue'
import ProductCreateUpdateView from '@/views/Admin/Product/ProductCreateUpdateView.vue'
import ProductListView from '@/views/Admin/Product/ProductListView.vue'
import AddressView from '@/views/User/AddressView.vue'
import AdminOrderListView from '@/views/Admin/Order/AdminOrderListView.vue'
import AdminOrderRefundsView from '@/views/Admin/OrderRefund/AdminOrderRefundsView.vue'
import OrderRefundsView from '@/views/User/OrderRefundsView.vue'
import CategoryListView from '@/views/Admin/Category/CategoryListView.vue'
import CategoryUpdateCreateView from '@/views/Admin/Category/CategoryUpdateCreateView.vue'
import EmailConfirmView from '@/views/Identity/EmailConfirmView.vue'
import ForgotPasswordRequestView from '@/views/Identity/ForgotPasswordRequestView.vue'
import ForgotPasswordConfirmView from '@/views/Identity/ForgotPasswordConfirmView.vue'
import PasswordChangeView from '@/views/Identity/PasswordChangeView.vue'
import LogoutView from '@/views/Identity/LogoutView.vue'
import SaveListView from '@/views/User/SaveListView.vue'
import SaveView from '@/views/User/SaveView.vue'
import MyQuestionsView from '@/views/User/MyQuestionsView.vue'
import AdminQuestionListView from '@/views/Admin/Question/AdminQuestionListView.vue'
import AdminContactMessagesView from '@/views/Admin/Contact/AdminContactMessagesView.vue'
import CouponListView from '@/views/Admin/Coupon/CouponListView.vue'
import ExhaustedCouponListView from '@/views/Admin/Coupon/ExhaustedCouponListView.vue'

class RouterNames {
  home = 'home'
  shop = 'shop'
  product = 'product'
  contact = 'contact'
  about = 'about'
  terms = 'terms'
  privacy = 'privacy'
  cookies = 'cookies'
  not_found = 'not_found'
  login = 'login'
  logout = 'logout'
  register = 'register'
  email_confirm = 'email_confirm'
  forgot_password_request = 'forgot_password_request'
  forgot_password_confirm = 'forgot_password_confirm'
  password_change = 'password_change'
  admin = 'admin'
  admin_dashboard = 'admin_dashboard'
  admin_product_create = 'admin_product_create'
  admin_product_update = 'admin_product_update'
  admin_product_list = 'admin_product_list'
  admin_order_list = 'admin_order_list'
  admin_order_refunds_list = 'admin_order_refunds_list'
  admin_question_list = 'admin_question_list'
  admin_contact_list = 'admin_contact_list'
  admin_coupon_list = 'admin_coupon_list'
  admin_coupon_exhausted_list = 'admin_coupon_exhausted_list'
  admin_category_list = 'admin_category_list'
  admin_category_create = 'admin_category_create'
  admin_category_update = 'admin_category_update'
  user = 'user'
  user_orders = 'user_orders'
  user_profile = 'user_profile'
  user_cart = 'user_cart'
  user_address = 'user_address'
  user_order_refunds = 'user_order_refunds'
  user_savelist = 'user_savelist'
  user_save = 'user_save'
  user_questions = 'user_questions'
}

const router_names = new RouterNames()

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  scrollBehavior() {
    return { top: 0 }
  },
  routes: [
    {
      path: '/',
      alias: ['/home'],
      name: router_names.home,
      component: HomeView
    },
    {
      path: '/Shop/:category(\\d+)?',
      name: router_names.shop,
      component: ShopView
    },
    {
      path: '/Product/:id',
      name: router_names.product,
      component: ProductView
    },
    {
      path: '/Contact',
      name: router_names.contact,
      component: ContactView
    },
    {
      path: '/About',
      name: router_names.about,
      component: AboutView
    },
    {
      path: '/Terms',
      name: router_names.terms,
      meta: { legalType: 'terms' },
      component: LegalView
    },
    {
      path: '/Privacy',
      name: router_names.privacy,
      meta: { legalType: 'privacy' },
      component: LegalView
    },
    {
      path: '/Cookies',
      name: router_names.cookies,
      meta: { legalType: 'cookies' },
      component: LegalView
    },
    {
      path: '/Login',
      name: router_names.login,
      component: LoginView
    },
    {
      path: '/Logout',
      name: router_names.logout,
      component: LogoutView
    },
    {
      path: '/Register',
      name: router_names.register,
      component: RegisterView
    },
    {
      path: '/EmailConfirm/:userId/:token',
      name: router_names.email_confirm,
      component: EmailConfirmView
    },
    {
      path: '/ForgotPassword',
      name: router_names.forgot_password_request,
      component: ForgotPasswordRequestView
    },
    {
      path: '/ForgotPasswordConfirm/:userId/:token',
      name: router_names.forgot_password_confirm,
      component: ForgotPasswordConfirmView
    },
    {
      path: '/PasswordChange',
      name: router_names.password_change,
      meta: { requiresAuth: true },
      component: PasswordChangeView
    },
    {
      path: '/Admin',
      name: router_names.admin,
      children: [
        {
          path: '',
          name: router_names.admin_dashboard,
          component: AdminDashboardView
        },
        {
          path: 'Product',
          redirect: { name: router_names.admin_product_list },
          children: [
            {
              path: 'Create',
              name: router_names.admin_product_create,
              meta: { method: RouterMethodEnum.Create },
              component: ProductCreateUpdateView
            },
            {
              path: 'Update/:id(\\d+)',
              name: router_names.admin_product_update,
              meta: { method: RouterMethodEnum.Update },
              component: ProductCreateUpdateView
            },
            {
              path: 'List',
              name: router_names.admin_product_list,
              component: ProductListView
            }
          ]
        },
        {
          path: 'Category',
          redirect: { name: router_names.admin_category_list },
          children: [
            {
              path: 'List/:id(\\d+)?',
              name: router_names.admin_category_list,
              component: CategoryListView
            },
            {
              path: 'Update/:id(\\d+)',
              name: router_names.admin_category_update,
              meta: { method: RouterMethodEnum.Update },
              component: CategoryUpdateCreateView
            },
            {
              path: 'Create',
              name: router_names.admin_category_create,
              meta: { method: RouterMethodEnum.Create },
              component: CategoryUpdateCreateView
            }
          ]
        },
        {
          path: 'Orders',
          redirect: { name: router_names.admin_order_list },
          children: [
            {
              path: 'List',
              name: router_names.admin_order_list,
              component: AdminOrderListView
            }
          ]
        },
        {
          path: 'OrderRefunds',
          redirect: { name: router_names.admin_order_refunds_list },
          children: [
            {
              path: 'List',
              name: router_names.admin_order_refunds_list,
              component: AdminOrderRefundsView
            }
          ]
        },
        {
          path: 'Questions',
          name: router_names.admin_question_list,
          component: AdminQuestionListView
        },
        {
          path: 'Messages',
          name: router_names.admin_contact_list,
          component: AdminContactMessagesView
        },
        {
          path: 'Coupons',
          name: router_names.admin_coupon_list,
          component: CouponListView
        },
        {
          path: 'Coupons/Exhausted',
          name: router_names.admin_coupon_exhausted_list,
          component: ExhaustedCouponListView
        }
      ]
    },
    {
      path: '/User',
      name: router_names.user,
      redirect: { name: router_names.user_profile },
      children: [
        {
          path: 'Cart',
          name: router_names.user_cart,
          component: CartView
        },
        {
          path: 'Profile',
          name: router_names.user_profile,
          meta: { requiresAuth: true },
          component: ProfileView
        },
        {
          path: 'Orders',
          name: router_names.user_orders,
          meta: { requiresAuth: true },
          component: OrdersView
        },
        {
          path: 'Address',
          name: router_names.user_address,
          meta: { requiresAuth: true },
          component: AddressView
        },
        {
          path: 'OrderRefunds',
          name: router_names.user_order_refunds,
          meta: { requiresAuth: true },
          component: OrderRefundsView
        },
        {
          path: 'SaveList',
          name: router_names.user_savelist,
          meta: { requiresAuth: true },
          component: SaveListView
        },
        {
          path: 'Save/:id(\\d+)',
          name: router_names.user_save,
          meta: { requiresAuth: true },
          component: SaveView
        },
        {
          path: 'Questions',
          name: router_names.user_questions,
          meta: { requiresAuth: true },
          component: MyQuestionsView
        }
      ]
    },
    {
      path: '/:pathMatch(.*)*',
      name: router_names.not_found,
      component: NotFoundView
    }
  ]
})

router.beforeEach((to) => {
  const loginStore = useLoginStore()
  if (to.meta.requiresAuth && !loginStore.isLogged) {
    return {
      name: router_names.login,
      query: { ReturnUrl: to.fullPath }
    }
  }
  return true
})

export { RouterMethodEnum, router, router_names }
export default router
