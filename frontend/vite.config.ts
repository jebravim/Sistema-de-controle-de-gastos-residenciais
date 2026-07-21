import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Configuração padrão do Vite para React + TypeScript.
// A porta é fixada em 5173 (padrão do Vite) apenas para deixar explícito
// qual endereço deve ser liberado no CORS do back-end, se necessário.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173
  }
});
