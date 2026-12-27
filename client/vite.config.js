import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    // Same-origin in the browser, so the HttpOnly SameSite=Strict cookie works without CORS.
    proxy: { '/api': process.env.API_URL || 'http://localhost:5119' },
  },
});
