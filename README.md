# 💻 Taller de Laptops: sistema de gestión

Aplicación web para gestionar un taller de **compra, reparación y venta de laptops usadas**.
La hice a partir de la experiencia real de llevar mi propio taller. Resuelve lo que yo controlaba
a mano: cuánto dinero tengo invertido en stock, cuánto gané realmente con cada equipo (contando
reparaciones y garantías) y qué garantías están por vencer.

**Stack:** ASP.NET Core MVC (.NET 11) · Entity Framework Core · SQLite · Bootstrap 5 · xUnit

---

## Funcionalidades

| Módulo | Qué hace |
|---|---|
| **Dashboard** | Ganancia, ingresos y margen del mes (ventas + servicios). Capital invertido en stock, ganancia potencial, resumen de los últimos 6 meses, garantías por vencer y stock que lleva más de 60 días sin venderse. |
| **Inventario** | Registro de laptops compradas (specs, serie, proveedor, precio). Ciclo de estados *En reparación → Disponible → Vendida*. Historial de reparaciones por equipo, que suman al costo real. Búsqueda y filtros. |
| **Ventas** | Venta de laptops disponibles con datos del cliente, método de pago y garantía. Cálculo automático de la ganancia neta. Anulación de ventas (devolución), que devuelve la laptop al inventario. |
| **Garantías** | Vista unificada de garantías de ventas y de servicios: *Vigente / Por vencer (≤ 15 días) / Vencida*. Registro de reclamos de garantía; su costo se descuenta de la ganancia de la venta. |
| **Servicios** | Reparaciones a equipos de clientes, con flujo *Recibido → En proceso → Listo → Entregado*, costo de repuestos, precio cobrado y garantía desde la entrega. |

### Reglas de negocio

- **Costo real de una laptop** = precio de compra + suma de sus reparaciones.
- **Ganancia de una venta** = precio de venta − costo real − costos de atención de garantía.
- **Ganancia de un servicio** = precio cobrado − repuestos. Cuenta como ingreso en el mes en que se **entrega**.
- Solo se pueden vender laptops en estado *Disponible*. Una laptop vendida no se puede eliminar; primero hay que anular la venta.
- El número de serie no se puede repetir.

## Cómo ejecutarlo

Requisito: [.NET SDK 11](https://dotnet.microsoft.com/download).

```bash
git clone <url-del-repo>
cd TallerLaptops
dotnet run --project src/TallerLaptops.Web
```

Abre la URL que aparece en consola (por ejemplo `http://localhost:5xxx`).

La base de datos SQLite (`taller.db`) se crea sola al arrancar y se carga con **datos de ejemplo**
(13 laptops, 8 ventas, 9 servicios) con fechas relativas al día actual, así que el dashboard siempre
muestra información. Para empezar de cero, borra `src/TallerLaptops.Web/taller.db`.

### Tests

```bash
dotnet test
```

20 tests unitarios sobre el cálculo de ganancias, márgenes, estados de garantía (incluidos los
casos límite) y los reportes mensuales.

## Estructura

```
src/TallerLaptops.Web
├── Controllers/     Home (dashboard), Laptops, Ventas, Garantias, Servicios
├── Models/          Entidades: Laptop, Reparacion, Venta, ReclamoGarantia, ServicioReparacion
├── Data/            TallerContext (EF Core) y datos iniciales
├── Services/        Lógica de negocio pura: CalculadoraGanancias, GarantiaHelper, Reportes
├── ViewModels/      Modelos para el dashboard y el listado de garantías
├── Helpers/         Formato de moneda, fechas y estados para las vistas
└── Views/
tests/TallerLaptops.Tests   Tests unitarios (xUnit)
```

## Decisiones técnicas

- **Lógica de negocio separada y testeable:** los cálculos viven en funciones puras dentro de `Services/`,
  sin depender de la base de datos ni de `DateTime.Now`, porque reciben la fecha "hoy" como parámetro.
  Así se prueban de forma directa.
- **SQLite** para que el proyecto se ejecute sin instalar nada. Cambiar a SQL Server sería cambiar
  `UseSqlite` por `UseSqlServer` y la cadena de conexión.
- **Seguridad básica en formularios:** validación antiforgery global en todos los POST, `[Bind]` con
  lista explícita de campos para evitar *overposting*, y validación en cliente y servidor.
- **Integridad:** relación 1 a 1 laptop–venta con `DeleteBehavior.Restrict`, y estados como texto en la
  base de datos para que sea legible.
- Interfaz en español con cultura `es-MX` (moneda `$`, fechas `dd/MM/yyyy`).

## Posibles mejoras

- Autenticación con ASP.NET Core Identity (roles: dueño / técnico).
- Migraciones de EF Core en lugar de `EnsureCreated`.
- Exportar reportes a Excel o PDF, y gráficos en el dashboard.
- Gestión de repuestos con stock propio.
- API REST para una app móvil.
