# Desarrollo de un sistema CRUD de Usuarios en consola utilizando C# y acceso a base de datos

## Descripción

Este proyecto es una aplicación de consola desarrollada en **C#** que permite realizar operaciones **CRUD (Crear, Leer, Actualizar y Eliminar)** sobre una base de datos de usuarios utilizando **SQL Server**.

El sistema permite gestionar información básica de usuarios como nombres, apellidos, correo, edad y estado activo.

---

## Tecnologías utilizadas

Para el desarrollo de este programa nos ayudamos de C#, .NET y SQL Server.

---

## Estructura del proyecto

El proyecto está organizado en las siguientes carpetas:

**Models**

* `Usuario.cs`
  Contiene la clase que representa la entidad Usuario.

**Data**

* `UsuarioDAL.cs`
  Contiene la lógica de acceso a datos (Data Access Layer) para interactuar con la base de datos.

**Program.cs**

* Contiene el menú principal del sistema y la lógica de interacción con el usuario desde la consola.

---

## Funcionalidades

El sistema permite realizar las siguientes operaciones:

1. **Listar usuarios**

   * Muestra todos los usuarios registrados en la base de datos.

2. **Buscar usuario por ID**

   * Permite encontrar un usuario específico ingresando su identificador.

3. **Registrar usuario**

   * Permite agregar un nuevo usuario a la base de datos.

4. **Actualizar usuario**

   * Permite modificar la información de un usuario existente.

5. **Eliminar usuario**

   * Permite eliminar un usuario del sistema mediante su ID.

---

## Estructura de la base de datos

Base de datos: **CrudUsuariosDB**

Tabla: **Usuarios**

Campos:

* `Id` (int, primary key, identity)
* `Nombres` (varchar)
* `Apellidos` (varchar)
* `Correo` (varchar)
* `Edad` (int)
* `Activo` (bit)

Creamos la tabla:

```sql
CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Correo VARCHAR(150) NOT NULL,
    Edad INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);
```

---

## Conexión a la base de datos

La conexión a SQL Server se configura en el archivo `UsuarioDAL.cs`:

```csharp
private string connectionString =
@"Data Source=SANCHEZ\SQLEXPRESS;Initial Catalog=CrudUsuariosDB;Integrated Security=True;";
```
---
> *Desarrollado por: Grupito 5 :D*  
> *Fecha: Lunes 16 de Marzo de 2026*
