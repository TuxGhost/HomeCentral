import { defineConfig } from 'vite';

export default defineConfig({
    root: './src',
    build: {
        outDir: '../dotnet/HomeCentral/wwwroot/dist',
        emptyOutDir: true,
        lib: {
            entry: './js/main.js',
            formats: ['iife'],
            name: 'HomeCentral.Bootstrap',
            fileName: (format) => `homecentral.Bootstrap.${format}.js`,
            cssFileName: 'homecentral.Bootstrap'
        },
    },
    server: {
        port: 3000,
    }
});