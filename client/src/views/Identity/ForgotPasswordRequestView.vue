<script setup>
    import { IdentityPageLayout } from '@/components/identityPageLayout';
    import { useUiStore } from '@/stores/uiStore';
    import { VProgressCircular } from 'vuetify/components';
    import axios from 'axios';
    import TextBox from '@/components/TextBox.vue';

    const uiStore = useUiStore();
</script>
<template>
    <IdentityPageLayout img="/registerimage.svg">
        <form class="row justify-content-center w-100 g-3 m-0" @submit.prevent="sendRequest">
            <div class="h4 font_roboto_mono text-center text_theme">Forgot Password</div>
            <span v-if="errors.modelOnly" class="col-12 text-danger white-space-pre-line text-center">{{ errors.modelOnly }}</span>
            <div class="col-md-7 form-group">
                <TextBox v-model="email" placeholder="Enter your email address" :error-message="errors.email" />
            </div>
            <div class="col-md-7 p-2">
                <button type="submit" class="btn btn-outline-primary p-3 w-100" :disabled="uiStore.isLoading">
                    <template v-if="uiStore.isLoading">
                        <VProgressCircular indeterminate size="22" />
                    </template>
                    <template v-else>Send Reset Link</template></button>
            </div>
        </form>
    </IdentityPageLayout>
</template>
<script>
import { useToast } from 'vue-toastification';
    export default {
        data() {
            return {
                isSuccess: false,
                email: "",
                toast:useToast(),
                errors:{},
            }
        },
        methods:{
            async sendRequest(){
              this.errors = {};
              var response= await axios.postForm("Identity/ForgotPasswordRequest",{email:this.email});
              if (response.isSuccess)
                    this.toast.success("If an account exists for that email address, a password reset link has been sent.");
                else
                    this.errors = response.data;
            }
        }
    }
</script>