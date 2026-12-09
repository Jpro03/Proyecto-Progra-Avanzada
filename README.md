# Fidepolis – Proyecto Final 
# Programación Avanzada - SC-701 

Aplicación web para el cine Fidepolis que permite consultar películas, revisar funciones disponibles, seleccionar asientos y realizar compras simuladas de entradas. 
Desarrollada en ASP.NET Core MVC y .NET 8.

## 1. Integrantes del grupo

- Valery Jeanneth Chaves Agüero
- Josue Barquero Briceño
- Mark Andres Sandoval Campos

## 2. Repositorio

https://github.com/Jpro03/Proyecto-Progra-Avanzada

## 3. Especificación del proyecto

### a. Arquitectura

El proyecto utiliza el patrón MVC y una arquitectura organizada en cuatro proyectos:

| Proyecto | Tipo | Capa | Contenido |
|---|---|---|---|
| `Fidepolis.Web` | ASP.NET Core MVC | Presentación | Controladores, vistas, ViewModels y archivos estáticos |
| `Fidepolis.Business` | Biblioteca de clases | Lógica de negocio | Servicios con las reglas del cine |
| `Fidepolis.Data` | Biblioteca de clases | Datos | `DbContext` de Entity Framework, migraciones y repositorio (base de datos SQLite) |
| `Fidepolis.Entities` | Biblioteca de clases | Entidades | Clases del dominio compartidas por todas las capas |

Los controladores reciben las solicitudes del usuario y utilizan los servicios de la capa de negocio. Esta capa se comunica con el repositorio para acceder a los datos.

La aplicación utiliza SQLite para almacenar películas, funciones y compras.

### b. Librerías y paquetes NuGet

- `Microsoft.EntityFrameworkCore.Sqlite` 8.0.34: conexión y operaciones con la base de datos SQLite.
- `Microsoft.EntityFrameworkCore.Design` 8.0.34: soporte para trabajar con migraciones de Entity Framework Core.
- `dotnet-ef` 8.0.34: herramienta utilizada para administrar las migraciones.

### c. Principios SOLID y patrones de diseño

**Principios SOLID**

- Responsabilidad única (SRP): las clases y capas tienen responsabilidades diferenciadas, como presentación, lógica de negocio y acceso a datos.
- Inversión de dependencias (DIP): se utilizan interfaces como ICinemaService e ICinemaRepository para trabajar con abstracciones en lugar de depender directamente de implementaciones concretas.

**Patrones y mecanismos utilizados**

- MVC: separación de modelos, vistas y controladores.
- Repository: encapsula el acceso a los datos mediante ICinemaRepository.
- Inyección de dependencias: permite registrar e inyectar los servicios y repositorios.
- ViewModel: permite enviar a cada vista los datos que necesita presentar.

## 4. Ejecución del proyecto

Requisitos:
- .NET 8 SDK.

Desde la terminal, ejecutar:

```bash
dotnet run --project Fidepolis.Web
```

La aplicación se ejecuta localmente y permite realizar compras simuladas de entradas. No se realizan cobros bancarios reales.
