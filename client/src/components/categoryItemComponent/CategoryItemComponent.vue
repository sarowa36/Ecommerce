<script setup>
import { router_names } from "@/router";
import { CategoryItemValue } from ".";
import { FontAwesomeIcon } from "@fortawesome/vue-fontawesome";
defineProps({
    modelValue: CategoryItemValue
})
defineEmits(["deleteCategory"])
</script>
<template>
    <div class="theme_card mb-3">
        <div class="p-3 d-flex justify-content-between align-items-center flex-wrap gap-2">
            <div class="category_name fw-medium text_theme">{{ modelValue.name }}</div>
            <div class="category_buttons d-flex flex-wrap gap-2">
                <RouterLink class="btn btn-outline-primary btn-sm"
                    :to="{ name: router_names.admin_category_list, params: { id: modelValue.id } }">Subcategories ({{
                modelValue.childrens.length }})</RouterLink>
                <button type="button" class="btn btn-sortable btn-outline-secondary btn-sm" title="Reorder">
                    <FontAwesomeIcon icon="minimize" />
                </button>

                <RouterLink :to="{ name: router_names.admin_category_update, params: { id: modelValue.id } }"
                    class="btn btn-outline-primary btn-sm" title="Edit">
                    <FontAwesomeIcon icon="pen-to-square" />
                </RouterLink>

                <button type="button" class="btn btn-outline-danger btn-sm" title="Delete" @click="$emit('deleteCategory')">
                    <FontAwesomeIcon icon="trash" />
                </button>
            </div>
        </div>
    </div>
</template>
<style scoped>
.btn-sortable {
    cursor: move;
}
</style>