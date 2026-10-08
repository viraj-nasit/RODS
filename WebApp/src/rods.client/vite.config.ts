import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 54931,
    strictPort: true,
    proxy: {
      '/api': {
        target: 'http://localhost:7048',
        changeOrigin: true,
      },
    },
  },
})
