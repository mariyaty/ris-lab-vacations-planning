import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    strictPort: true,
    // Запросы /api с frontend пересылаются на backend (удобно в Codespaces).
    proxy: { '/api': 'http://localhost:5000' },
  },
})
