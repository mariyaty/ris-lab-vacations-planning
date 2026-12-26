// API-клиент проекта. Адрес backend и режим mock задаются через
// переменные окружения Vite (см. .env.example):
//   VITE_API_BASE_URL=http://localhost:5000
//   VITE_USE_MOCK=false
// Mock включается только явно: VITE_USE_MOCK=true (учебный режим ЛР6).
import { mockCreateTicket, mockGetTickets } from './mockTickets'

const baseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000'
const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'

// Cookie-аутентификация (ЛР11): браузер обязан отправлять vp_session.
const CREDENTIALS = 'include'

async function readResponse(response) {
  let data = {}
  try {
    data = await response.json()
  } catch {
    data = {}
  }

  if (!response.ok) {
    const error = new Error(data.title || data.message || `Ошибка HTTP ${response.status}`)
    error.status = response.status
    throw error
  }

  return data
}

function unwrapMockResponse(response) {
  if (!response.ok) {
    const error = new Error(response.data?.message || `Ошибка HTTP ${response.status}`)
    error.status = response.status
    throw error
  }
  return response.data
}

// Аутентификация (ЛР11).

export async function login(loginName, password) {
  if (USE_MOCK) {
    // Учебный вход в mock-режиме: пропускает любые непустые данные.
    return {
      id: 1,
      login: loginName,
      fullName: loginName,
      role: 'HRSpecialist',
    }
  }

  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    credentials: CREDENTIALS,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ login: loginName, password }),
  })
  return readResponse(response)
}

export async function logout() {
  if (USE_MOCK) return

  await fetch(`${baseUrl}/api/auth/logout`, {
    method: 'POST',
    credentials: CREDENTIALS,
  })
}

export async function fetchCurrentUser() {
  if (USE_MOCK) return null

  const response = await fetch(`${baseUrl}/api/auth/me`, {
    credentials: CREDENTIALS,
  })
  return readResponse(response)
}

// Заявки.

export async function getTickets() {
  if (USE_MOCK) {
    return unwrapMockResponse(await mockGetTickets())
  }

  const response = await fetch(`${baseUrl}/api/vacation-requests`, {
    credentials: CREDENTIALS,
  })
  return readResponse(response)
}

export async function getTicket(id) {
  if (USE_MOCK) {
    const tickets = unwrapMockResponse(await mockGetTickets())
    return tickets.find((ticket) => ticket.id === Number(id)) || null
  }

  const response = await fetch(`${baseUrl}/api/vacation-requests/${id}`, {
    credentials: CREDENTIALS,
  })
  return readResponse(response)
}

export async function createTicket(body) {
  if (USE_MOCK) {
    return unwrapMockResponse(await mockCreateTicket(body))
  }

  const response = await fetch(`${baseUrl}/api/vacation-requests`, {
    method: 'POST',
    credentials: CREDENTIALS,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
  return readResponse(response)
}

export async function assignTicket(id, assigneeUserId) {
  if (USE_MOCK) {
    throw new Error('Назначение доступно только при работающем backend (USE_MOCK=false).')
  }

  const response = await fetch(`${baseUrl}/api/vacation-requests/${id}/assignee`, {
    method: 'PATCH',
    credentials: CREDENTIALS,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ assigneeUserId }),
  })
  return readResponse(response)
}

export async function changeTicketStatus(id, status) {
  if (USE_MOCK) {
    throw new Error('Смена статуса доступна только при работающем backend (USE_MOCK=false).')
  }

  const response = await fetch(`${baseUrl}/api/vacation-requests/${id}/status`, {
    method: 'PATCH',
    credentials: CREDENTIALS,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ status }),
  })
  return readResponse(response)
}

// Пользователи: список для выбора ответственного при назначении (ЛР12).

export async function getUsers() {
  if (USE_MOCK) {
    return [
      { id: 1, fullName: 'Иванова Анна Сергеевна', login: 'hr.ivanova', role: 'HRSpecialist' },
      { id: 2, fullName: 'Петров Алексей Дмитриевич', login: 'planner.petrov', role: 'Planner' },
      { id: 3, fullName: 'Сидорова Елена Павловна', login: 'manager.sidorova', role: 'Manager' },
    ]
  }

  const response = await fetch(`${baseUrl}/api/users`, {
    credentials: CREDENTIALS,
  })
  return readResponse(response)
}
