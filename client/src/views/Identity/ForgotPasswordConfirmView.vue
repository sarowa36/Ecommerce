<script setup>
    import { IdentityPageLayout } from '@/components/identityPageLayout';
    import { useUiStore } from '@/stores/uiStore';
    import { VProgressCircular } from 'vuetify/components';
    import axios from 'axios';
    import TextBox from '@/components/TextBox.vue';
    import { useToast } from 'vue-toastification';

    const uiStore = useUiStore();
</script>
<template>
    <IdentityPageLayout img="/registerimage.svg">
        <div class="h4 font_roboto_mono text-center text_theme">Reset Password</div>
        <span class="col-12 text-danger white-space-pre-line text-center">{{ errors.modelOnly }}</span>
        <div class="col-md-7">
            <TextBox type="password" v-model="newPassword" placeholder="New Password" :error-message="errors.newPassword" />
        </div>
        <div class="col-md-7">
            <TextBox type="password" v-model="newPasswordConfirm" placeholder="Confirm New Password" :error-message="errors.newPasswordConfirm" />
        </div>
        <div class="col-md-7 p-2">
            <button type="button" class="btn btn-outline-primary p-3 w-100" @click="sendRequest" :disabled="uiStore.isLoading">
                <template v-if="uiStore.isLoading">
                    <VProgressCircular indeterminate size="22" />
                </template>
                <template v-else>Reset Password</template></button>
        </div>
    </IdentityPageLayout>
</template>
<script>
    export default {
        data() {
            return {
                newPassword: "",
                newPasswordConfirm: "",
                errors: {},
                toast: useToast(),
            }
        },
        methods: {
            async sendRequest() {
                this.errors = {};
                var response = await axios.postForm("Identity/ForgotPasswordConfirm", {
                    newPassword: this.newPassword,
                    newPasswordConfirm: this.newPasswordConfirm,
                    token: this.$route.params.token,
                    userId: this.$route.params.userId
                });
                if (response.isSuccess)
                    this.toast.success("Password reset successfully. You can now sign in with your new password.");
                else
                    this.errors = response.data;
            }
        }
    }
</script>