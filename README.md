# AQUABI – Sistema de Gestión de Inventario

## 1. Descripción del proyecto

AQUABI es un sistema de gestión para un establecimiento dedicado a la comercialización de pescados y productos del mar congelados por kilogramo.

El proyecto busca facilitar el control de productos, categorías e inventario, proporcionando una estructura que permita incorporar posteriormente los procesos de compras, ventas y seguimiento de lotes.

## 2. Objetivo

Desarrollar una solución web que permita organizar la información de los productos y establecer una base técnica para la gestión de las operaciones del negocio.

## 3. Tecnologías utilizadas

- **Lenguaje:** C#
- **Plataforma:** .NET 10
- **API:** ASP.NET Core Minimal API
- **ORM:** Entity Framework Core
- **Base de datos:** PostgreSQL
- **Herramienta de administración:** pgAdmin 4
- **Entorno de desarrollo:** Visual Studio Code
- **Control de versiones:** Git

## 4. Arquitectura del proyecto

La solución está organizada en cuatro proyectos, siguiendo el enfoque de arquitectura Onion:

| Proyecto | Responsabilidad |
|---|---|
| Core.Domain | Contiene las entidades y reglas fundamentales del dominio. |
| Core.Application | Contiene los servicios, DTO e interfaces de los repositorios. |
| Infrastructure | Implementa la persistencia, configuración de Entity Framework y repositorios. |
| Presentation.API | Expone los endpoints HTTP para interactuar con la aplicación. |

### 5. Funcionalidades implementadas

- Registro de productos.
- Consulta de productos.
- Validación de SKU único.
- Validación de precio de venta mayor que cero.
- Validación de costo no negativo.
- Asociación de productos con categorías.
- Eliminación lógica de productos mediante el campo `IsDeleted`.
- Carga inicial de categorías mediante Data Seeding.
- Manejo global de excepciones.
- Persistencia de información en PostgreSQL.

## 6. Modelo de datos

Entre las entidades principales creadas se encuentran:

- Producto
- Categoria
- Proveedor
- Compra
- DetalleCompra
- Lote

Las categorías iniciales registradas son:

- Pescados
- Mariscos

La relación entre Categoria y Producto es de uno a muchos (1:N).

## 7. Persistencia y migraciones

La persistencia se implementa mediante Entity Framework Core y PostgreSQL.

Se utiliza el enfoque Code First para generar y actualizar la estructura de la base de datos mediante migraciones.

Migraciones registradas:

- InitialCreate
- AddCategorias
- SeedDatosIniciales

## 8. Ejecución del proyecto

Desde la carpeta raíz de la solución:

```powershell
dotnet build AQUABI.slnx
```

Para ejecutar la API:

```powershell
dotnet run --project src/Presentation.API
```

La API queda disponible en:

`http://localhost:5111`

## 9. Endpoints disponibles

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /productos | Registrar un producto. |
| GET | /productos | Consultar productos activos. |
| DELETE | /productos/{id} | Realizar eliminación lógica. |

## 10. Configuración de la base de datos

La conexión a PostgreSQL se configura mediante la cadena `DefaultConnection` en `appsettings.json`.

Por seguridad, no se deben publicar contraseñas ni credenciales de conexión en este archivo de documentación.

---

**Proyecto académico AQUABI – Desarrollo de Aplicaciones Web.**