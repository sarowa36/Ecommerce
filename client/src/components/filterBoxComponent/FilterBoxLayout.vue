<template>
  <div class="filter_box_card">
    <slot></slot>
  </div>
</template>

<style scoped>
.filter_box_card {
  background-color: var(--white-color);
  border: 1px solid color-mix(in srgb, var(--first-color) 22%, transparent);
  border-radius: var(--bs-border-radius);
  padding: 16px;
  margin-bottom: 14px;
}
</style>
