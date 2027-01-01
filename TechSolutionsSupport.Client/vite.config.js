import react from "@vitejs/plugin-react";
import { defineConfig } from "vite";

// https://vite.dev/config/
export default defineConfig({
  devtools: false,
  server: { port: 5174, proxy: { "/api": "http://localhost:5122" } },
  plugins: [react()],
});
