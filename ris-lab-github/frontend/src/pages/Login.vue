<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { signIn, signOut, currentUser, roleLabels } from '../authStore'

const router = useRouter()
const login = ref('')
const password = ref('')
const notice = ref('')
const isError = ref(false)
const isSubmitting = ref(false)

function exitAccount() {
  signOut().then(() => {
    notice.value = 'Вы вышли из системы.'
    isError.value = false
  })
}

async function onSignIn() {
  if (isSubmitting.value) return
  if (!login.value.trim() || !password.value) {
    notice.value = 'Заполните логин и пароль.'
    isError.value = true
    return
  }

  isSubmitting.value = true
  notice.value = ''
  try {
    // Реальный вход (ЛР11): backend проверяет BCrypt-хэш и выдаёт cookie.
    const user = await signIn(login.value.trim(), password.value)
    notice.value = `Вход выполнен: ${user.fullName} (${roleLabels[user.role] || user.role}).`
    isError.value = false
    setTimeout(() => router.push('/'), 700)
  } catch (error) {
    if (error.status === 401) {
      notice.value = 'Неверный логин или пароль.'
    } else {
      notice.value = 'Сервер входа недоступен. Запустите backend на порту 5000.'
    }
    isError.value = true
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section class="page-content login-page">
    <div class="login-card panel">
      <div class="login-brand"><span class="brand-mark"><span></span><span></span><span></span></span></div>
      <div class="eyebrow">РАБОЧЕЕ ПРОСТРАНСТВО</div>
      <h1>С возвращением</h1>
      <p class="page-subtitle">Войдите, чтобы продолжить работу с заявками.</p>

      <template v-if="currentUser">
        <p class="page-subtitle">
          Вы уже вошли как <strong>{{ currentUser.fullName }}</strong>
          ({{ roleLabels[currentUser.role] || currentUser.role }}).
        </p>
        <button class="secondary-button" type="button" @click="router.push('/')">К заявкам →</button>
        <button class="back-link" type="button" @click="exitAccount">Выйти из системы</button>
      </template>

      <form v-else class="request-form" @submit.prevent="onSignIn">
        <div class="field-group">
          <label for="login">Логин <span>*</span></label>
          <input id="login" v-model="login" name="login" autocomplete="username" placeholder="Например, hr.ivanova" required autofocus />
        </div>
        <div class="field-group">
          <label for="password">Пароль <span>*</span></label>
          <input id="password" v-model="password" name="password" type="password" autocomplete="current-password" placeholder="Учебный пароль" required />
        </div>
        <button class="primary-button full-width" type="submit" :disabled="isSubmitting">
          <span>{{ isSubmitting ? 'Проверяем…' : 'Войти в систему' }}</span><span>→</span>
        </button>
        <p v-if="notice" class="notice" :class="{ 'notice-error': isError }" role="status">{{ notice }}</p>
      </form>

      <p class="login-disclaimer">Учебные учётные записи: hr.ivanova, planner.petrov, manager.sidorova — пароль Passw0rd! (только учебный контур).</p>
    </div>
  </section>
</template>
