<script setup>
    import DashboardLayout from '@/components/dashboard/DashboardLayout.vue';
    import TextBox from '@/components/TextBox.vue';
    import { useUiStore } from '@/stores/uiStore';
    import { VProgressCircular } from 'vuetify/components';
    import axios from 'axios';
    import { useToast } from 'vue-toastification';

    const uiStore = useUiStore();
</script>
<template>
    <DashboardLayout>
        <div class="ps-lg-3 pt-4">
            <h2 class="theme_heading mb-1">Change Password</h2>
            <p class="text-muted mb-4">Update your account password to keep your account secure.</p>
            <div class="theme_card p-4">
                <div class="row justify-content-center g-3">
                    <span v-if="errors.modelOnly" class="col-12 text-danger white-space-pre-line text-center">{{ errors.modelOnly }}</span>
                    <TextBox class="col-md-8" type="password" v-model="formValues.oldPassword" :errorMessage="errors.oldPassword"
                        placeholder="Current Password"></TextBox>
                    <TextBox class="col-md-8" type="password" v-model="formValues.newPassword" :errorMessage="errors.newPassword"
                        placeholder="New Password"></TextBox>
                    <TextBox class="col-md-8" type="password" v-model="formValues.newPasswordConfirm" :errorMessage="errors.newPasswordConfirm"
                        placeholder="Confirm New Password"></TextBox>
                    <div class="col-md-8 pt-2">
                        <button type="button" class="btn btn-primary py-3 w-100" @click="sendRequest" :disabled="uiStore.isLoading">
                            <template v-if="uiStore.isLoading">
                                <VProgressCircular indeterminate size="22" />
                            </template>
                            <template v-else>Update Password</template>
                        </button>
                    </div>
                </div>
            </div>
        </div>
    </DashboardLayout>
</template>
<script>

    export default {
        data() {
            return {
                formValues: {
                    oldPassword: "",
                    newPassword: "",
                    newPasswordConfirm: "",
                },
                errors: {},
                toast: useToast()
            }
        },
        methods: {
            async sendRequest() {
                this.errors = {};
                var response = await axios.postForm("Identity/PasswordChange", this.formValues);
                if (response.isSuccess) {
                    this.toast.success("Password updated successfully. Please sign in again.");
                    this.formValues = { oldPassword: "", newPassword: "", newPasswordConfirm: "" };
                }
                else {
                    this.errors = response.data;
                }
            }
        }
    }
</script>