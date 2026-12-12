# Frontend – Gestión de Citas (React + Vite + TypeScript)

1. Levanta tu API (por defecto `http://localhost:5231`; cámbialo en `vite.config.ts` si usas otro puerto).
2. En esta carpeta: `npm install` y luego `npm run dev` → http://localhost:5173
3. Si tus rutas no son `/api/Citas`, `/api/Pacientes`, etc., edita `src/config.ts`.

Citas, Doctores y Pacientes usan PUT `/{id}`; EspecialIdad usa PUT sin id en la ruta (el id va en el cuerpo), como tus controllers.
