import { playwright } from '@vitest/browser-playwright'
import { defineConfig } from 'vitest/config'
import react from '@vitejs/plugin-react'
import mkcert from 'vite-plugin-mkcert'

// https://vite.dev/config/
export default defineConfig(() => {
  const isCI = process.env.CI === 'true'

  return {
    plugins: [
      react({
      babel: {
        plugins: [['babel-plugin-react-compiler']],
      },
    }),
      ...(!isCI ? [mkcert()] : [])
    ],
    test: {
      browser: {
        provider: playwright(),
        instances: [{ browser: 'chromium' as const }]
      },
    },
  }
})
