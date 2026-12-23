<script setup lang="ts">
import { ref } from 'vue'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { useToast } from 'vue-toastification'
import { contactService } from '@/services'
import { useUiStore } from '@/stores/uiStore'
import type { ApiErrorMap } from '@/types'

const toast = useToast()
const uiStore = useUiStore()

const form = ref({
  name: '',
  surname: '',
  phone: '',
  email: '',
  subject: '',
  message: ''
})
const errors = ref<ApiErrorMap>({})
const submitted = ref(false)

const submitForm = async () => {
  errors.value = {}
  const res = await contactService.send(form.value)
  if (res.isSuccess) {
    toast.success('Your message has been sent. We will get back to you soon!')
    submitted.value = true
    form.value = { name: '', surname: '', phone: '', email: '', subject: '', message: '' }
  } else {
    errors.value = res.data || {}
  }
}
</script>

<template>
  <div class="container mt-5 pt-1">
    <div class="row mt-3">
      <div class="col-md-4 p-3">
        <div class="contact_box">
          <FontAwesomeIcon icon="phone" />
          <div class="contact_box_content">
            <span>+90 532 532 53 32</span>
            <span>+90 532 532 53 32</span>
          </div>
        </div>
      </div>
      <div class="col-md-4 p-3">
        <div class="contact_box">
          <FontAwesomeIcon icon="envelope" />
          <div class="contact_box_content">
            <span>info@salsha.com</span>
          </div>
        </div>
      </div>
      <div class="col-md-4 p-3">
        <div class="contact_box">
          <FontAwesomeIcon icon="location-dot" />
          <div class="contact_box_content">
            <span>Kültür, Atatürk Cd., 35220 Konak/İzmir</span>
          </div>
        </div>
      </div>
    </div>
  </div>

  <div class="container-fluid mt-5">
    <div class="row">
      <div class="col-lg-6 p-0">
        <iframe
          class="contact_map"
          src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d50013.51144699162!2d27.087961476564416!3d38.42195913382603!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x14bbd8e2fece48eb%3A0xafa58b890c33632a!2zS29uYWsvxLB6bWly!5e0!3m2!1str!2str!4v1700420125649!5m2!1str!2str"
          allowfullscreen
          loading="lazy"
          referrerpolicy="no-referrer-when-downgrade"
        ></iframe>
      </div>
      <div class="col-lg-6 contact_form p-4 p-md-5 theme_bg_3">
        <form class="row" @submit.prevent="submitForm">
          <h3 class="col-12 mb-3 text-center text_theme">Contact Us</h3>

          <div v-if="submitted" class="col-12 mb-3">
            <div class="alert alert-success mb-0">
              Thank you for reaching out! Your message has been received.
            </div>
          </div>

          <div class="col-sm-6 form-group">
            <label class="form-label">Name</label>
            <input v-model="form.name" class="form-control" type="text" />
            <div v-if="errors.name" class="text-danger small mt-1">{{ errors.name }}</div>
          </div>
          <div class="col-sm-6 form-group">
            <label class="form-label">Surname</label>
            <input v-model="form.surname" class="form-control" type="text" />
            <div v-if="errors.surname" class="text-danger small mt-1">{{ errors.surname }}</div>
          </div>
          <div class="col-sm-6 form-group">
            <label class="form-label">Phone</label>
            <input v-model="form.phone" class="form-control" type="text" />
            <div v-if="errors.phone" class="text-danger small mt-1">{{ errors.phone }}</div>
          </div>
          <div class="col-sm-6 form-group">
            <label class="form-label">Email</label>
            <input v-model="form.email" class="form-control" type="email" />
            <div v-if="errors.email" class="text-danger small mt-1">{{ errors.email }}</div>
          </div>
          <div class="col-12 form-group">
            <label class="form-label">Subject</label>
            <input v-model="form.subject" class="form-control" type="text" />
            <div v-if="errors.subject" class="text-danger small mt-1">{{ errors.subject }}</div>
          </div>
          <div class="col-12 form-group">
            <label class="form-label">Message</label>
            <textarea v-model="form.message" class="form-control" rows="6"></textarea>
            <div v-if="errors.message" class="text-danger small mt-1">{{ errors.message }}</div>
          </div>
          <div class="col-12 mt-3 text-sm-end">
            <button type="submit" class="btn btn-primary px-5 contact_submit_btn" :disabled="uiStore.isLoading">Send</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<style scoped>
.contact_box {
  border: 1px solid var(--sixth-color);
  padding: 35px 15px;
  display: flex;
  flex-direction: column;
  gap: 15px;
  height: 100%;
  align-items: center;
}

.contact_box > svg {
  font-size: 35px;
  color: var(--first-color);
}

.contact_box_content {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
}

.contact_map {
  width: 100%;
  height: 100%;
  min-height: 400px;
  border: 0;
}

@media (max-width: 767.98px) {
  .contact_map {
    min-height: 260px;
  }

  .contact_box {
    padding: 20px 14px;
  }
}

@media (max-width: 575.98px) {
  .contact_submit_btn {
    width: 100%;
  }
}

.contact_form .form-label {
  margin-top: 0.5rem;
}

.contact_form .form-control:focus {
  border-color: var(--fourth-color);
  outline: 0;
  box-shadow: 0 0 3px 0.2rem color-mix(in srgb, var(--second-color) 50%, transparent);
}
</style>
