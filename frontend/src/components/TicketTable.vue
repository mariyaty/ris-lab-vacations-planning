<script setup>
import { computed, onMounted, ref } from 'vue'
import { statusLabels } from '../ticketsStore'
import { currentUser } from '../authStore'
import { assignTicket, changeTicketStatus, getUsers } from '../api/tickets'
import { items as allItems, addItem } from '../ticketsStore'

const props = defineProps({
  items: { type: Array, required: true },
})

const search = ref('')
const notice = ref('')
const planners = ref([])
const plannersLoaded = ref(false)
const assigneeChoice = ref({})
const statusChoice = ref({})
const rowMessage = ref({})

const emit = defineEmits(['changed'])

const canAssign = computed(() => currentUser.value?.role === 'HRSpecialist')

function canChangeStatus(item) {
  return (
    currentUser.value?.role === 'Planner' &&
    item.assigneeUserId === currentUser.value.id
  )
}

async function ensurePlanners() {
  if (plannersLoaded.value) return
  try {
    const users = await getUsers()
    planners.value = users.filter((user) => user.role === 'Planner')
    plannersLoaded.value = true
  } catch (error) {
    rowMessage.value = { text: 'Не удалось загрузить список пользователей.', isError: true }
  }
}

onMounted(ensurePlanners)

// Имя исполнителя для колонки таблицы (назначить можно только Planner).
function assigneeName(item) {
  if (!item.assigneeUserId) return "—"
  const planner = planners.value.find((user) => user.id === item.assigneeUserId)
  return planner ? planner.fullName : `№${item.assigneeUserId}`
}

function setRowMessage(id, text, isError = false) {
  rowMessage.value = { id, text, isError }
}

async function onAssign(item) {
  const chosen = assigneeChoice.value[item.id]
  if (!chosen) {
    setRowMessage(item.id, 'Выберите ответственного из списка.', true)
    return
  }

  try {
    const updated = await assignTicket(item.id, chosen)
    addItem(updated)
    emit('changed')
    setRowMessage(item.id, `Назначен: пользователь №${updated.assigneeUserId}.`)
  } catch (error) {
    setRowMessage(item.id, error.status === 403
      ? 'Недостаточно прав (403).'
      : error.message, true)
  }
}

async function onStatus(item) {
  const chosen = statusChoice.value[item.id]
  if (!chosen) {
    setRowMessage(item.id, 'Выберите статус.', true)
    return
  }

  try {
    const updated = await changeTicketStatus(item.id, chosen)
    addItem(updated)
    emit('changed')
    setRowMessage(item.id, `Статус изменён на «${statusLabels[updated.status]}».`)
  } catch (error) {
    setRowMessage(item.id, error.status === 403
      ? 'Недостаточно прав (403): можно менять только назначенные вам заявки.'
      : error.status === 409
        ? 'Сначала назначьте ответственного (409).'
        : error.message, true)
  }
}

const filteredItems = computed(() => {
  const query = search.value.trim().toLowerCase()
  if (!query) return props.items
  return props.items.filter((item) =>
    [item.number, item.title, String(item.siteId), statusLabels[item.status]]
      .some((value) => value.toLowerCase().includes(query)),
  )
})

defineExpose({ ensurePlanners })
</script>

<template>
  <section class="panel">
    <div class="panel-heading">
      <div><h2>Все заявки</h2><p>Список заявок на планирование отпусков</p></div>
      <label class="search-box"><span>⌕</span><input v-model="search" type="search" placeholder="Поиск по заявкам…" aria-label="Поиск по заявкам" /></label>
    </div>
    <div class="table-wrap">
      <table>
        <thead><tr><th>НОМЕР</th><th>ТЕМА ЗАЯВКИ</th><th>УЧАСТОК</th><th>СТАТУС</th><th>ИСПОЛНИТЕЛЬ</th><th>ДЕЙСТВИЯ</th><th></th></tr></thead>
        <tbody>
          <tr v-for="item in filteredItems" :key="item.id">
            <td><span class="request-number">{{ item.number }}</span></td>
            <td><div class="request-title">{{ item.title }}</div><div class="request-description">{{ item.description }}</div></td>
            <td><span class="site-chip">Участок {{ item.siteId }}</span></td>
            <td><span class="status-pill" :class="`status-${item.status.toLowerCase()}`"><i></i>{{ statusLabels[item.status] }}</span></td>
            <td>{{ assigneeName(item) }}</td>
            <td>
              <!--
                Действия по матрице ролей (docs/role-matrix.md):
                HRSpecialist назначает, назначенный Planner меняет статус.
                Скрытая кнопка — только удобство; сервер всё равно проверяет
                права и отвечает 401/403.
              -->
              <div v-if="canAssign" class="row-actions">
                <select v-model="assigneeChoice[item.id]" class="mini-select" @click="ensurePlanners">
                  <option :value="null" disabled>Кого назначить…</option>
                  <option v-for="planner in planners" :key="planner.id" :value="planner.id">
                    {{ planner.fullName }} (№{{ planner.id }})
                  </option>
                </select>
                <button class="mini-button primary" type="button" @click="onAssign(item)">Назначить</button>
              </div>
              <div v-if="canChangeStatus(item)" class="row-actions">
                <select v-model="statusChoice[item.id]" class="mini-select">
                  <option :value="null" disabled>Новый статус…</option>
                  <option value="InProgress">В работу</option>
                  <option value="Closed">Закрыть</option>
                  <option value="Cancelled">Отменить</option>
                </select>
                <button class="mini-button primary" type="button" @click="onStatus(item)">Сменить статус</button>
              </div>
              <span v-if="!canAssign && !canChangeStatus(item)" class="row-actions-message">
                {{ currentUser ? 'Нет доступных действий для вашей роли.' : '' }}
              </span>
              <p v-if="rowMessage.id === item.id" class="row-actions-message" :class="{ 'notice-error': rowMessage.isError }">
                {{ rowMessage.text }}
              </p>
            </td>
            <td><button class="row-more" type="button" :aria-label="`Подробнее о заявке ${item.number}`" @click="notice = `${item.number}: ${item.description}`">···</button></td>
          </tr>
          <tr v-if="filteredItems.length === 0"><td colspan="7" class="empty-state">Заявки не найдены. Попробуйте изменить запрос.</td></tr>
        </tbody>
      </table>
    </div>
    <div class="table-footer"><span>Показано {{ filteredItems.length }} из {{ props.items.length }} заявок</span><span class="demo-label"><i></i> PostgreSQL через API</span></div>
    <p v-if="notice" class="notice table-notice" role="status">{{ notice }}</p>
  </section>
</template>
