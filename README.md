# Web JustEat

Monorepo con **frontend** (Nuxt 3) y **backend** (ASP.NET Core 8, FastEndpoints, SQLite). El frontend llama a la API en `http://localhost:5286`.

## Requisitos

- **Node.js** 18+ (LTS) y **npm**
- **.NET SDK 8**

Si `dotnet` está solo para tu usuario (por ejemplo `C:\Users\<tu_usuario>\.dotnet`), añade esa carpeta y `...\tools` al **PATH** de Windows.

```powershell
node -v
npm -v
dotnet --version
```

## Estructura

| Carpeta | Contenido |
|---------|-----------|
| `frontend/` | Nuxt 3 (UI) |
| `backend/ServidorJusteat/` | API + SQLite en `App_Data/MyDatabase.db` |

La solución .NET está en `backend/ServidorJusteat.sln` (proyecto **ServidorJusteat**).

### Frontend (organización del código)

| Ruta | Rol |
|------|-----|
| `composables/useApi.ts` | URL base de la API (`NUXT_PUBLIC_API_BASE` o `http://localhost:5286`) y `apiFetch` |
| `composables/useAuth.ts` | Sesión simple (localStorage + estado reactivo) |
| `types/models.ts` | Tipos alineados con las respuestas del backend |
| `pages/` | Rutas (Vue) |
| `layouts/default.vue` | Cabecera y menú |

En producción u otro puerto de API, define `NUXT_PUBLIC_API_BASE` (por ejemplo `https://tu-api.example.com`).

### Backend (organización del código)

| Ruta | Rol |
|------|-----|
| `Domain/Entities/` | Entidades EF (`Restaurant`, `Menu`, `User`, `Pedido`) |
| `Infrastructure/Persistence/` | `AppDbContext` (antes `MyDatabaseContext`) |
| `Contracts/` | DTOs de respuesta compartidos (`MessageResponse`, listas) |
| `Endpoints/` | Endpoints FastEndpoints por área (`Restaurants`, `Users`, `Menus`, `Orders`) |
| `Migrations/` | Migraciones EF Core (sin cambiar a mano salvo nuevas migraciones) |

## Desarrollo

Hacen falta **dos terminales**: primero el backend, luego el frontend.

### Backend

```powershell
cd backend\ServidorJusteat
dotnet restore
dotnet run
```

Por defecto: **http://localhost:5286** (`Properties/launchSettings.json`). Swagger suele estar en `/swagger`.

### Frontend

```powershell
cd frontend
npm install
npm run dev
```

Abre **http://localhost:3000** (si el puerto está ocupado, Nuxt puede usar **3001**; el backend ya permite ambos orígenes en CORS).

## Producción (resumen)

- **Frontend:** `npm run build` y sirve la salida Nitro (por ejemplo `node .output/server/index.mjs`).
- **Backend:** `dotnet publish -c Release` desde `backend\ServidorJusteat`.

## Variables de entorno (opcional)

- **Frontend:** `NUXT_PUBLIC_API_BASE` — URL del backend (por defecto `http://localhost:5286`). `CURRENCY_API_KEY` si usas una API de divisas (`nuxt.config.ts`).

## Solución de problemas

- **`dotnet` no se reconoce:** instala [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) o usa la ruta completa al ejecutable.
- **CORS / datos vacíos:** confirma que la API está en **5286** y el navegador en **3000** o **3001**.
- **Puerto ocupado:** cambia el puerto en `launchSettings.json` (backend) o `npm run dev -- --port 3001` (frontend).
