/// <reference types="vitest/config" />
// About this file:
// Vite is the dev server and build tool for the React page. This file also sets up the Vitest
// tests: jsdom simulates a browser, and setupTests.ts runs before every test file.

import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// The page calls /api/...; the dev server passes those calls on to the .NET API on port 5080.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    open: true,
    proxy: { '/api': 'http://localhost:5080' },
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/setupTests.ts'],
  },
});
