using TallerLaptops.Web.Models;

namespace TallerLaptops.Web.Data;

/// <summary>
/// Carga datos de ejemplo la primera vez que se crea la base de datos.
/// Ambientados en Electrosoft, un taller de La Habana (Cuba); los precios están en dólares (USD).
/// Las fechas son relativas al día de hoy para que el panel siempre muestre información reciente.
/// </summary>
public static class DatosIniciales
{
    public static void Sembrar(TallerContext db)
    {
        if (db.Laptops.Any() || db.Servicios.Any()) return;

        var hoy = DateTime.Today;

        Laptop L(string marca, string modelo, string serie, string cpu, int ram, string disco,
                 int diasCompra, decimal compra, decimal sugerido, string proveedor,
                 EstadoLaptop estado, params (string desc, decimal costo)[] reparaciones) => new()
        {
            Marca = marca, Modelo = modelo, NumeroSerie = serie, Procesador = cpu, RamGb = ram,
            Almacenamiento = disco, FechaCompra = hoy.AddDays(-diasCompra), PrecioCompra = compra,
            PrecioVentaSugerido = sugerido, Proveedor = proveedor, Estado = estado,
            Reparaciones = reparaciones
                .Select((r, i) => new Reparacion
                {
                    Descripcion = r.desc, Costo = r.costo, Fecha = hoy.AddDays(-diasCompra + 3 + i)
                })
                .ToList()
        };

        // Fichas de clientes: se crean al primer uso y se reutilizan si el cliente vuelve.
        var direcciones = new Dictionary<string, string>
        {
            ["Osmany Castillo Rivero"] = "Cerro",
            ["Dayana Fernández Leyva"] = "Vedado, Plaza de la Revolución",
            ["Yoandry Martínez Soto"] = "Alamar, Habana del Este",
            ["Yanelis Rodríguez Pérez"] = "Miramar, Playa",
            ["Yusleidy Pérez Cabrera"] = "Santos Suárez, 10 de Octubre",
            ["Reinier Hernández Gómez"] = "Centro Habana",
            ["Ernesto Valdés Morales"] = "Nuevo Vedado",
            ["Lisandra Díaz Hechavarría"] = "La Víbora, 10 de Octubre",
            ["MIPYME DiseñaCuba S.R.L."] = "Calle 23, Vedado",
            ["Alejandro Suárez Benítez"] = "Marianao",
            ["Paladar La Esquina (Vedado)"] = "Calle 17, Vedado",
            ["Escuela de Idiomas Habana Vieja"] = "Calle Obispo, Habana Vieja",
        };
        var clientes = new Dictionary<string, Cliente>();
        Cliente C(string nombre, string? telefono, int diasDesdeVisita)
        {
            var fecha = hoy.AddDays(-diasDesdeVisita);
            if (!clientes.TryGetValue(nombre, out var cliente))
            {
                cliente = new Cliente
                {
                    Nombre = nombre, Telefono = telefono, FechaAlta = fecha,
                    Direccion = direcciones.GetValueOrDefault(nombre)
                };
                clientes[nombre] = cliente;
            }
            if (fecha < cliente.FechaAlta) cliente.FechaAlta = fecha;
            return cliente;
        }

        Venta V(Laptop laptop, int diasVenta, string cliente, string telefono, decimal precio,
                int garantia = 90, string pago = "Efectivo")
        {
            laptop.Estado = EstadoLaptop.Vendida;
            return new Venta
            {
                Laptop = laptop, Fecha = hoy.AddDays(-diasVenta), Cliente = C(cliente, telefono, diasVenta),
                ClienteNombre = cliente, ClienteTelefono = telefono, PrecioVenta = precio,
                GarantiaDias = garantia, MetodoPago = pago
            };
        }

        // ---------- Inventario: laptops compradas para revender ----------
        var dell5490 = L("Dell", "Latitude 5490", "DL5490-7731", "Intel Core i5-8350U", 8, "256 GB SSD",
            175, 170, 310, "Mula desde Miami", EstadoLaptop.Disponible, ("Batería nueva", 35));
        var hp840 = L("HP", "EliteBook 840 G5", "HP840-2290", "Intel Core i7-8650U", 16, "512 GB SSD",
            165, 230, 410, "Importación Panamá", EstadoLaptop.Disponible, ("Cambio de pantalla", 70));
        var t480 = L("Lenovo", "ThinkPad T480", "LNT480-5521", "Intel Core i5-8250U", 16, "256 GB SSD",
            150, 200, 370, "Importación Panamá", EstadoLaptop.Disponible, ("Teclado nuevo", 25));
        var x1 = L("Lenovo", "ThinkPad X1 Carbon G6", "LNX1-0098", "Intel Core i7-8550U", 16, "512 GB SSD",
            120, 340, 590, "Particular (Miramar)", EstadoLaptop.Disponible);
        var vivobook = L("Asus", "VivoBook 15", "AS15-4410", "AMD Ryzen 5 3500U", 8, "512 GB SSD",
            105, 140, 280, "Revolico", EstadoLaptop.Disponible, ("Cambio de HDD a SSD + reinstalación", 40));
        var aspire = L("Acer", "Aspire 5", "AC5-8812", "Intel Core i5-10210U", 8, "256 GB SSD",
            85, 160, 300, "Revolico", EstadoLaptop.Disponible, ("Bisagra reparada", 20));
        var mac = L("Apple", "MacBook Air 2017", "C02VX1ABJ1WK", "Intel Core i5", 8, "128 GB SSD",
            70, 250, 440, "Particular (Vedado)", EstadoLaptop.Disponible, ("Batería nueva", 60));
        var probook = L("HP", "ProBook 450 G6", "HP450-1177", "Intel Core i5-8265U", 8, "256 GB SSD",
            55, 150, 290, "Mula desde Miami", EstadoLaptop.Disponible);
        var legion = L("Lenovo", "Legion 5", "LNLG5-2207", "AMD Ryzen 7 4800H", 16, "512 GB SSD",
            40, 480, 780, "Importación Panamá", EstadoLaptop.Disponible, ("Limpieza y pasta térmica", 10));
        var latitude7400 = L("Dell", "Latitude 7400", "DL7400-5560", "Intel Core i7-8665U", 16, "512 GB SSD",
            25, 260, 460, "Lote MIPYME (Centro Habana)", EstadoLaptop.Disponible);

        // Siguen en stock
        var xps = L("Dell", "XPS 13 9370", "DLXPS-3344", "Intel Core i7-8550U", 16, "512 GB SSD",
            35, 370, 640, "Particular (Miramar)", EstadoLaptop.Disponible, ("Limpieza y pasta térmica", 10));
        var ideapad = L("Lenovo", "IdeaPad 330", "LNIP330-6620", "Intel Core i3-8130U", 8, "1 TB HDD",
            110, 85, 180, "Revolico", EstadoLaptop.Disponible, ("Ampliación de RAM a 8 GB", 25));
        var toshiba = L("Toshiba", "Satellite C55", "TS-C55-9081", "Intel Core i3-5005U", 4, "500 GB HDD",
            80, 55, 140, "Particular (Playa)", EstadoLaptop.Disponible);
        var t470 = L("Lenovo", "ThinkPad T470", "LNT470-8843", "Intel Core i5-7300U", 8, "256 GB SSD",
            20, 150, 280, "Lote MIPYME (Centro Habana)", EstadoLaptop.Disponible, ("Batería nueva", 30));
        var hp250 = L("HP", "250 G8", "HP250-3391", "Intel Core i5-1135G7", 8, "256 GB SSD",
            15, 210, 360, "Mula desde Miami", EstadoLaptop.Disponible);
        var pavilion = L("HP", "Pavilion 15", "HPPV15-4432", "AMD Ryzen 7 5700U", 16, "512 GB SSD",
            9, 270, 470, "Particular (Vedado)", EstadoLaptop.EnReparacion, ("Conector de carga", 45));
        var inspiron = L("Dell", "Inspiron 15 3000", "DLINS-7810", "Intel Core i5-1035G1", 8, "256 GB SSD",
            4, 115, 250, "Revolico", EstadoLaptop.EnReparacion);
        var macPro = L("Apple", "MacBook Pro 2019 13\"", "C02ZP4MDLVDL", "Intel Core i5", 8, "256 GB SSD",
            2, 380, 620, "Mula desde Miami", EstadoLaptop.EnReparacion);

        db.Laptops.AddRange(dell5490, hp840, t480, x1, vivobook, aspire, mac, probook, legion, latitude7400,
            xps, ideapad, toshiba, t470, hp250, pavilion, inspiron, macPro);

        // ---------- Ventas ----------
        var ventaX1 = V(x1, 90, "Yanelis Rodríguez Pérez", "+53 5234 1187", 580, pago: "Zelle");
        ventaX1.Reclamos.Add(new ReclamoGarantia
        {
            Fecha = hoy.AddDays(-45), Descripcion = "No cargaba después de un apagón. Se cambió el cargador.",
            CostoAtencion = 18, Resuelto = true
        });

        var ventaAspire = V(aspire, 50, "Reinier Hernández Gómez", "+53 5381 9046", 295);
        ventaAspire.Reclamos.Add(new ReclamoGarantia
        {
            Fecha = hoy.AddDays(-12), Descripcion = "Tecla Enter floja. Se ajustó el clip del teclado.",
            CostoAtencion = 0, Resuelto = true
        });

        db.Ventas.AddRange(
            V(dell5490, 160, "Osmany Castillo Rivero", "+53 5212 4470", 320),
            V(hp840, 130, "Dayana Fernández Leyva", "+53 5498 2236", 420, pago: "Zelle"),
            V(t480, 100, "Yoandry Martínez Soto", "+53 5367 0912", 360),
            ventaX1,
            V(vivobook, 70, "Yusleidy Pérez Cabrera", "+53 5274 6631", 270, garantia: 60),
            ventaAspire,
            V(mac, 32, "Ernesto Valdés Morales", "+53 5419 8805", 450, pago: "Zelle"),
            V(probook, 18, "Lisandra Díaz Hechavarría", "+53 5305 7714", 285, pago: "Transferencia"),
            V(legion, 8, "MIPYME DiseñaCuba S.R.L.", "+53 7832 4419", 760, garantia: 120, pago: "Transferencia"),
            V(latitude7400, 0, "Alejandro Suárez Benítez", "+53 5463 2290", 450));

        // ---------- Servicios: reparaciones a equipos de clientes ----------
        ServicioReparacion S(int diasIngreso, string cliente, string tel, string equipo, string problema,
                             string? diagnostico, decimal repuestos, decimal cobrado, EstadoServicio estado,
                             int? diasEntrega = null) => new()
        {
            FechaIngreso = hoy.AddDays(-diasIngreso), Cliente = C(cliente, tel, diasIngreso),
            ClienteNombre = cliente, ClienteTelefono = tel,
            Equipo = equipo, Problema = problema, Diagnostico = diagnostico, CostoRepuestos = repuestos,
            PrecioCobrado = cobrado, Estado = estado,
            FechaEntrega = diasEntrega is { } d ? hoy.AddDays(-d) : null
        };

        db.Servicios.AddRange(
            S(150, "Maykel Sánchez Ortiz", "+53 5223 9081", "Lenovo IdeaPad 320", "No enciende tras un apagón",
              "Pico de voltaje: fusible y conector de carga quemados, reemplazados", 15, 45, EstadoServicio.Entregado, 147),
            S(125, "Yudith Ramos Aguilar", "+53 5390 1172", "HP 240 G7", "Pantalla rota",
              "Reemplazo de pantalla 14\"", 55, 95, EstadoServicio.Entregado, 121),
            S(95, "Paladar La Esquina (Vedado)", "+53 7830 5521", "Dell Vostro 3400 (3 equipos)", "Mantenimiento preventivo",
              "Limpieza interna y pasta térmica a los 3 equipos", 10, 75, EstadoServicio.Entregado, 94),
            S(80, "Raúl Guerra Pupo", "+53 5487 3360", "MacBook Pro 2015", "Teclado no responde",
              "Le cayó café. Cambio de teclado completo", 70, 140, EstadoServicio.Entregado, 74),
            S(62, "Yaima Batista Núñez", "+53 5251 6608", "Asus X515", "Muy lenta",
              "Cambio a SSD de 480 GB + instalación de Windows", 35, 80, EstadoServicio.Entregado, 60),
            S(48, "Osmany Castillo Rivero", "+53 5212 4470", "Dell Latitude 5490 (comprada aquí)", "Se apaga sola",
              "Batería inflada, reemplazada", 40, 75, EstadoServicio.Entregado, 44),
            S(35, "Yanelis Rodríguez Pérez", "+53 5234 1187", "Lenovo V14 (de su hijo)", "No reconoce el WiFi",
              "Tarjeta WiFi dañada, reemplazada", 12, 35, EstadoServicio.Entregado, 33),
            S(22, "Rolando Pino Varela", "+53 5208 5517", "Acer Nitro 5", "Se calienta y se apaga jugando",
              "Limpieza de ventiladores y pasta térmica", 8, 40, EstadoServicio.Entregado, 20),
            S(14, "Dianelys Cruz Ortega", "+53 5375 2284", "Dell Latitude E7450", "No carga la batería",
              "Cargador quemado por el voltaje. Se vende cargador nuevo y protector", 22, 45, EstadoServicio.Entregado, 10),
            S(7, "Escuela de Idiomas Habana Vieja", "+53 7861 3390", "HP ProBook 440 (2 equipos)", "Virus y Windows muy lento",
              "Respaldo de datos, formateo e instalación de antivirus", 0, 60, EstadoServicio.Entregado, 0),
            S(5, "Yasmani Rojas Fonseca", "+53 5429 8851", "Lenovo ThinkPad E14", "Virus / ventanas emergentes",
              "Respaldo de datos en curso", 0, 30, EstadoServicio.EnProceso),
            S(3, "Liset Álvarez Mora", "+53 5263 1049", "Dell Inspiron 14", "Pantalla parpadea",
              "Cable flex de pantalla dañado, reemplazado. Lista para recoger", 18, 50, EstadoServicio.Listo),
            S(2, "Frank Delgado Iglesias", "+53 5338 7720", "Asus TUF F15", "No da imagen",
              "Esperando pieza: memoria RAM", 30, 70, EstadoServicio.EnProceso),
            S(1, "Odalys Vázquez Reyes", "+53 5491 0366", "HP Envy x360", "Bisagra rota", null, 0, 0, EstadoServicio.Recibido));

        // Cliente interesado que aún no ha comprado (se puede dar de baja).
        db.Clientes.Add(new Cliente
        {
            Nombre = "Marlon Quintana Ruiz", Telefono = "+53 5356 2218", Direccion = "Lawton, 10 de Octubre",
            FechaAlta = hoy.AddDays(-6), Notas = "Busca una laptop gamer de menos de $700. Avisarle cuando entre una."
        });

        db.SaveChanges();
    }

    /// <summary>
    /// Piezas de ejemplo. Se cargan una sola vez: cuando se crea la tabla de piezas (migración «Piezas»),
    /// así que si después se borran no vuelven a aparecer.
    /// </summary>
    public static void SembrarPiezas(TallerContext db)
    {
        if (db.Piezas.Any()) return;

        var hoy = DateTime.Today;
        const string mula = "Mula desde Miami", panama = "Importación Panamá", revolico = "Revolico",
                     desarme = "Desarmada de laptop del taller";

        Pieza Ram(string marca, int gb, TipoRam tipo, int mhz, int cantidad, decimal compra, decimal venta, string proveedor, int dias) => new()
        {
            Categoria = CategoriaPieza.Ram, Marca = marca, CapacidadGb = gb, TipoRam = tipo, VelocidadMhz = mhz,
            Descripcion = "SODIMM", Cantidad = cantidad, StockMinimo = 2, PrecioCompra = compra, PrecioVenta = venta,
            Proveedor = proveedor, FechaCompra = hoy.AddDays(-dias)
        };
        Pieza Disco(string marca, int gb, TipoDisco tipo, string? modelo, int cantidad, decimal compra, decimal venta, string proveedor, int dias) => new()
        {
            Categoria = CategoriaPieza.Disco, Marca = marca, CapacidadGb = gb, TipoDisco = tipo, Descripcion = modelo,
            Cantidad = cantidad, StockMinimo = 1, PrecioCompra = compra, PrecioVenta = venta,
            Proveedor = proveedor, FechaCompra = hoy.AddDays(-dias)
        };
        Pieza Pantalla(decimal pulgadas, TipoPantalla tipo, string resolucion, string conector, string? compatible,
                       int cantidad, decimal compra, decimal venta, int dias) => new()
        {
            Categoria = CategoriaPieza.Pantalla, Marca = "BOE", TamanoPulgadas = pulgadas, TipoPantalla = tipo,
            Resolucion = resolucion, Conector = conector, CompatibleCon = compatible, Cantidad = cantidad, StockMinimo = 1,
            PrecioCompra = compra, PrecioVenta = venta, Proveedor = panama, FechaCompra = hoy.AddDays(-dias)
        };
        Pieza Cargador(string marca, int watts, string conector, string compatible, int cantidad, decimal compra, decimal venta, int dias) => new()
        {
            Categoria = CategoriaPieza.Cargador, Marca = marca, PotenciaW = watts, Conector = conector, CompatibleCon = compatible,
            Cantidad = cantidad, StockMinimo = 2, PrecioCompra = compra, PrecioVenta = venta, Proveedor = mula,
            FechaCompra = hoy.AddDays(-dias), Notas = "Recomendar protector de voltaje al venderlo."
        };

        db.Piezas.AddRange(
            Ram("Kingston", 8, TipoRam.DDR4, 3200, 6, 14, 25, mula, 40),
            Ram("Crucial", 16, TipoRam.DDR4, 3200, 3, 28, 45, mula, 40),
            Ram("SK Hynix", 4, TipoRam.DDR3L, 1600, 5, 5, 12, desarme, 90),
            Ram("Samsung", 8, TipoRam.DDR3, 1600, 2, 7, 15, revolico, 75),
            Ram("Kingston", 16, TipoRam.DDR5, 4800, 1, 38, 60, panama, 12),

            Disco("Kingston", 480, TipoDisco.SsdSata, "A400", 4, 24, 40, mula, 35),
            Disco("Samsung", 512, TipoDisco.M2Nvme, "980", 3, 38, 60, panama, 20),
            Disco("Western Digital", 1000, TipoDisco.M2Nvme, "SN770", 1, 62, 95, panama, 20),
            Disco("Crucial", 256, TipoDisco.M2Sata, "MX500", 2, 18, 32, mula, 55),
            Disco("Toshiba", 500, TipoDisco.HddSata, null, 3, 6, 15, desarme, 100),

            Pantalla(15.6m, TipoPantalla.IPS, "FHD 1920x1080", "30 pines eDP", "Dell Latitude 5490, HP 250 G8", 2, 45, 80, 28),
            Pantalla(14m, TipoPantalla.IPS, "FHD 1920x1080", "30 pines eDP", "ThinkPad T480, T470", 1, 50, 90, 28),
            Pantalla(15.6m, TipoPantalla.TN, "HD 1366x768", "30 pines eDP", "IdeaPad 330, HP 240 G7", 3, 30, 55, 60),
            Pantalla(13.3m, TipoPantalla.IpsTactil, "FHD 1920x1080", "40 pines eDP", "HP Envy x360", 0, 70, 120, 70),

            Cargador("Dell", 65, "Punta 4.5 mm (HP/Dell)", "Dell Latitude / Inspiron", 4, 9, 20, 30),
            Cargador("Lenovo", 65, "Rectangular (Lenovo)", "ThinkPad T470, T480, IdeaPad", 3, 9, 20, 30),
            Cargador("HP", 45, "Punta 4.5 mm (HP/Dell)", "HP 240, 250, ProBook", 1, 8, 18, 30),
            Cargador("Genérico", 65, "USB-C", "Cualquier laptop con carga USB-C", 5, 10, 22, 15),

            new Pieza
            {
                Categoria = CategoriaPieza.Otra, Marca = "Dell", Descripcion = "Batería 42 Wh (3 celdas) Latitude 5490",
                Cantidad = 2, StockMinimo = 1, PrecioCompra = 22, PrecioVenta = 40, Proveedor = mula, FechaCompra = hoy.AddDays(-25)
            },
            new Pieza
            {
                Categoria = CategoriaPieza.Otra, Marca = "Lenovo", Descripcion = "Teclado en español ThinkPad T480",
                CompatibleCon = "ThinkPad T480, T470", Cantidad = 1, StockMinimo = 1, PrecioCompra = 15, PrecioVenta = 30,
                Proveedor = panama, FechaCompra = hoy.AddDays(-45)
            },
            new Pieza
            {
                Categoria = CategoriaPieza.Otra, Descripcion = "Pasta térmica Arctic MX-4 (4 g)",
                Cantidad = 6, StockMinimo = 2, PrecioCompra = 4, PrecioVenta = 8, Proveedor = mula, FechaCompra = hoy.AddDays(-50)
            });

        db.SaveChanges();
    }
}
