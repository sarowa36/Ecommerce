<script setup>
import { FontAwesomeIcon } from "@fortawesome/vue-fontawesome";
import { OrderValue, OrderLayout,OrderStatus } from ".";
import { VDialog, VCard, VBtn, VCardText, VCardActions, VSpacer } from "vuetify/components";
import { useUiStore } from "@/stores/uiStore";
import axios from "axios";
import TextBox from "../TextBox.vue";

const uiStore = useUiStore();
defineProps({
    modelValue: {
        type: OrderValue,
        req: true
    }
})
</script>
<template>
    <OrderLayout v-model="value">
        <template #actionButtons v-if="value.orderStatus == OrderStatus.WaitingApprove">
            <button type="button" class="btn btn-primary btn-sm" @click="acceptOrder" :disabled="uiStore.isLoading">
                <FontAwesomeIcon icon="check" class="me-1" /> Accept
            </button>
            <button type="button" class="btn btn-outline-danger btn-sm" @click="ignoreOrder" :disabled="uiStore.isLoading">
                <FontAwesomeIcon icon="ban" class="me-1" /> Ignore
            </button>
        </template>
        <template #actionButtons v-else-if="value.orderStatus == OrderStatus.ApprovedAndPreparing">
            <TextBox placeholder="Enter Cargo Code" v-model="cargoCode" :errorMessage="errors.cargoCode" />
            <button type="button" class="btn btn-primary btn-sm" @click="sendToCargo" :disabled="uiStore.isLoading">
                <FontAwesomeIcon icon="truck" class="me-1" /> Send to Cargo
            </button>
            <button type="button" class="btn btn-outline-danger btn-sm" @click="ignoreOrder" :disabled="uiStore.isLoading">
                <FontAwesomeIcon icon="ban" class="me-1" /> Cancel
            </button>
        </template>
        <template #actionButtons v-else-if="value.orderStatus == OrderStatus.OnCargo">
            <button type="button" class="btn btn-primary btn-sm" @click="deliverOrder" :disabled="uiStore.isLoading">
                <FontAwesomeIcon icon="check" class="me-1" /> Set Delivered
            </button>
            <button type="button" class="btn btn-outline-danger btn-sm" @click="ignoreOrder" :disabled="uiStore.isLoading">
                <FontAwesomeIcon icon="ban" class="me-1" /> Cancel
            </button>
        </template>
    </OrderLayout>

    <v-dialog :modelValue="showRefundDialog" max-width="500" width="95%" @update:modelValue="(val) => showRefundDialog = val">
        <v-card title="Refund">
            <v-card-text>
                Are you sure for Refund?
            </v-card-text>

            <v-card-actions>
                <v-spacer></v-spacer>

                <v-btn text="Cancel" @click="() => showRefundDialog = false"></v-btn>
                <v-btn text="Refund" color="error" @click="refundOrder"></v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
    <v-dialog :modelValue="showCancelDialog" max-width="500" width="95%" @update:modelValue="(val) => showCancelDialog = val">
        <v-card title="Cancel">
            <v-card-text>
                Are you sure for Cancel?
            </v-card-text>
            <v-card-actions>
                <v-spacer></v-spacer>
                <v-btn text="Cancel" @click="() => showCancelDialog = false"></v-btn>
                <v-btn text="Yes" color="error" @click="cancelOrder"></v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>
<script>
export default {
    data() {
        return {
            show: false,
            cargoCode: "",
            errors: {},
            showRefundDialog: false,
            showCancelDialog: false
        }
    },
    methods: {
        toggleOrder() {
            this.show = !this.show;
        },
        async acceptOrder() {
            var response = await axios.postForm("Admin/Order/Accept", { id: this.value.id })
            if (response.isSuccess) {
                this.value = new OrderValue(response.data);
            }
            else {
                this.errors = response.data;
            }
        },
        async ignoreOrder() {
            var response = await axios.postForm("Admin/Order/Ignore", { id: this.value.id })
            if (response.isSuccess) {
                this.value = new OrderValue(response.data);
            }
            else {
                this.errors = response.data;
            }
        },
        async sendToCargo() {
            var response = await axios.postForm("Admin/Order/SendToCargo", { id: this.value.id, cargoCode: this.cargoCode })
            if (response.isSuccess) {
                this.value = new OrderValue(response.data);
            }
            else {
                this.errors = response.data;
            }
        },
        async deliverOrder() {
            var response = await axios.postForm("Admin/Order/Delivered", { id: this.value.id })
            if (response.isSuccess) {
                this.value = new OrderValue(response.data);
            }
            else {
                this.errors = response.data;
            }
        },
    },
    computed: {
        value: {
            get() {
                return this.modelValue;
            },
            set(val) {
                this.$emit("update:modelValue", val);
            }
        }
    }
}
</script>
<style scoped>
@media (max-width:992px) {
    .btn {
        width: 100%;
    }
}
</style>