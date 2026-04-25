# SGBTD — Sistema de Gestión de Biblioteca de Tesis Digitales
### Juan Eduardo Monagas Fernández — 2025

Proyecto en C# · .NET 8 · SQL Server · ASP.NET Core · WPF

---

## Requisitos Previos

| Herramienta | Versión mínima | Descarga |
|-------------|----------------|---------|
| .NET SDK | 8.0 | https://dotnet.microsoft.com/download/dotnet/8 |
| SQL Server | 2019 / 2022 / Express | https://www.microsoft.com/sql-server |
| Visual Studio | 2022 (o VS Code) | https://visualstudio.microsoft.com |
| EF Core CLI | (global tool) | Instalar abajo |

---

## Paso 1 — Instalar herramientas globales

```bash
dotnet tool install --global dotnet-ef
```

---

## Paso 2 — Configurar la cadena de conexión

Abre `SGBTD.API/appsettings.json` y ajusta según tu instancia de SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=BibliotecaTesisDigitales;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

> Para SQL Server con usuario/contraseña:
> `"Server=localhost;Database=BibliotecaTesisDigitales;User Id=sa;Password=TuPassword;TrustServerCertificate=True;"`

---

## Paso 3 — Restaurar paquetes NuGet

```bash
cd SGBTD
dotnet restore
```

---

## Paso 4 — Crear la migración y la base de datos

```bash
# Crear migración inicial (solo si no existe /Migrations)
dotnet ef migrations add InitialCreate --project SGBTD.Data --startup-project SGBTD.API

# Aplicar migración y ejecutar seed data
dotnet ef database update --project SGBTD.Data --startup-project SGBTD.API
```

Esto crea automáticamente:
- Las 5 tablas del esquema
- Seed de 4 categorías, 4 autores, 5 tesis, 5 reseñas, 5 préstamos

---

## Paso 5 — Ejecutar la API

```bash
# Terminal 1
cd SGBTD.API
dotnet run
```

- API disponible en: `https://localhost:7001`
- Swagger UI en:    `https://localhost:7001/swagger`

---

## Paso 6 — Ejecutar el cliente WPF

```bash
# Terminal 2 (requiere Windows)
cd SGBTD.Client
dotnet run
```

> El cliente WPF solo funciona en Windows. En macOS/Linux puedes usar solo la API + Swagger.

---

## Estructura del Proyecto

```
SGBTD.sln
├── SGBTD.API/              ← ASP.NET Core 8 Web API
│   ├── Controllers/        ← Tesis, Autor, Prestamo, Resena, Dashboard
│   ├── Services/           ← Lógica de negocio e interfaces
│   ├── Program.cs          ← DI, Swagger, CORS, auto-migración
│   └── appsettings.json    ← Cadena de conexión
├── SGBTD.Data/             ← EF Core + SQL Server
│   ├── Models/             ← Tesis, Autor, Categoria, PrestamoDigital, Resena
│   ├── Repositories/       ← IRepository<T>, TesisRepository, PrestamoRepository...
│   └── BibliotecaDbContext.cs ← DbContext + Seed data
├── SGBTD.Shared/           ← DTOs compartidos API ↔ Cliente
│   └── DTOs/               ← TesisDto, AutorDto, PrestamoDto, ResenaDto, DashboardDto
└── SGBTD.Client/           ← WPF Desktop App (solo Windows)
    ├── Services/ApiClient.cs ← Cliente HTTP
    ├── ViewModels/         ← MVVM: MainViewModel, ViewModelBase, RelayCommand
    └── Views/MainWindow.xaml ← Interfaz de usuario
```

---

## Endpoints REST

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/tesis | Listar todas las tesis |
| GET | /api/tesis/{id} | Obtener tesis por ID |
| GET | /api/tesis/buscar?termino= | Búsqueda full-text |
| POST | /api/tesis | Registrar nueva tesis |
| PUT | /api/tesis/{id} | Actualizar tesis |
| DELETE | /api/tesis/{id} | Eliminar tesis |
| POST | /api/tesis/{id}/descargar | Registrar descarga |
| GET | /api/autor | Listar autores |
| POST | /api/autor | Registrar autor |
| DELETE | /api/autor/{id} | Eliminar autor |
| POST | /api/prestamo | Crear préstamo (valida cupos) |
| PUT | /api/prestamo/{id}/devolver | Devolver préstamo |
| GET | /api/prestamo/usuario/{id} | Préstamos por usuario |
| GET | /api/resena | Listar reseñas |
| GET | /api/resena/tesis/{id} | Reseñas de una tesis |
| POST | /api/resena | Publicar reseña (1/usuario/tesis) |
| GET | /api/dashboard | Estadísticas globales |

---

## Reglas de Negocio Implementadas

- **Préstamos**: Máximo 3 simultáneos por tesis · 15 días de duración
- **Reseñas**: Una por usuario/tesis (restricción única en BD)
- **Autores**: Email único en el sistema
- **Préstamos vencidos**: Se actualizan automáticamente en cada consulta
- **Descargas**: Contador atómico con `ExecuteUpdateAsync`

---

## Tecnologías

| Componente | Tecnología | Versión |
|-----------|-----------|---------|
| Runtime | C# / .NET | 8.0 LTS |
| API REST | ASP.NET Core Web API | 8.0 |
| ORM | Entity Framework Core | 8.0 |
| Base de datos | SQL Server | 2022 |
| Cliente | WPF (Windows) | .NET 8-windows |
| Docs API | Swagger / OpenAPI | 3.0 |
| Patrón UI | MVVM | — |
| Patrón datos | Repository + Service | — |
