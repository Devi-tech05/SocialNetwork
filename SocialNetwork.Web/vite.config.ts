import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-react';

// https://vitejs.dev/config/
export default defineConfig({
    plugins: [plugin()],
    server: {
        port: 53771,
        proxy: {
            '/api': {
                target: 'https://localhost:7239',
                secure: false,
                changeOrigin: true,
            },
        },
    }
})
