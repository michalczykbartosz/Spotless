import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173, // ten port jest w Cors:AllowedOrigins w appsettings.json
    strictPort: true,
  },
  build: {
    // MapLibre (osobny chunk, tylko /kierowca) ma ok. 1 MB po minifikacji – to normalne dla biblioteki map.
    chunkSizeWarningLimit: 1200,
  },
})
