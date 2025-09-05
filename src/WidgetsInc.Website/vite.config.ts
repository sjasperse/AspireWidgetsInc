import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

const apiBaseUrl = process.env.API_BASE_URL

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],

  server: {
    port: parseInt(process.env.HTTP_PORT ?? "3000"),

    proxy: {
        '/api': {
            target: apiBaseUrl,
            changeOrigin: true,
            secure: false,
            configure: (proxy) => {
                proxy.on('proxyRes', (_, req, res) => {
                    res.on('finish', () => {
                        const requestUri = new URL(req.url ?? '/', apiBaseUrl);
                        console.log(`PROXYING: ${req.method} ${req.url}  -->  ${req.method} ${requestUri}  ${res.statusCode}`);
                    })
                })
            }
        }
    }
}
})
