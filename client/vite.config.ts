import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react-swc'
import mkcert from "vite-plugin-mkcert";


// https://vite.dev/config/
export default defineConfig({
  server: {
    port: 3000,        // Dev server runs at http://localhost:3000
    https: true,       // mkcert will provide HTTPS (https://localhost:3000)
  },
  plugins: [
    react(),           // React + SWC (faster compilation than Babel)
    mkcert()           // Local HTTPS certificates
  ],
})
