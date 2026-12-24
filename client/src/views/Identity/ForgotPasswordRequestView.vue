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
        <div class="h4 font_roboto_mono text-center text_theme">Forgot Password</div>
        <span class="col-12 text-danger white-space-pre-line text-center">{{ errors.modelOnly }}</span>
        <div class="col-md-7 form-group">
            <TextBox v-model="email" placeholder="Enter your email address" :error-message="errors.email" />
        </div>
        <div class="col-md-7 p-2">
            <button type="button" class="btn btn-outline-primary p-3 w-100" @click="sendRequest" :disabled="uiStore.isLoading">
                <template v-if="uiStore.isLoading">
                    <VProgressCircular indeterminate size="22" />
                </template>
                <template v-else>Send Reset Link</template></button>
        </div>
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
                    this.toast.success("Please check your email and click the password reset link.");
                else
                    this.errors = response.data;
            }
        }
    }
</script>