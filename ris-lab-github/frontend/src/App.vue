<script setup>
import AppHeader from './components/AppHeader.vue'
import { currentUser, roleLabels, initials } from './authStore'
</script>

<template>
  <div class="app-shell">
    <AppHeader />
    <main class="main-content">
      <header class="topbar">
        <div class="breadcrumbs">
          <span>Рабочее пространство</span><span class="crumb-separator">/</span>
          <strong>{{ $route.meta.title || ({ '/': 'Заявки', '/new': 'Создание заявки', '/login': 'Вход в систему' }[$route.path] || 'Заявки') }}</strong>
        </div>
        <div class="topbar-right">
          <span v-if="currentUser" class="environment"><i></i> {{ roleLabels[currentUser.role] || currentUser.role }}</span>
          <span v-else class="environment"><i></i> Гость</span>
          <RouterLink v-if="currentUser" class="top-avatar" to="/login" aria-label="Профиль">{{ initials(currentUser) }}</RouterLink>
          <RouterLink v-else class="top-avatar" to="/login" aria-label="Открыть вход">→</RouterLink>
        </div>
      </header>

      <RouterView />

      <footer class="page-footer">
        <span>ПланГрафик · Учебный проект</span>
        <span>Лабораторные работы 11–13 · Vue 3 + ASP.NET Core</span>
      </footer>
    </main>
  </div>
</template>
