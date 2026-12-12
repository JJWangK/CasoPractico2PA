# CasoPractico2 — ProductDB

Aplicación web ASP.NET MVC por capas sobre la base de datos `ProductDB` (catálogo, inventario, operaciones y seguridad), con inicio de sesión y control de acceso por roles. Esta práctica añade **Background Tasks** y el **patrón Factory** para crear productos y sus dependencias de forma automática a partir de tareas en segundo plano.

## Stack

- Lenguaje: C# (.NET Framework 4.8.1)
- Framework / runtime: ASP.NET MVC 5.2.9 + ASP.NET Web API 5.3 + OWIN/ASP.NET Identity 2.2.4 (IIS Express)
- Base de datos: SQL Server (`.\SQLEXPRESS`, base `ProductDB`) con Entity Framework 6.5.1 (Code First con POCO, `[Table]`/`[Column]`, sin migraciones)
- Tests: no hay framework de tests automatizado; la verificación es compilar + prueba manual guiada

## Comandos

- `"C:\Program Files\IIS Express\iisexpress.exe" /path:"E:\college\10\PA\CasoPractico2\CasoPractico2.UI" /port:8099` — arranca el servidor en local (o F5 en Visual Studio)
- `& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' CasoPractico2.sln /t:Rebuild /p:Configuration=Debug /v:m /nologo` — compila la solución (debe pasar antes de cada entrega)
- `sqlcmd -S ".\SQLEXPRESS" -E -C -d ProductDB` — inspecciona la base de datos
- No hay `test` ni `lint` configurados; se valida compilando y ejecutando la lista de verificación manual (login, menús, CRUD, tareas y estados).

## Estructura del proyecto

- `CasoPractico2.Abstracciones/` — DTOs (`Modelos/Catalogo`, `Modelos/Inventario`, `Modelos/Operaciones`, `Modelos/Seguridad`) e interfaces `I<Entidad>AD` / `I<Entidad>LN`. Es la única capa que la UI puede ver.
- `CasoPractico2.AccesoADatos/` — `Contexto : DbContext`, entidades EF6 con `[Table]`/`[Column]` en `Entidades/`, y repositorios `<Entidad>AD`.
- `CasoPractico2.LogicaDeNegocio/` — reglas de negocio `<Entidad>LN`, `FechasLN` y el procesador de tareas en segundo plano / Factory de productos.
- `CasoPractico2.LogicaDeNegocio/Operaciones/ProcesadorTareas.cs` — ciclo en segundo plano (10 s por defecto) que toma tareas `new` y las procesa secuencialmente.
- `CasoPractico2.LogicaDeNegocio/Operaciones/ProductoFactoryLN.cs` y `CasoPractico2.AccesoADatos/Operaciones/ProductoFactoryAD.cs` — Factory de productos; el AD concentra la transacción de categoría, proveedor, producto e inventario.
- `CasoPractico2.UI/` — proyecto MVC + Identity: `Controllers/`, `Views/`, `App_Start/`, `Models/` (incluye `SeedData`).
- `packages/` — dependencias NuGet locales; no editar.
- `CasoPractico2/` — proyecto vacío heredado; queda fuera de la solución.

## Convenciones

- Nombres en español. PascalCase para tipos, métodos y propiedades; camelCase para parámetros y variables locales.
- DTOs terminan en `Dto`; interfaces en `I<Entidad>AD` / `I<Entidad>LN`; implementaciones en `<Entidad>AD` / `<Entidad>LN`.
- Una carpeta por módulo: `Catalogo`, `Inventario`, `Operaciones`, `Seguridad`.
- La UI nunca usa entidades EF: solo DTOs de `CasoPractico2.Abstracciones.Modelos`.
- Controladores delgados: validan y delegan en `*LN`; `*LN` usa `*AD`; `*AD` usa `Contexto`.
- Escrituras protegidas con `[Authorize(Roles = "Administrator,Manager")]`; `SystemUsers` solo `Administrator`. El control de acceso se valida siempre en backend.
- Anotaciones `[Display]` y `[StringLength]` en los DTOs.
- Errores: `try/catch` en LN/AD devolviendo `false` o lista vacía; los errores de las tareas se registran en `Notifications`.
- Las tareas guardan los parámetros del producto como JSON en `Tasks.Description`; no se agregaron columnas al esquema. Los estados válidos son `new`, `in progress`, `completed` y `error`.
- El JSON de la tarea usa `ProductName`, `ProductDescription`, `CategoryName`, `SupplierName`, `UnitPrice`, `UnitsInStock`, `Rating`, `ProductID`, `InventoryID` y `ErrorMessage`; `Tasks.Description` es `nvarchar(1000)`.

## Requerimientos de la práctica

### Background Tasks

1. Administración de tareas: pantalla para visualizar las tareas existentes y crear nuevas tareas de tipo Background Task.
2. Propósito único: las tareas crean productos de forma programática.
3. Procesamiento automático: un mecanismo en segundo plano evalúa periódicamente las tareas (intervalo recomendado de 10 segundos) y debe ejecutarse aunque nadie tenga abierta la pantalla.
4. Parámetros: cada tarea almacena todos los valores necesarios para crear el producto.
5. Integración con Factory: al ejecutar una tarea se usa el patrón Factory para crear el producto y sus dependencias.
6. Registro de errores: cualquier error de ejecución se registra en la tabla existente `Notifications`.
7. Estados permitidos: únicamente `new`, `in progress`, `completed`, `error`.
8. Formulario de creación: la pantalla de tareas incluye un formulario con todos los datos y campos necesarios para crear el producto.
9. Orden de ejecución: procesar solo tareas `new`, en orden ascendente por fecha de creación (FIFO), desempatando por identificador; ejecutar de forma secuencial (una a la vez) y actualizar el estado durante el ciclo.
10. Control de acceso: solo `Administrator` y `Manager` crean tareas; el resto puede visualizarlas y consultar su estado, sin crear ni modificar.

### Products Factory

1. `Categories`: crear o asociar la categoría correspondiente.
2. `Supplier`: crear o asociar el proveedor correspondiente.
3. `Product`: crear el producto con los parámetros almacenados en la tarea.
4. `Inventory`: crear el registro de inventario correspondiente.
5. `ProductId`: asignar el identificador generado del producto al registro de inventario.

Adicionalmente:

- El Factory se invoca desde el procesador de tareas y centraliza la lógica de creación; el procesador no implementa esa lógica directamente.
- Se manejan excepciones y errores tanto en backend como en frontend.
- La creación de producto y dependencias garantiza integridad de datos; se recomienda usar transacciones.

> Implementación: los parámetros del producto se serializan como JSON en `Tasks.Description` para no modificar el esquema de `ProductDB`. El procesador arranca desde `Global.asax.cs` con `HostingEnvironment.QueueBackgroundWorkItem` y reclama cada tarea de forma atómica con `UPDLOCK/READPAST`.

### Requisitos técnicos adicionales

- El procesamiento corre independientemente de que un usuario tenga abierta la pantalla de tareas.
- Una misma tarea no se ejecuta más de una vez simultáneamente.
- Los estados reflejan correctamente el resultado de la ejecución.
- El frontend actualiza periódicamente la información para mostrar los cambios de estado.
- Los errores de ejecución quedan registrados en `Notifications`.
- Un error en una tarea no impide ejecutar las siguientes tareas pendientes.
- El control de acceso se valida en backend, además de las restricciones de frontend.

### Criterios de aceptación

- Crear tareas desde la interfaz y ver tareas con sus estados.
- Ejecución automática, secuencial y ordenada (FIFO) en segundo plano.
- Creación de productos vía Factory, con `Category`, `Supplier` e `Inventory` asociados y `ProductId` asignado al inventario.
- Actualización correcta de los cuatro estados y registro de errores en `Notifications`.
- Restricción de creación de tareas según rol y manejo de errores en backend y frontend.
- Separación adecuada entre el procesamiento de tareas y la lógica de creación de productos.

## No hagas

- No exponer entidades EF a la UI; usa únicamente DTOs.
- No poner lógica de negocio en los controladores ni duplicar la lógica de creación fuera del Factory.
- No ejecutar las tareas dentro del request de la UI; deben correr en un proceso en segundo plano.
- No marcar una tarea como `completed` sin persistir producto e inventario de forma consistente (idealmente en una transacción).
- No ignorar errores: regístralos en `Notifications` y continúa con la siguiente tarea.
- No modificar `packages/`, `bin/` ni `obj/`.
- No cambiar la cadena de conexión `Contexto` ni apuntar a otra base de datos.
- No usar migraciones ni inicializadores que creen/recreen tablas: el esquema ya existe en `ProductDB`.
- No subir credenciales ni secretos reales al repositorio.

## Flujo de trabajo

- Antes de una tarea no trivial, propón un plan y espera mi OK.
- Una tarea a la vez; al terminar, dime qué cambiaste para que lo revise.
- Si no estás seguro al 80%, pregunta. No inventes.
- Compila con MSBuild antes de dar una tarea por terminada.
- Verifica login, menús, CRUD y el flujo completo de tareas/estados antes de entregar.

## Documentación

- Especificación de la práctica: `E:\Downloads\Programacion_Avanzada_-_Caso_Practico_2.pdf` (Background Tasks & Factory Design Pattern, curso Programación Avanzada SC-601).
- Proyecto de referencia de estilo: `MiPrimeraSolucion`.
- Script de base de datos: `E:\Downloads\productdb.sql` (base `ProductDB` en `.\SQLEXPRESS`).
- Credenciales semilla (ASP.NET Identity): `admin@productdb.com` / `Admin123!` (Administrator), `manager@productdb.com` / `Manager123!` (Manager), `user@productdb.com` / `User123!` (User).
- Archivos de entrada del build: `CasoPractico2.sln`, `CasoPractico2.UI/Web.config` (cadena `Contexto`).
- Implementación: `CasoPractico2.LogicaDeNegocio/Operaciones/ProcesadorTareas.cs`, `ProductoFactoryLN.cs`, `CasoPractico2.AccesoADatos/Operaciones/ProductoFactoryAD.cs`, `CasoPractico2.UI/Controllers/TasksController.cs` y `CasoPractico2.UI/Views/Tasks/`.
- Configuración del intervalo: `CasoPractico2.UI/Web.config`, clave `IntervaloProcesadorTareasSegundos` (10 por defecto).
- Verificación manual: iniciar sesión como `admin@productdb.com`, crear una tarea en `/Tasks/Create`, esperar el ciclo y comprobar el estado `completed` en `/Tasks`; verificar `Products`, `Inventory`, `Categories` y `Suppliers` en `ProductDB`; forzar un error y revisar `Notifications`; probar que `user@productdb.com` no puede abrir `/Tasks/Create`.
