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

## 5. Funcionalidades implementadas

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

## 8. Requisitos previos

Para clonar, compilar y ejecutar AQUABI se requiere tener instalado:

- Git.
- .NET SDK 10.0.
- PostgreSQL.
- Visual Studio Code o Visual Studio (recomendado).

## 9. Clonar el repositorio

Abrir una terminal de PowerShell y ejecutar:

```powershell
git clone https://github.com/jhonRico/AQUABI.git
```

Ingresar a la carpeta del proyecto:

```powershell
cd AQUABI
```

## 10. Compilar la solución

Desde la carpeta raíz del proyecto, ejecutar:

```powershell
dotnet build AQUABI.slnx
```

Este comando restaura las dependencias necesarias y compila los cuatro proyectos de la solución:

- Core.Domain
- Core.Application
- Infrastructure
- Presentation.API

Si la compilación finaliza correctamente, se mostrará el resultado de compilación exitosa y no habrá errores.

## 11. Configuración de la base de datos

Antes de ejecutar la API, es necesario configurar la conexión a PostgreSQL.

La cadena de conexión `DefaultConnection` se configura en el archivo local `appsettings.json`, ubicado en:

`src/Presentation.API/appsettings.json`

Se debe ajustar la cadena de conexión con los datos correspondientes a la instancia local de PostgreSQL.

**Importante:** este archivo está excluido del repositorio por seguridad. Cada desarrollador debe configurar sus propias credenciales y no publicar contraseñas ni datos sensibles.

## 12. Ejecutar la API

Desde la carpeta raíz de AQUABI, ejecutar:

```powershell
dotnet run --project src/Presentation.API
```

La API iniciará en la dirección local indicada en la terminal.

En el entorno de desarrollo utilizado para las pruebas:

`http://localhost:5111`

## 13. Endpoints disponibles

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/productos` | Registrar un producto. |
| GET | `/productos` | Consultar productos activos. |
| DELETE | `/productos/{id}` | Realizar eliminación lógica. |
| GET | `/prueba-error` | Probar el manejo de errores 404. |
| GET | `/prueba-error-404` | Probar KeyNotFoundException. |
| GET | `/prueba-error-400` | Probar InvalidOperationException. |
| GET | `/prueba-error-500` | Probar el manejo de excepciones generales. |

## 14. Pruebas del manejo de excepciones

Para verificar el middleware de manejo global de excepciones mediante Postman, utilizar las siguientes solicitudes GET:

| Endpoint | Excepción | Respuesta esperada |
|---|---|---|
| `/prueba-error-404` | KeyNotFoundException | 404 Not Found |
| `/prueba-error-400` | InvalidOperationException | 400 Bad Request |
| `/prueba-error-500` | Exception general | 500 Internal Server Error |

Las respuestas utilizan el formato `application/problem+json`, basado en RFC 7807.

## 15. Repositorio

Código fuente disponible en GitHub:

https://github.com/jhonRico/AQUABI

---

**Proyecto académico AQUABI – Desarrollo de Aplicaciones Web.**