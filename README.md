[readme_md_gestionvital.md](https://github.com/user-attachments/files/36247292/readme_md_gestionvital.md)
# GestionVital — Sistema de Gestión de Citas para Centro de Masajes

API REST en ASP.NET Core para administrar las operaciones de un centro de masajes: clientes, terapeutas, especialidades, servicios, citas y pagos. Controla el historial de atención de cada cliente, evita que un terapeuta tenga citas solapadas en el mismo horario, gestiona los estados de cada sesión y valida que los pagos registrados no superen el precio del servicio. Incluye una aplicación web independiente en React con TypeScript que consume la API, desde la cual se realizan todas las operaciones del sistema.

---

## Tecnologías

- **.NET 10 / ASP.NET Core Web API** (controladores REST)
- **Entity Framework Core 10** con **SQL Server**
- **OpenAPI + Swagger UI** para documentación y pruebas de endpoints
- **Autenticación JWT Bearer** y cifrado de contraseñas con **BCrypt**
- **Cliente web:** React con **TypeScript**, construido y servido con **Vite** y **Node.js**

---

## Estructura de la solución

```text
Gestion_de_Citas.slnx
├── Gestion_de_Citas.domain             Capa de dominio (entidades, enums e interfaces)
│   ├── Entities                        Contacto (abstracta), Cliente, Doctor/Terapeuta, Especialidad, Servicio, ModeloCita, Pago, Usuario
│   ├── Enums                           EstadoCita, MetodoPago, EstadoPago
│   └── Repository                      ICitaRepository, IServicioRepository, IPacienteRepository, IDoctorRepository, IPagoRepository...
├── Gestion_de_Citas.Infraestructure    Acceso a datos y persistencia
│   ├── Context                         AppDbContext, configuraciones de entidades y relaciones
│   ├── Exception                       Excepciones de infraestructura / acceso a datos
│   ├── Migrations                      Migraciones de Entity Framework Core
│   └── Repositories                    CitaRepository, ServicioRepository, PacienteRepository, DoctorRepository, PagoRepository...
├── Gestion_De_Citas.Application        Capa de servicios (lógica de negocio y validaciones)
│   ├── Dtos                            DTOs de lectura, creación y actualización por módulo (Citas, Servicios, Pacientes, Doctores, Pagos, Auth)
│   ├── Interfaces / Contracts          ICitaService, IServicioService, IPacienteService, IDoctorService, IPagoService, IAuthService
│   └── Services                        CitaService, ServicioService, PacienteService, DoctorService, PagoService, AuthService
├── Gestion_De_Citas.API                Web API que expone los endpoints y consume la capa de servicios
│   └── Controllers                     AuthController, CitasController, PacientesController, DoctoresController, EspecialidadesController, ServiciosController, PagosController
└── Gestion_De_Citas.Web                Cliente web en React + TypeScript (consume la API por HTTP)
    ├── src/api                         Cliente HTTP con envío de token JWT y manejo de errores
    ├── src/components                  Componentes reutilizables (Resource, tablas, formularios emergentes, menú lateral)
    ├── src/pages                       Inicio de sesión y vistas de Citas, Pacientes, Doctores, Especialidades, Servicios y Pagos
    └── vite.config.ts                  Configuración de Vite y puerto de desarrollo
```

**Referencias entre proyectos:** `API` $\rightarrow$ `Application` $\rightarrow$ `Infrastructure` $\rightarrow$ `Domain`. La API registra el `DbContext`, los repositorios y los servicios mediante inyección de dependencias en `Program.cs`.

---

## Ejecución

**Requisitos:** .NET SDK 10, SQL Server (o SQL Server LocalDB) y Node.js 20 o superior.

### 1. Base de datos y Backend API
1. Configurar la cadena de conexión a SQL Server en `Gestion_De_Citas.API/appsettings.json`.
2. Aplicar las migraciones para crear la base de datos:
   ```bash
   dotnet ef database update --project Gestion_de_Citas.Infraestructure --startup-project Gestion_De_Citas.API
   ```
3. Iniciar la API desde Visual Studio o mediante terminal:
   ```bash
   dotnet run --project Gestion_De_Citas.API
   ```
4. La documentación interactiva estará disponible en `/swagger`.

### 2. Cliente Web (React + TypeScript)
En otra terminal, dentro de la carpeta del frontend:
```bash
cd Gestion_De_Citas.Web
npm install
npm run dev
```
Abrir la dirección local indicada por Vite (por defecto `http://localhost:5173`).

> **Nota sobre CORS y URL de la API:** La dirección base de la API se configura en el cliente web (archivo de configuración / `.env`) y los orígenes permitidos por CORS se definen en `Program.cs` / `appsettings.json`.

---

## Cliente web

Aplicación de una sola página escrita en **React con TypeScript** que se comunica con la API mediante peticiones HTTP autenticadas con token JWT:

- **Autenticación:** Pantalla de inicio de sesión y registro de usuarios; protege todas las rutas de gestión y permite cerrar sesión.
- **Menú lateral:** Navegación directa entre los módulos operativos del centro de masajes.
- **Componente genérico `<Resource />`:** Centraliza el listado en tabla, formularios emergentes de creación/edición, confirmación de eliminación y listas desplegables que muestran nombres legibles en lugar de identificadores numéricos.
- **Mensajes claros:** Muestra alertas comprensibles cuando faltan datos obligatorios o cuando el servidor rechaza una operación por reglas de negocio.

| Pantalla | Qué permite |
| :--- | :--- |
| **Acceso / Login** | Registrar usuarios, iniciar sesión con token JWT y cerrar sesión |
| **Citas** | Agendar, editar, reprogramar, eliminar y dar seguimiento por estado (`Programada`, `Completada`, `Cancelada`) |
| **Pacientes** | Registrar, consultar, editar y eliminar clientes del centro |
| **Doctores / Terapeutas** | Registrar, consultar, editar y eliminar terapeutas asignándoles su especialidad |
| **Especialidades** | Crear, consultar, editar y eliminar las especialidades de masaje disponibles |
| **Servicios** | Administrar el catálogo de masajes con su nombre, duración en minutos y precio |
| **Pagos** | Registrar y consultar los abonos asociados a cada cita (backend implementado, vista en integración) |

---

## Capa de servicios y Diseño Orientado a Objetos

Los controladores delegan toda la lógica a los servicios de `Application`. Cada operación sigue un flujo uniforme:

1. **Normaliza los datos:** limpia espacios en blanco innecesarios en textos y motivos (`Trim()`).
2. **Valida los campos:** verifica identificadores, campos obligatorios, rangos numéricos y formatos antes de persistir.
3. **Aplica reglas de negocio:** calcula rangos horarios según la duración del servicio y verifica disponibilidad y límites de pago.
4. **Persiste mediante repositorios:** delega el acceso a SQL Server a la capa de infraestructura y retorna DTOs limpios hacia la API.

### Principios de POO aplicados

- **Clase abstracta y herencia:** `Contacto` es una clase abstracta con `Id` y `Nombre` que declara el método abstracto `ObtenerRol()`, heredada por las clases de cliente y terapeuta.
- **Polimorfismo:** cada clase derivada sobrescribe `ObtenerRol()`, devolviendo `"Cliente"` o `"Terapeuta"` según el tipo de instancia.
- **Constructores:** todas las entidades cuentan con un constructor sin parámetros (requerido por Entity Framework Core) y constructores parametrizados para inicializar sus propiedades.
- **Sobrecarga de métodos:** la entidad de cita implementa dos versiones de `Reprogramar`: una que actualiza únicamente la fecha/hora y otra que actualiza fecha/hora junto con el motivo.
- **Métodos de negocio:** la cita encapsula transiciones de estado (`Completar()`, `Cancelar()`), y el servicio calcula la hora de finalización sumando la duración en minutos al inicio de la sesión.

---

## Validaciones por campo

| Entidad | Campo | Validación |
| :--- | :--- | :--- |
| **Cliente / Paciente** | `Nombre` | Obligatorio, máximo 100 caracteres |
| **Terapeuta / Doctor** | `Nombre` | Obligatorio, máximo 100 caracteres |
| | `EspecialidadId` | Obligatorio, debe corresponder a una especialidad registrada |
| **Especialidad** | `Nombre` | Obligatorio, máximo 100 caracteres |
| **Servicio** | `Nombre` | Obligatorio, máximo 100 caracteres |
| | `DuracionMinutos` | Obligatorio, mayor que cero ($> 0$) |
| | `Precio` | Obligatorio, mayor o igual a cero ($\ge 0$) |
| **Cita** | `PacienteId` / `DoctorId` / `ServicioId` | Obligatorios y mayores que cero ($> 0$), deben existir en la base de datos |
| | `Fecha` | Obligatoria, válida y sin solapamiento con otras citas activas del mismo terapeuta |
| | `Motivo` | Opcional |
| | `Estado` | `Programada` (0), `Completada` (1) o `Cancelada` (2) |
| **Pago** | `CitaId` | Obligatorio, debe existir y no estar en estado `Cancelada` |
| | `Monto` | Obligatorio, mayor que cero ($> 0$) y sin exceder el precio total del servicio |
| | `Metodo` | `Efectivo` (0), `Tarjeta` (1) o `Transferencia` (2) |
| **Usuario** | `NombreUsuario` / `Password` | Obligatorios; la contraseña se almacena cifrada con hash (nunca en texto plano) |

---

## Modelo de dominio

| Entidad | Datos principales |
| :--- | :--- |
| **Contacto** *(abstracta)* | `Id`, `Nombre`, método abstracto `ObtenerRol()` |
| **Cliente (Paciente)** | Hereda de `Contacto`; información del cliente que reserva sesiones |
| **Terapeuta (Doctor)** | Hereda de `Contacto`; `EspecialidadId` (relación con `Especialidad`) |
| **Especialidad** | `Id`, `Nombre` (ej. Masaje relajante, Deportivo, Descontracturante) |
| **Servicio** | `Id`, `Nombre`, `DuracionMinutos`, `Precio` |
| **ModeloCita** | `Id`, `PacienteId`, `DoctorId`, `ServicioId`, `Fecha`, `Motivo`, `Estado` |
| **Pago** | `Id`, `CitaId`, `Monto`, `Metodo`, `Estado`, fecha de registro |
| **Usuario** | `Id`, `NombreUsuario`, `PasswordHash` |

---

## Reglas de negocio

- **Citas vinculadas (`RN-01`):** toda cita debe estar asociada a un cliente, un terapeuta y un servicio existentes.
- **Especialidad obligatoria (`RN-02`):** todo terapeuta debe tener asignada una especialidad válida.
- **Ciclo de estados (`RN-03`):** toda cita nueva inicia como `Programada` y puede transicionar a `Completada` o `Cancelada`, o ser reprogramada.
- **Control de choques horarios (`RF-16`):** un mismo terapeuta no puede tener dos citas activas (`Estado != Cancelada`) cuyos rangos `[Fecha, Fecha + DuracionMinutos]` se solapen.
- **Control de pagos (`RN-04` – `RN-07`):** todo pago pertenece a una cita existente, su monto debe ser mayor que cero, no se permiten pagos en citas canceladas y la suma acumulada de pagos de una cita no puede superar el precio del servicio reservado.
- **Integridad referencial (`RN-10`):** no se permite eliminar clientes, terapeutas, especialidades o servicios que tengan registros asociados activos.
- **Seguridad (`RN-11`):** todas las rutas de gestión requieren autenticación con token JWT y las contraseñas se almacenan cifradas mediante hash.

---

## Rutas de la API

| Método | Ruta | Descripción |
| :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Registrar un nuevo usuario del sistema |
| `POST` | `/api/auth/login` | Iniciar sesión y obtener token JWT |
| `GET` | `/api/citas` | Listar todas las citas programadas |
| `GET` | `/api/citas/{id}` | Consultar el detalle de una cita |
| `POST` | `/api/citas` | Agendar una nueva cita (valida disponibilidad horaria) |
| `PUT` | `/api/citas/{id}` | Editar, reprogramar o cambiar el estado de una cita |
| `DELETE` | `/api/citas/{id}` | Eliminar una cita |
| `GET / POST / PUT / DELETE` | `/api/pacientes`, `/api/pacientes/{id}` | CRUD completo de clientes |
| `GET / POST / PUT / DELETE` | `/api/doctores`, `/api/doctores/{id}` | CRUD completo de terapeutas |
| `GET / POST / PUT / DELETE` | `/api/especialidades`, `/api/especialidades/{id}` | CRUD completo de especialidades |
| `GET / POST / PUT / DELETE` | `/api/servicios`, `/api/servicios/{id}` | CRUD completo de servicios (nombre, duración y precio) |
| `GET / POST` | `/api/pagos`, `/api/pagos/cita/{citaId}` | Registrar pagos y consultar los abonos de una cita |

---

## Migraciones

```bash
dotnet tool restore
dotnet ef migrations add NombreMigracion --project Gestion_de_Citas.Infraestructure --startup-project Gestion_De_Citas.API
dotnet ef database update --project Gestion_de_Citas.Infraestructure --startup-project Gestion_De_Citas.API
```

---

## Estado actual y trabajo futuro

- **Implementado:** Autenticación con JWT y contraseñas cifradas, menú lateral, CRUD completo de clientes, terapeutas, especialidades, servicios y citas, reglas de negocio y lógica de pagos en el backend.
- **En progreso / Planificado:** Validación de solapamiento de horarios en UI/API, definición de horarios de atención por terapeuta, búsqueda por nombre de clientes y terapeutas, vista de pagos en el frontend y respaldos periódicos automatizados de SQL Server.
