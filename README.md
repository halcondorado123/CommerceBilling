# CommerceBilling

Sistema de facturación comercial desarrollado con **ASP.NET Core 8 (Razor Pages)** y **Entity Framework Core** sobre **SQL Server**, construido bajo una arquitectura en capas orientada a la separación de responsabilidades, la mantenibilidad y la escalabilidad.

Permite registrar clientes y productos, emitir facturas con múltiples líneas de detalle, calcular automáticamente subtotales e impuestos (IVA), controlar el inventario en tiempo real y consultar el historial de facturación por cliente, NIT o rango de fechas.

---

## Tabla de contenido

- [Contexto del problema](#contexto-del-problema)
- [Características principales](#características-principales)
- [Arquitectura](#arquitectura)
- [Modelo de dominio](#modelo-de-dominio)
- [Tecnologías utilizadas](#tecnologías-utilizadas)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Requisitos previos](#requisitos-previos)
- [Instalación y puesta en marcha](#instalación-y-puesta-en-marcha)
- [Flujo transaccional de facturación](#flujo-transaccional-de-facturación)
- [Reglas de negocio](#reglas-de-negocio)
- [Datos de prueba (Seeders)](#datos-de-prueba-seeders)
- [Roadmap / mejoras futuras](#roadmap--mejoras-futuras)
- [Autores](#autores)
- [Licencia académica](#licencia-académica)

---

## Contexto del problema

Una empresa de comercio electrónico requiere modernizar su proceso de facturación, actualmente afectado por prácticas manuales y descentralizadas que generan riesgos operativos y comerciales:

- **Errores manuales de facturación**: inconsistencias entre lo facturado y lo realmente vendido.
- **Trazabilidad deficiente**: sin un historial confiable de facturas por cliente o rango de fechas.
- **Control de inventario limitado**: sin validación de stock al momento de facturar.
- **Cálculos tributarios inconsistentes**: aplicación manual del IVA propensa a errores.

CommerceBilling centraliza el registro de clientes, productos y facturas en un único sistema, con reglas de negocio explícitas que garantizan la integridad de cada transacción antes de persistir.

---

## Características principales

- ✅ **Gestión de clientes**: registro, edición, activación/inactivación, eliminación y búsqueda por NIT (exacta o parcial).
- ✅ **Gestión de productos**: registro, edición, eliminación protegida por integridad referencial (no se puede borrar un producto ya facturado), y cálculo automático del IVA por unidad (`PrecioUnitario × 19%`).
- ✅ **Facturación**: emisión de facturas con múltiples líneas, validación de stock y de estado del cliente, cálculo automático de subtotal, IVA y total general.
- ✅ **Anulación de facturas**: con reversión automática del stock de los productos involucrados.
- ✅ **Historial de facturación**: consulta por cliente, por NIT exacto y/o por rango de fechas, con total acumulado del periodo (solo facturas activas).
- ✅ **Notificaciones interactivas**: alertas de éxito, advertencia y confirmación mediante **SweetAlert2** (creación de productos, validación de formularios, anulación y eliminación con confirmación previa).
- ✅ **Snapshots históricos**: cada línea de factura guarda una copia del precio, IVA y descripción del producto al momento de la venta, de modo que cambios posteriores en el catálogo no alteren facturas ya emitidas.

---

## Arquitectura

El sistema está organizado en **cuatro capas desacopladas**, comunicadas mediante interfaces e inyección de dependencias:

```
Presentation Layer (Pages)
   Razor Pages – Clientes, Productos, Facturas
        ↓
Application Layer
   Services, DTOs, Interfaces (casos de uso)
        ↓
Domain Layer
   Entidades, Enums, reglas de negocio (Common)
        ↓
Repository Layer
   IRepository, IFacturaRepository, IClienteRepository,
   Configurations, AppDbContext
        ↓
Base de datos SQL Server
   Migraciones y Seeders
```

Las flechas descendentes representan la dirección de la dependencia: las *Pages* dependen de la capa de Aplicación a través de interfaces, la capa de Aplicación depende del Dominio y de las interfaces de Repositorio, y únicamente la capa de Repositorio conoce el motor de base de datos concreto. Esto evita dependencias circulares y permite sustituir SQL Server por otro motor modificando solamente la capa de Repositorio.

### Por qué arquitectura en capas

| Sin capas | Con capas |
|---|---|
| Alto acoplamiento entre UI y acceso a datos | Mantenibilidad: cambios localizados por capa |
| Lógica de negocio dispersa en el code-behind | Escalabilidad: nuevos casos de uso sin tocar capas existentes |
| Difícil de probar unitariamente | Testabilidad: Dominio y Aplicación aislables con mocks |

### Por qué Razor Pages

Para un sistema CRUD empresarial orientado a formularios de registro y consulta (clientes, productos, facturas), Razor Pages reduce la complejidad de implementación frente a MVC o Blazor sin sacrificar la organización por capas, ya que la lógica de negocio permanece fuera del code-behind y se delega a los servicios de Aplicación.

---

## Modelo de dominio

| Entidad | Responsabilidad |
|---|---|
| **Cliente** | Comprador registrado. Estados: `Activo`, `Inactivo`, `BloqueadoPorMora`. NIT único. |
| **Producto** | Bien o servicio facturable. Incluye código, descripción, precio unitario, stock disponible e IVA (valor monetario por unidad). |
| **Factura** | Entidad agregada principal. Estados: `Activa`, `Anulada`. Contiene una o más líneas y no puede modificarse una vez anulada. |
| **LineaFactura** | Detalle por producto dentro de una factura. Guarda snapshot de precio, IVA y descripción del producto al momento de la venta. |
| **BaseEntity** | Clase abstracta con `Id`, `CreatedAt` y `UpdatedAt`, heredada por todas las entidades. |

### Relaciones

- `Cliente` 1:N `Factura`
- `Factura` 1:N `LineaFactura`
- `Producto` 1:N `LineaFactura`

La eliminación de clientes y productos con facturas asociadas está restringida (`DeleteBehavior.Restrict`) para preservar la integridad histórica de la información contable.

---

## Tecnologías utilizadas

- **.NET 8** / ASP.NET Core Razor Pages
- **Entity Framework Core 8.0.28** (proveedor SQL Server)
- **SQL Server**
- **SweetAlert2** (notificaciones y confirmaciones en el front-end)
- **Bootstrap** (estilos base de la interfaz)

Paquetes NuGet principales:

```
Microsoft.EntityFrameworkCore          8.0.28
Microsoft.EntityFrameworkCore.SqlServer 8.0.28
Microsoft.EntityFrameworkCore.Tools     8.0.28
```

---

## Estructura del proyecto

```
CommerceBilling/
├── Application/
│   ├── DTOs/              ClienteDto, ProductoDto, CrearFacturaDto, LineaFacturaDto
│   ├── Interfaces/        IClienteService, IProductoService, IFacturaService
│   └── Implementations/   ClienteService, ProductoService, FacturaService
│
├── Domain/
│   ├── Common/            BaseEntity
│   ├── Entities/           Cliente, Producto, Factura, LineaFactura
│   └── Enums/              ClientStatus, BillStatus
│
├── Repository/
│   ├── Configurations/     ClienteConfiguration, ProductoConfiguration,
│   │                       FacturaConfiguration, LineaFacturaConfiguration (Fluent API)
│   ├── Interfaces/         IRepository<T>, IFacturaRepository, IClienteRepository
│   ├── Implementation/     Repository<T>, FacturaRepository, ClienteRepository
│   ├── Seeders/            ClienteSeeder, ProductoSeeder, FacturaSeeder, LineaFacturaSeeder
│   └── AppDbContext.cs
│
├── Pages/
│   ├── Clientes/           Index, Crear, Detalles, Editar, Eliminar
│   ├── Productos/          Index, Crear, Editar
│   ├── Facturas/           Index, Crear, Detalles, Historial
│   └── Shared/              _Layout, _ValidationScriptsPartial, _ViewImports, _ViewStart
│
├── ViewModels/              ClienteViewModel, ProductoViewModel, FacturaListViewModel, ...
└── Program.cs
```

Los **ViewModels** evitan que las Razor Pages dependan directamente de las entidades de dominio o de los DTOs de aplicación, reforzando el principio de responsabilidad única entre la capa de presentación y las demás capas.

---

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local o remoto)
- Herramientas de EF Core: `dotnet tool install --global dotnet-ef` (si no las tienes)

---

## Instalación y puesta en marcha

1. **Clona el repositorio**
   ```bash
   git clone <url-del-repositorio>
   cd CommerceBilling
   ```

2. **Configura la cadena de conexión** en `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=TU_SERVIDOR;Database=CommerceBillingDb;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```
   > Ajusta `Server` según la configuración de tu equipo o servidor.

3. **Restaura los paquetes**
   ```bash
   dotnet restore
   ```

4. **Aplica las migraciones**
   ```bash
   dotnet ef migrations add InitialCreate   # si aún no existe la migración inicial
   dotnet ef database update
   ```
   Esto crea el esquema `COBL` con las tablas `Clientes`, `Productos`, `Facturas` y `LineasFactura`, junto con los datos semilla (seeders) para pruebas.

5. **Ejecuta la aplicación**
   ```bash
   dotnet run
   ```
   La aplicación quedará disponible en `https://localhost:{puerto}`.

---

## Flujo transaccional de facturación

1. El usuario abre **Facturas → Crear**.
2. Selecciona el cliente al cual se asociará la factura.
3. Agrega una o más líneas, cada una con un producto y una cantidad.
4. El sistema valida:
   - Que el **cliente** esté en estado `Activo`.
   - Que exista **stock suficiente** para cada producto solicitado.
5. El sistema calcula los totales:
   ```
   Subtotal        = Σ (Cantidad × PrecioUnitario)
   TotalImpuestos  = Σ (Subtotal_línea × 19%)
   TotalGeneral    = Subtotal + TotalImpuestos
   ```
6. La factura, sus líneas y el descuento de inventario se persisten como **una sola unidad transaccional**: si cualquier paso falla, la operación se revierte por completo.
7. Al **anular** una factura, el stock de cada producto involucrado se restituye automáticamente y la factura queda en estado `Anulada` (sin posibilidad de modificación posterior).

---

## Reglas de negocio

- El **NIT** de un cliente es único y no puede repetirse.
- No se puede emitir una factura a un cliente en estado `Inactivo` o `BloqueadoPorMora`.
- El **precio unitario** de un producto debe ser mayor que cero; el **stock** nunca puede ser negativo.
- No se puede facturar una cantidad superior al stock disponible.
- Una factura debe tener al menos una línea y su total debe ser mayor que cero.
- Una factura **anulada** no puede modificarse ni volver a anularse.
- El precio y el IVA de cada línea se registran como **snapshot** en el momento de la facturación: cambios posteriores en el catálogo de productos no alteran facturas ya emitidas.
- No se puede eliminar un producto o cliente que ya tenga facturas asociadas (restricción de integridad referencial).

---

## Datos de prueba (Seeders)

El proyecto incluye seeders (`ClienteSeeder`, `ProductoSeeder`, `FacturaSeeder`, `LineaFacturaSeeder`) que precargan datos de ejemplo al aplicar las migraciones, permitiendo validar el sistema sin necesidad de captura manual previa.

---

## Roadmap / mejoras futuras

- [ ] Generación de facturas en PDF.
- [ ] Autenticación y autorización por roles (administrador / facturador).
- [ ] Reportes analíticos con consultas SQL directas para grandes volúmenes de datos.
- [ ] Facturación electrónica (integración con proveedor autorizado).
- [ ] Paginación en los listados de Clientes, Productos e Historial.

---

## Autores

Proyecto desarrollado como Actividad de Componente Aplicado (ACA) para la asignatura **Arquitectura de Software** — Corporación Unificada Nacional de Educación Superior (CUN), Ingeniería de Sistemas, 2026.

- Jhonattan Halcón Casallas Felipe
- Juan Sebastián Muñoz Ordoñez

Docente: Alexander Calderón Martínez

---

## Licencia académica

Este proyecto fue desarrollado con fines académicos como parte del curso de Arquitectura de Software (51182 — Segundo Bloque — 26P02) de la CUN.
