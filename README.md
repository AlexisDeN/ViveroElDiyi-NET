# ViveroElDiyi - Sistema de Gestión de Inventario y Operaciones

Aplicación de consola desarrollada en C# (.NET) para la administración operativa de un vivero, enfocada en el control de inventario botánico, gestión de clientes y registro de proveedores. Implementa una arquitectura modular orientada a objetos y acceso a datos relacionales mediante el micro-ORM Dapper sobre SQLite.

## Arquitectura y Diseño

El proyecto separa las responsabilidades de dominio, acceso a datos y persistencia para facilitar el mantenimiento y la escalabilidad:

* **Capa de Dominio (`models/`):** Define las entidades principales del sistema (`Cliente`, `Planta`, `Proveedor`) con sus respectivas propiedades y reglas de encapsulamiento.
* **Capa de Acceso a Datos (`conexion/`):** Centraliza la apertura, gestión y cierre de conexiones hacia el motor SQLite, ejecutando consultas SQL parametrizadas y mapeo objeto-relacional a través de Dapper.
* **Persistencia (`data/`):** Almacena la base de datos embebida (`bdd.db3`) junto con el script DDL/DML (`bd.sql`) necesario para reconstruir el esquema relacional desde cero.
* **Capa de Presentación / Control (`Program.cs`):** Gestiona el flujo de interacción por consola, captura de entradas y orquestación de operaciones CRUD.

## Stack Tecnológico

* **Lenguaje:** C#
* **Framework:** .NET 6.0 / 7.0
* **Acceso a Datos:** Dapper, Microsoft.Data.Sqlite
* **Motor de Base de Datos:** SQLite 3

## Estructura del Repositorio

```text
ViveroElDiyi-NET/
├── conexion/
│   └── conexion.cs          # Gestión de cadena de conexión y operaciones con Dapper
├── data/
│   ├── bd.sql               # Script SQL de definición de tablas y datos iniciales
│   ├── bdd.db3              # Archivo de base de datos SQLite
│   └── bdd.sqbpro           # Proyecto de configuración de esquema (DB Browser for SQLite)
├── models/
│   ├── Cliente.cs           # Modelo de entidad Cliente
│   ├── Planta.cs            # Modelo de entidad Planta
│   └── Proveedor.cs         # Modelo de entidad Proveedor
├── Program.cs               # Punto de entrada y lógica de control de flujo
├── ViveroElDiyi.csproj      # Definición del proyecto y referencias de paquetes NuGet
└── ViveroElDiyi.sln         # Archivo de solución .NET