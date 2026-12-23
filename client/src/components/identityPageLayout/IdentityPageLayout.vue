<script setup lang="ts">
    import {VProgressCircular} from "vuetify/components"
    import type { ImgHTMLAttributes } from "vue";
    defineProps({
        img:String
        
    })
    
    
</script>
<template>
    <div class="container my-4 my-md-5 py-1">
        <div class="row my-2 my-md-5 justify-content-center mx-0 mx-sm-auto">
            <div class="col-lg-6 p-0 identity_image_section">
                <img :src="img" alt="">
            </div>
            <div class="col-lg-6 p-0 theme_bg_3 position-relative overflow-hidden rounded">
                <img class="identity_form_mobile_background" :src="img" alt="">
                
                <div class="row identity_form_inner h-100 mx-0 p-3 p-sm-4 justify-content-center align-content-center gap-3 gap-sm-4">
                    <slot></slot>
                </div>
            </div>
        </div>
    </div>
</template>
<style scoped>
.identity_form_mobile_background {
    display: none;
}

.identity_image_section>img {
    height: 100%;
    width: 100%;
    object-fit: cover;
}

@media (max-width:992px) {
    .identity_form_mobile_background {
        display: block;
        position: absolute;
        inset: 0;
        filter: blur(2px);
        height: 100%;
        width: 100%;
        object-fit: cover;
        opacity: 0.35;
    }

    .identity_image_section {
        display: none;
    }

    .identity_form_inner {
        background-color: rgba(255, 255, 255, 0.72);
        height: 100%;
        position: relative;
    }

}
</style>