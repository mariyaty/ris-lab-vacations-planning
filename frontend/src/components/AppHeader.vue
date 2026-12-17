<script setup>
import { useRoute, useRouter } from 'vue-router'
import { items } from '../ticketsStore'
import { currentUser, roleLabels, initials, signOut } from '../authStore'

const route = useRoute()
const router = useRouter()

async function onSignOut() {
  await signOut()
  router.push('/login')
}
</script>

<template>
  <aside class="sidebar">
    <RouterLink class="brand" to="/" aria-label="На главную">
      <span class="brand-mark"><span></span><span></span><span></span></span>
      <span class="brand-copy"><strong>ПланГрафик</strong><small>Система управления</small></span>
    </RouterLink>

    <div class="workspace-label">РАБОЧЕЕ ПРОСТРАНСТВО</div>
    <nav class="navigation" aria-label="Главная навигация">
      <RouterLink class="nav-item" :class="{ active: route.path === '/' }" to="/">
        <span class="nav-icon">▤</span><span>Заявки</span><span class="nav-count">{{ items.length }}</span>
      </RouterLink>
      <RouterLink v-if="currentUser?.role === 'HRSpecialist'" class="nav-item" :class="{ active: route.path === '/new' }" to="/new">
        <span class="nav-icon plus-icon">＋</span><span>Создать заявку</span>
      </RouterLink>
    </nav>

    <div class="sidebar-bottom">
      <div class="help-card">
        <div class="help-icon">?</div>
        <strong>Нужна помощь?</strong>
        <p>Рабочее пространство для планирования отпусков.</p>
      </div>
      <RouterLink v-if="!currentUser" class="profile-button" to="/login">
        <span class="avatar">?</span>
        <span class="profile-copy"><strong>Гость</strong><small>Войдите в систему</small></span>
        <span class="profile-more">···</span>
      </RouterLink>
      <div v-else class="profile-button">
        <span class="avatar">{{ initials(currentUser) }}</span>
        <span class="profile-copy"><strong>{{ currentUser.fullName }}</strong><small>{{ roleLabels[currentUser.role] || currentUser.role }}</small></span>
        <button class="profile-more" type="button" aria-label="Выйти" @click="onSignOut">⏻</button>
      </div>
    </div>
  </aside>
</template>
