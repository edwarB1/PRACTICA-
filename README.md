# PRACTICA Saber 3 - MVC con acceso a datos

**Estudiante:** Edwar Ferney Mosquera Mosquera  
**Asignatura:** Creando aplicaciones Web con acceso a datos aplicando Patrón de Diseño MVC

## Descripción

Sistema web de facturación desarrollado con **ASP.NET Core MVC** y **Entity Framework Core**, implementando operaciones CRUD sobre:

| Tabla | Controlador | Funcionalidad |
|-------|-------------|---------------|
| `TBLEMPLEADO` | `TblempleadoController` | Consulta, ingreso, modificación y retiro |
| `TBLCLIENTES` | `TblclientesController` | Consulta, ingreso, modificación y retiro |
| `TBLPRODUCTOS` | `TblproductosController` | Consulta, ingreso, modificación y retiro |

## Arquitectura MVC

- **Modelo:** `Models/` + `Data/FacturacionDbContext.cs` (acceso a base de datos).
- **Vista:** `Views/` (páginas Razor HTML).
- **Controlador:** `Controllers/` (lógica y coordinación).

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/es-es/sql-server/sql-server-downloads) o SQL Server Express (recomendado para la entrega académica)
- Visual Studio 2022 o Visual Studio Code (opcional)

## Instalación con SQL Server

1. Ejecute el script `Database/Script_SistemaFacturacion_MVC.sql` en SQL Server Management Studio.
2. Abra `SistemaFacturacionMVC/appsettings.json` y ajuste la cadena de conexión si su instancia no es `.\SQLEXPRESS`:

```json
"FacturacionDB": "Server=.\\SQLEXPRESS;Database=SistemaFacturacionMVC;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
```

3. Asegúrese de que `"DatabaseProvider": "SqlServer"`.

4. Ejecute el proyecto:

```bash
cd SistemaFacturacionMVC
dotnet run
```

5. Abra el navegador en la URL que muestra la consola (por ejemplo `https://localhost:5xxx`).

## Alternativa: SQLite (pruebas locales)

Si no tiene SQL Server disponible, en `appsettings.json` cambie:

```json
"DatabaseProvider": "Sqlite"
```

La base de datos `facturacion_mvc.db` se creará automáticamente con datos de ejemplo.

## Videos de referencia del curso

- [CRUD básico MVC](https://www.youtube.com/watch?v=ShdQNs-yp94)
- [CRUD MVC con acceso a datos](https://www.youtube.com/watch?v=bw-OM3eWTjY)

## Entrega

1. Comprimir esta carpeta como: `PRACTICA_Saber_3_MVC_Edwar_Ferney_Mosquera.zip`
2. Subir al formulario de entrega del curso.
3. Publicar video de sustentación en YouTube mostrando CRUD y explicación del código.
4. Compartir repositorio Git con permisos al docente.

## Estructura del proyecto

```
PRACTICA_Saber_3_MVC_Edwar_Ferney_Mosquera/
├── Database/
│   └── Script_SistemaFacturacion_MVC.sql
├── SistemaFacturacionMVC/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   └── Views/
└── README.md
```
