# 🌱 Sistema de Gestión de Vivero — Backend en C# (.NET) & Dapper

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![Dapper](https://img.shields.io/badge/ORM-Dapper-CC2927?style=for-the-badge)

Aplicación de gestión desarrollada en **C# (.NET)** para administrar las operaciones fundamentales de un vivero (clientes, proveedores e inventario de plantas). Implementa una arquitectura modular orientada a objetos y acceso a datos de alto rendimiento mediante el micro-ORM **Dapper** sobre **SQLite**.

---

## 🚀 Características Principales

* **Arquitectura Separada por Capas:** Organización clara entre modelos de dominio (`models/`), capa de acceso y conexión a datos (`conexion/`), scripts/persistencia SQL (`data/`) y lógica principal (`Program.cs`).
* **Acceso a Datos con Dapper:** Ejecución eficiente de consultas SQL parametrizadas y mapeo directo de entidades relacionales hacia objetos C#.
* **Persistencia Relacional:** Base de datos embebida en **SQLite** (`bdd.db3`) acompañada de su esquema de creación SQL (`bd.sql`) para fácil replicación.
* **Gestión de Entidades:** Operaciones CRUD completas para el control de **Plantas**, **Clientes** y **Proveedores**.

---

## 🛠️ Stack Tecnológico

* **Lenguaje:** C#
* **Framework:** .NET 6 / .NET 7
* **Micro-ORM:** Dapper
* **Base de Datos:** SQLite (`Microsoft.Data.Sqlite`)

---

## 📂 Estructura del Proyecto

```text
ViveroElDiyi-NET/
├── conexion/
│   └── conexion.cs          # Configuración y gestión de la cadena de conexión SQLite
├── data/
│   ├── bd.sql               # Script DDL/DML de creación de tablas y estructura
│   └── bdd.db3              # Base de datos SQLite
├── models/
│   ├── Cliente.cs           # Entidad y propiedades de Clientes
│   ├── Planta.cs            # Entidad y propiedades de Plantas
│   └── Proveedor.cs         # Entidad y propiedades de Proveedores
├── Program.cs               # Punto de entrada y lógica de ejecución
├── ViveroElDiyi.csproj      # Configuración de paquetes NuGet y dependencias
└── ViveroElDiyi.sln         # Archivo de solución de Visual Studio / .NET