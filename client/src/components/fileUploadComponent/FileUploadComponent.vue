<script setup>
import draggable from 'vuedraggable'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import VueEasyLightbox from 'vue-easy-lightbox'
import { FileUploadValue, FileUploadValueArray, ListedFileComponent } from './'

defineProps({
  modelValue: {
    type: Array,
    default: () => new FileUploadValueArray()
  }
})
defineEmits(['update:modelValue'])
</script>

<template>
  <div class="row g-3">
    <div :class="[value.length < 1 ? 'align-items-center d-flex justify-content-center' : '', 'col-md-7']">
      <draggable v-if="value.length > 0" v-model="value" handle=".file_move" item-key="id" class="w-100">
        <template #item="{ index }">
          <ListedFileComponent v-model="value[index]" @remove="remove(index)" @showLightbox="showLightbox" />
        </template>
      </draggable>
      <div v-else class="text-muted py-4 text-center w-100 theme_border">No images selected yet</div>
    </div>
    <div class="col-md-5">
      <div class="file_drop p-4 text-center" @drop="logitems" @dragend="prevent" @dragleave="prevent" @dragover="prevent">
        <FontAwesomeIcon icon="cloud-arrow-up" class="text_theme" />
        <h5 class="m-0 theme_heading">Drag & Drop</h5>
        <span class="small">
          or
          <span class="text_theme fw-semibold cursor_pointer text-decoration-underline" @click="$refs.file_temp_input.click()">
            browse
          </span>
          your images
        </span>
        <input
          ref="file_temp_input"
          class="d-none"
          type="file"
          accept=".jpg,.jpeg,.png,.webp,image/jpeg,image/png,image/webp"
          multiple
          @change="fileInputChange"
        />
      </div>
    </div>
  </div>
  <vue-easy-lightbox :visible="lightboxToggler" :imgs="link" @hide="lightboxToggler = false" />
</template>

<script>
export default {
  data() {
    return {
      link: '',
      lightboxToggler: false
    }
  },
  computed: {
    value: {
      get() {
        return this.modelValue
      },
      set(val) {
        const ary = new FileUploadValueArray()
        val.forEach((x) => ary.push(x))
        this.$emit('update:modelValue', ary)
      }
    }
  },
  methods: {
    appendFiles(fileList) {
      const ary = new FileUploadValueArray()
      this.modelValue.forEach((x) => ary.push(x))
      Array.from(fileList || []).forEach((f) => ary.push(new FileUploadValue({ file: f })))
      this.$emit('update:modelValue', ary)
    },
    logitems(e) {
      e.preventDefault()
      e.stopPropagation()
      this.appendFiles(e.dataTransfer?.files)
      return false
    },
    fileInputChange() {
      const input = this.$refs.file_temp_input
      this.appendFiles(input?.files)
      if (input) input.value = ''
    },
    remove(index) {
      this.value = this.modelValue.filter((_, i) => i !== index)
    },
    showLightbox(item) {
      if (!item.link && item.file) {
        const fileReader = new FileReader()
        fileReader.onloadend = () => {
          if (typeof fileReader.result === 'string') {
            item.link = fileReader.result
            this.link = fileReader.result
            this.lightboxToggler = true
          }
        }
        fileReader.readAsDataURL(item.file)
      } else if (item.link) {
        this.link = item.link
        this.lightboxToggler = true
      }
    },
    prevent(e) {
      e.preventDefault()
      e.stopPropagation()
    }
  }
}
</script>

<style>
.file_drop {
  width: 100%;
  min-height: 180px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  border: 1px dashed var(--first-color);
  border-radius: var(--bs-border-radius);
  gap: 10px;
  background-color: var(--fifth-color);
}

.file_drop > svg {
  width: 100%;
  height: 44px;
}
</style>
