import plugin from '@vitejs/plugin-react';
import { defineConfig } from 'vite';

// https://vitejs.dev/config/
export default defineConfig({
    plugins: [plugin()],
    server: {
        port: 53771,
        proxy: {
            '/api/profiles': {
                target: 'https://localhost:7044',
                secure: false,
                changeOrigin: true,
            },
            '/api': {
                target: 'https://localhost:7239',
                secure: false,
                changeOrigin: true,
            },
        },
    },
});
