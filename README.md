# Backend - Proxy API

## Descripción
Este proyecto es una API desarrollada en C# .NET 8 siguiendo el patrón Clean Architecture. Actúa como un proxy entre el frontend y una API externa, permitiendo gestionar libros y autores de forma organizada.

## Tecnologías Utilizadas
- .NET 8
- ASP.NET Core Web API
- Clean Architecture
- Swagger/OpenAPI
- Dependency Injection
- HttpClient
- CORS

## Estructura del Proyecto
```
Backend/
  ├── src/
  │   ├── Application/        # Servicios y interfaces
  │   ├── Domain/             # Entidades del dominio
  │   ├── Infrastructure/     # Repositorios y acceso a datos
  │   └── WebApi/             # API y configuración
  └── Backend.sln             # Solución principal
```

## Configuración
1. Clona el repositorio y navega a la carpeta `Backend`.
2. Configura el archivo `appsettings.json` en `src/WebApi/` para definir la URL de la API externa:

```json
{
  "ExternalApi": {
    "BaseUrl": "https://url-de-la-api-externa.com/api"
  }
}
```

3. Asegúrate de tener instalado .NET 8 SDK.

## Inicio del Proyecto

### 1. Restaurar dependencias
```bash
cd Backend/src/WebApi
 dotnet restore
```

### 2. Compilar y ejecutar la API
```bash
 dotnet build
 dotnet run
```

La API estará disponible en `https://localhost:5001` (o el puerto configurado).

### 3. Acceso a Swagger
Abre en tu navegador:
```
https://localhost:5001/swagger
```
Aquí podrás probar los endpoints de Libros y Autores.
