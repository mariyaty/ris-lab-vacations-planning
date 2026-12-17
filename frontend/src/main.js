import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import { restoreSession } from './authStore'
import './assets/main.css'

const app = createApp(App)
app.use(router)

// Сначала узнаём, жива ли cookie-сессия, затем показываем приложение,
// чтобы экраны сразу знали, кто вошёл (ЛР11).
restoreSession().finally(() => app.mount('#app'))
