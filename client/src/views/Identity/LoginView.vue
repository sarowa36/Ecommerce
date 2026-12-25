<script setup>
    import { RouterLink } from 'vue-router';
    import TextBox from '@/components/TextBox.vue';
    import { useLoginStore } from '@/stores/LoginStore';
    import { useCartStore } from "@/stores/CartStore"
    import { useUiStore } from '@/stores/uiStore';
    import axios from "axios"
    import { router, router_names } from '@/router';
    import { IdentityPageLayout } from "@/components/identityPageLayout"
    import { VProgressCircular } from 'vuetify/components';

    const uiStore = useUiStore();
</script>
<template>
    <identity-page-layout img="/LoginImage.svg">
        <form class="row justify-content-center w-100 g-3 m-0" @submit.prevent="sendRequest">
            <h4 class="col-12 text-center font_roboto_mono text_theme">Login</h4>
            <span v-if="errors.modelOnly" class="col-12 text-danger white-space-pre-line text-center">{{ errors.modelOnly }}</span>
            <div class="col-md-7 form-group">
                <TextBox placeholder="Email" v-model="model.email" :errorMessage="errors.email" />
            </div>
            <div class="col-md-7 form-group">
                <TextBox placeholder="Password" type="password" v-model="model.password" :errorMessage="errors.password" />
            </div>
            <div class="col-md-7 form-group d-flex gap-2">
                <button type="submit" class="btn btn-outline-primary w-50 p-3" :disabled="uiStore.isLoading">
                    <template v-if="uiStore.isLoading">
                        <VProgressCircular indeterminate size="22" />
                    </template>
                    <template v-else>Sign In</template></button>
                <RouterLink :to="{ name: router_names.register }" class="btn btn-outline-primary w-50 p-3">Register</RouterLink>
            </div>
            <div class="col-md-7 text-center">
                <RouterLink :to="{name:router_names.forgot_password_request}" class="fs-5 font_roboto_mono text_theme">Forgot Password?</RouterLink>
            </div>
        </form>
    </identity-page-layout>
</template>
<script>
    export default {
        data() {
            return {
                model: {
                    email: "",
                    password: ""
                },
                errors: {},
                cartStore: useCartStore(),
                loginStore: useLoginStore()
            };
        },
        methods: {
            async sendRequest() {
                var response = (await axios.postForm("Identity/Login", this.model));
                this.errors = {};
                if (response.isSuccess) {
                    await this.loginStore.loadUser();
                    await this.cartStore.loadCart();
                    const returnUrl = this.$route.query.ReturnUrl;
                    if (
                        typeof returnUrl === "string"
                        && returnUrl.startsWith("/")
                        && !returnUrl.startsWith("//")
                        && !returnUrl.toLowerCase().startsWith("/logout")
                        && !returnUrl.toLowerCase().startsWith("/login")
                    )
                        router.push(returnUrl);
                    else
                        router.push("/")
                }
                else
                    this.errors = response.data;
            }
        }
    }
</script>