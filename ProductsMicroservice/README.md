# Microservicio de Productos (ASP.NET Core + MySQL)

Microservicio para administrar productos (crear, consultar, actualizar y eliminar), construido con ASP.NET Core 8, Entity Framework Core (MySQL), AutoMapper y FluentValidation. Es la solución de la tarea "Products Microservice Development" del curso de microservicios con .NET.

## Estructura del proyecto

| Proyecto | Qué contiene |
|---|---|
| `DataAccessLayer` | Entidad `Product`, `ApplicationDbContext`, repositorio (`IProductsRepository` / `ProductsRepository`) y registro de dependencias con MySQL. |
| `BusinessLogicLayer` | DTOs (`ProductResponse`, `ProductAddRequest`, `ProductUpdateRequest`), `ProductsService`, perfiles de AutoMapper y validadores de FluentValidation. |
| `ProductsMicroservice.API` | Endpoints con Minimal API (`ProductAPIEndpoints`), middleware de excepciones, Swagger y CORS. |

## Requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- MySQL 8 en funcionamiento (por ejemplo, instalado o con Docker)

Si no tienes MySQL instalado, puedes levantarlo con Docker:

```bash
docker run -d --name mysql-products -p 3306:3306 -e MYSQL_ROOT_PASSWORD=admin mysql:8
```

## Cómo ejecutarlo

1. Revisa la cadena de conexión en `ProductsMicroservice.API/appsettings.json` (clave `MySqlConnection`). Por defecto usa:
   `Server=localhost;Port=3306;Database=ecommerceproductsdatabase;User=root;Password=admin`
2. Desde la carpeta raíz del proyecto, ejecuta:

```bash
dotnet restore
dotnet build
dotnet run --project ProductsMicroservice.API
```

3. Abre Swagger en: http://localhost:5000/swagger

La base de datos y la tabla `Products` se crean automáticamente al arrancar (opción `Database:AutoCreate` en `appsettings.json`). Si prefieres crearlas tú, ponla en `false`.

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/products` | Lista todos los productos |
| GET | `/api/products/search/product-id/{productId}` | Busca un producto por ID |
| GET | `/api/products/products/search/{searchString}` | Busca por texto contenido en el nombre o la categoría |
| GET | `/api/products/search/{searchString}` | Igual que el anterior (ruta más corta) |
| POST | `/api/products` | Agrega un producto |
| PUT | `/api/products` | Actualiza un producto |
| DELETE | `/api/products/{productId}` | Elimina un producto por ID |

Ejemplo de cuerpo para `POST /api/products`:

```json
{
  "productName": "Teclado mecánico",
  "category": "Accesorios",
  "unitPrice": 89.9,
  "quantityInStock": 25
}
```

## Consideraciones especiales

- **Validaciones (FluentValidation):** si los datos son inválidos, la API responde **400 Bad Request** con el detalle de los errores por campo.
- **Manejo de excepciones:** un middleware global registra el error en el log y responde con un **500** genérico, sin exponer detalles internos.
- **CORS:** solo se permiten solicitudes desde el frontend Angular en `http://localhost:4200`.
- **Respuestas 404:** al consultar, actualizar o eliminar un producto que no existe, la API responde 404.
- **Cadena de conexión por variable de entorno:** puedes sobrescribirla con `ConnectionStrings__MySqlConnection`.
