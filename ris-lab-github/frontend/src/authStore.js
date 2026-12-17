import { ref } from 'vue'
import { fetchCurrentUser, login as apiLogin, logout as apiLogout } from './api/tickets'

// Единое состояние аутентификации для всех экранов (ЛР11).
export const currentUser = ref(null)
export const authChecked = ref(false)

export const roleLabels = {
  HRSpecialist: 'Кадровый специалист',
  Planner: 'Ответственный за планирование',
  Manager: 'Руководитель',
}

export function isAuthenticated() {
  return Boolean(currentUser.value)
}

export function hasRole(role) {
  return currentUser.value?.role === role
}

export function initials(user) {
  if (!user?.fullName) return '?'
  return user.fullName
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((word) => word[0].toUpperCase())
    .join('')
}

// При загрузке приложения спрашиваем у backend, жива ли cookie-сессия.
export async function restoreSession() {
  try {
    currentUser.value = await fetchCurrentUser()
  } catch {
    // 401 или нет связи — гость; экраны, требующие входа, покажут ссылку
    // на /login.
    currentUser.value = null
  } finally {
    authChecked.value = true
  }
}

export async function signIn(loginName, password) {
  const user = await apiLogin(loginName, password)
  currentUser.value = user
  return user
}

export async function signOut() {
  try {
    await apiLogout()
  } finally {
    currentUser.value = null
  }
}
