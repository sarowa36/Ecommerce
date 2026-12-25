<script setup lang="ts">
import { computed, ref } from 'vue'
import { Guid } from 'guid-typescript'

const props = withDefaults(
  defineProps<{
    placeholder?: string
    modelValue?: string | number | null
    id?: string | null
    errorMessage?: string
    type?: string
  }>(),
  {
    placeholder: '',
    modelValue: '',
    id: null,
    errorMessage: '',
    type: 'text'
  }
)

const emit = defineEmits<{
  'update:modelValue': [value: string]
  pressEnter: []
}>()

const generatedId = ref(Guid.create().toString())
const inputId = computed(() => props.id || generatedId.value)

const stringValue = computed(() =>
  props.modelValue === null || props.modelValue === undefined || Number.isNaN(props.modelValue)
    ? ''
    : String(props.modelValue)
)

const hasValue = computed(() => stringValue.value.length > 0)

const onInput = (e: Event) => {
  const target = e.target as HTMLInputElement
  let next = target.value
  if (props.type === 'number') {
    next = next.replace(/[^0-9.]/g, '')
    const firstDot = next.indexOf('.')
    if (firstDot !== -1) {
      next = next.slice(0, firstDot + 1) + next.slice(firstDot + 1).replace(/\./g, '')
    }
    if (target.value !== next) {
      target.value = next
    }
  }
  emit('update:modelValue', next)
}

const onKeydown = (e: KeyboardEvent) => {
  if (e.key === 'Enter') {
    emit('pressEnter')
  }
}
</script>

<template>
  <div class="form_group">
    <span :class="{ active: Boolean(errorMessage) }" class="text-danger small">
      {{ errorMessage || '\u00A0' }}
    </span>
    <input
      :id="inputId"
      :type="type === 'number' ? 'text' : type"
      :inputmode="type === 'number' ? 'decimal' : undefined"
      :class="['myinput', { with_value: hasValue }]"
      :placeholder="placeholder"
      :value="stringValue"
      @input="onInput"
      @keydown="onKeydown"
    />
    <label :for="inputId" class="input_label text_theme">{{ placeholder }}</label>
  </div>
</template>

<style scoped>
.input_label {
  width: fit-content;
  transform: translateY(100%);
  transform-origin: left;
  cursor: text;
  transition: 0.3s;
  z-index: 50;
}

.myinput:focus,
.myinput.with_value {
  border-bottom-color: var(--second-color);
}

.myinput:focus + .input_label,
.input_label::selection,
.myinput.with_value + .input_label {
  transform: scale(85%);
}

.myinput {
  background-color: transparent;
  border: 0 var(--first-color) solid;
  border-bottom: 1px solid var(--first-color);
  color: var(--first-color);
  outline: none;
  transition: 0.3s;
  z-index: 100;
}

.form_group {
  display: flex;
  flex-direction: column-reverse;
}

.form_group > span {
  white-space: pre-line;
  opacity: 0;
}

.form_group > span.active {
  opacity: 1;
}

input.myinput::placeholder,
textarea.myinput::placeholder {
  color: transparent;
}

input.myinput:focus,
input.myinput:focus-visible {
  outline: none;
}
</style>
