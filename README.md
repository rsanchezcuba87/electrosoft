# ⚡ Electrosoft: sistema de gestión del taller

Aplicación web para gestionar **Electrosoft**, un taller de La Habana (Cuba) de **compra, reparación y venta de laptops usadas**.
La hice a partir de la experiencia real de llevar mi propio taller. Resuelve lo que yo controlaba a mano: cuánto dinero tengo
invertido en stock, cuánto gané realmente con cada equipo (contando reparaciones y garantías), qué garantías están por vencer
y el historial de cada cliente.

**Stack:** ASP.NET Core MVC (.NET 11) · Entity Framework Core · PostgreSQL · ASP.NET Core Identity · NLog · Bootstrap 5 · xUnit

---

## Funcionalidades

| Módulo | Qué hace |
|---|---|
| **Panel** | Ganancia, ingresos y margen del mes (ventas + servicios). Capital invertido en stock, ganancia potencial, resumen de los últimos 6 meses, garantías por vencer, stock que lleva más de 60 días sin venderse y acciones rápidas. |
| **Laptops** | Registro de laptops compradas (specs, serie, proveedor, precio). Ciclo de estados *En reparación → Disponible → Vendida*. Historial de reparaciones por equipo, que suman al costo real. Búsqueda y filtros. **Fotos** por laptop (galería, foto principal, subida desde PC o móvil con reducción automática de tamaño) y **catálogo** de laptops en venta. Las reparaciones pueden usar una pieza del inventario, que se descuenta del stock. |
| **Piezas** | Inventario de repuestos por tipo: memorias RAM (capacidad, DDR3/DDR3L/DDR4/DDR5, velocidad), discos (capacidad, HDD/SSD SATA, M.2 SATA, M.2 NVMe), pantallas (tamaño, panel, resolución, conector), cargadores (potencia, conector) y otras. Stock con botones +/−, aviso de stock bajo, precio de compra y de venta (editable desde la lista), ganancia por unidad y valor total del inventario. |
| **Ventas** | Venta de laptops disponibles con cliente, método de pago (efectivo, Zelle, transferencia, tarjeta) y garantía. Cálculo automático de la ganancia neta. Anulación de ventas (devolución), que devuelve la laptop al inventario. |
| **Garantías** | Vista unificada de garantías de ventas y de servicios: *Vigente / Por vencer (≤ 15 días) / Vencida*. Registro de reclamos; su costo se descuenta de la ganancia de la venta. |
| **Servicios** | Reparaciones a equipos de clientes, con flujo *Recibido → En proceso → Listo → Entregado*, costo de repuestos, precio cobrado y garantía desde la entrega. Las piezas del inventario usadas se descuentan del stock y suman su costo y su precio automáticamente. |
| **Clientes** | Alta, edición y baja de clientes, con ficha e historial de compras y reparaciones y total gastado. Al vender o recibir un equipo se elige un cliente existente o se da de alta automáticamente, sin duplicados (se detectan por teléfono). |
| **Usuarios** | Inicio de sesión con roles *Dueño* y *Técnico*. Gestión de usuarios, desactivación y cambio de contraseña. |

### Reglas de negocio

- **Costo real de una laptop** = precio de compra + suma de sus reparaciones.
- **Ganancia de una venta** = precio de venta − costo real − costos de atención de garantía.
- **Ganancia de un servicio** = precio cobrado − repuestos. Cuenta como ingreso en el mes en que se **entrega**.
- Solo se pueden vender laptops en estado *Disponible*. Una laptop vendida no se puede eliminar; primero hay que anular la venta.
- El número de serie no se puede repetir, y dos clientes no pueden tener el mismo teléfono.
- Un cliente con compras o servicios no se puede dar de baja, para no perder el historial.
- Los precios están en dólares (USD).

### Seguridad

- **Todas las páginas exigen iniciar sesión** (ASP.NET Core Identity, contraseñas guardadas con hash).
- **Roles:** el *Dueño* puede hacerlo todo. El *Técnico* trabaja con inventario, ventas, servicios y clientes, pero no puede
  borrar registros, anular ventas ni gestionar usuarios (se valida en el servidor, no solo ocultando botones).
- **Bloqueo** de la cuenta durante 5 minutos tras 5 intentos fallidos.
- Cookie de sesión `HttpOnly` y `SameSite=Strict`, con caducidad de 8 horas. Al desactivar un usuario o cambiar su contraseña,
  sus sesiones abiertas caducan en un minuto.
- Siempre queda al menos un dueño activo, y nadie puede desactivarse ni eliminarse a sí mismo.
- Validación antiforgery global en todos los POST, `[Bind]` con lista explícita de campos para evitar *overposting*, y
  validación en cliente y servidor.
- La contraseña de la base de datos no está en el código: se guarda con `dotnet user-secrets`.
- **Fotos:** se valida el contenido real del archivo (JPEG, PNG o WebP), no la extensión; máximo 8 MB por foto y 12 por laptop; solo se sirven con sesión iniciada.

### Logs y auditoría (NLog)

Los logs se guardan en `src/TallerLaptops.Web/logs/`, con un archivo por día:

| Archivo | Contenido |
|---|---|
| `auditoria-AAAA-MM-DD.log` | Quién hizo qué y desde qué IP: inicios y cierres de sesión, intentos fallidos, ventas registradas o anuladas, altas y bajas de clientes, usuarios creados o desactivados... |
| `errores-AAAA-MM-DD.log` | Advertencias y errores, con la URL de la petición. |
| `electrosoft-AAAA-MM-DD.log` | Registro general. |

La configuración está en [`nlog.config`](src/TallerLaptops.Web/nlog.config).

## Cómo ejecutarlo

Requisitos: [.NET SDK 11](https://dotnet.microsoft.com/download) y [PostgreSQL](https://www.postgresql.org/download/).

1. Crea una base de datos vacía llamada `taller` (por ejemplo, desde pgAdmin).
2. Guarda la cadena de conexión con tu contraseña de PostgreSQL:
   ```bash
   dotnet user-secrets set "ConnectionStrings:Taller" "Host=localhost;Port=5432;Database=taller;Username=postgres;Password=TU_CONTRASEÑA" --project src/TallerLaptops.Web
   ```
3. Arranca la aplicación con **F5** en VS Code, con doble clic en `lanzadores/Ejecutar.bat`, o así:
   ```bash
   dotnet run --project src/TallerLaptops.Web --urls http://localhost:5199
   ```
4. Abre http://localhost:5199. La primera vez, el sistema pide **crear la cuenta del dueño**.

Al arrancar se crean las tablas y se cargan **datos de ejemplo** ambientados en La Habana (18 laptops, 10 ventas, 14 servicios,
23 clientes) con fechas relativas al día actual, así que el panel siempre muestra información. Los datos de ejemplo solo se
cargan si la base está vacía.

### Formas de arrancarlo

| Lanzador | Para qué |
|---|---|
| `lanzadores/Ejecutar.bat` / F5 «Electrosoft» | Solo en este equipo (`http://localhost:5199`). |
| `lanzadores/Ejecutar en red.bat` / F5 «red local / móvil» | Desde otros dispositivos del mismo WiFi (o de la misma red de [Tailscale](https://tailscale.com)). Requiere permitir el puerto 5199 en el firewall. |
| `lanzadores/Compartir por internet.bat` | Demo pública temporal con HTTPS mediante un túnel rápido de Cloudflare (`cloudflared`). Genera una dirección `https://….trycloudflare.com` que deja de funcionar al cerrar la ventana. |

Cuando la web se usa a través del túnel, la aplicación toma la IP real del visitante de `X-Forwarded-For`
(solo si la petición llega desde localhost, es decir, desde `cloudflared`), así que la auditoría registra
quién entra, y la cuenta inicial del dueño nunca se puede crear a través del túnel.

### Tests

```bash
dotnet test
```

37 tests unitarios sobre el cálculo de ganancias, márgenes, estados de garantía (incluidos los casos límite), los reportes,
la detección de peticiones locales (protección de la cuenta inicial) y la validación de fotos subidas.

## Estructura

Sigue el patrón **MVC** (Modelo – Vista – Controlador) con las carpetas estándar de ASP.NET Core,
y separa la lógica en servicios según su responsabilidad.

```
TallerLaptops/
├── src/TallerLaptops.Web/              La aplicación web
│   ├── Controllers/                    C de MVC: reciben cada petición y eligen la vista
│   │                                   (Home = panel, Laptops, Piezas, Ventas, Garantias, Servicios,
│   │                                    Clientes, Cuenta = login, Usuarios)
│   ├── Models/                         M de MVC: entidades guardadas en la base de datos
│   │                                   (Laptop, FotoLaptop, Reparacion, Pieza, PiezaServicio, Venta,
│   │                                    ReclamoGarantia, ServicioReparacion, Cliente, Usuario)
│   ├── Views/                          V de MVC: páginas Razor (.cshtml), una carpeta por controlador
│   │   └── Shared/                     Plantilla común (_Layout), login y piezas reutilizables
│   ├── ViewModels/                     Datos preparados para una vista concreta (panel, garantías, cuenta, error)
│   ├── Services/
│   │   ├── ReglasNegocio/              Cálculos puros, sin base de datos y con tests:
│   │   │                               CalculadoraGanancias, GarantiaHelper, Reportes
│   │   ├── Consultas/                  Consultas a la base de datos reutilizables:
│   │   │                               ClientesService, PiezasService, GarantiaQueries
│   │   └── Seguridad/                  Auditoria, Imagenes (validación de fotos), RedLocal,
│   │                                   ErroresIdentityEs (mensajes de login en español)
│   ├── Data/                           TallerContext (EF Core + Identity), datos de ejemplo
│   │   └── Migrations/                 Historial de cambios de la base de datos
│   ├── Helpers/                        Ayudas para las vistas: formatos (Ui), iconos SVG, roles
│   ├── wwwroot/                        Archivos públicos: estilos, JavaScript, logo
│   ├── Program.cs                      Arranque y configuración (base de datos, login, logs)
│   ├── appsettings.json                Configuración (sin contraseñas)
│   └── nlog.config                     Configuración de logs
├── tests/TallerLaptops.Tests/          Tests unitarios (xUnit)
├── lanzadores/                         Ejecutar.bat, Ejecutar en red.bat, Compartir por internet.bat
└── .vscode/                            Configuración para ejecutar con F5 en VS Code
```

## Decisiones técnicas

- **Lógica de negocio separada y testeable:** los cálculos viven en funciones puras dentro de `Services/`,
  sin depender de la base de datos ni de `DateTime.Now`, porque reciben la fecha "hoy" como parámetro.
- **PostgreSQL con EF Core (Npgsql) y migraciones.** Al arrancar se aplican las migraciones pendientes
  (`Data/Migrations`), así que la estructura de la base de datos se actualiza sin perder datos.
  Para un cambio en el modelo: `dotnet ef migrations add NombreDelCambio --project src/TallerLaptops.Web --output-dir Data/Migrations`
  (la herramienta `dotnet-ef` está en el manifiesto local: `dotnet tool restore`).
  Las fechas se guardan sin zona horaria (`timestamp without time zone`).
- **Clientes como entidad propia,** pero la venta y el servicio conservan también una copia del nombre y el teléfono,
  para que el dato histórico no cambie si se edita la ficha del cliente.
- **Primer usuario sin contraseñas en el código:** mientras no existe ningún usuario, la aplicación muestra una pantalla
  para crear la cuenta del dueño.
- **Integridad:** relación 1 a 1 laptop–venta y cliente–ventas/servicios con `DeleteBehavior.Restrict`, y estados como texto
  en la base de datos para que sea legible.
- Interfaz en español con cultura `es-MX` (moneda `$`, fechas `dd/MM/yyyy`).

## Créditos de las fotos de ejemplo

Las fotos de ejemplo de las laptops son de [Wikimedia Commons](https://commons.wikimedia.org) con licencias libres
(CC0, CC BY y CC BY-SA). Cada foto muestra en la web su autor, su licencia y un enlace a su página de origen. Cuando la
foto no es exactamente del mismo modelo, se indica como «foto de referencia».

## Posibles mejoras

- HTTPS y despliegue en un servidor si se usa fuera de la red del taller.
- Página de historial de actividad dentro de la web (hoy la auditoría está en archivos).
- Exportar reportes a Excel o PDF, y gráficos en el panel.
- Gestión de repuestos con stock propio.
