using TallerLaptops.Web.Models;

namespace TallerLaptops.Web.Data;

/// <summary>
/// Carga datos de ejemplo la primera vez que se crea la base de datos.
/// Las fechas son relativas al día de hoy para que el dashboard siempre muestre información reciente.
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

        Venta V(Laptop laptop, int diasVenta, string cliente, string telefono, decimal precio,
                int garantia = 90, string pago = "Efectivo")
        {
            laptop.Estado = EstadoLaptop.Vendida;
            return new Venta
            {
                Laptop = laptop, Fecha = hoy.AddDays(-diasVenta), ClienteNombre = cliente,
                ClienteTelefono = telefono, PrecioVenta = precio, GarantiaDias = garantia, MetodoPago = pago
            };
        }

        var dell5490 = L("Dell", "Latitude 5490", "DL5490-7731", "Intel Core i5-8350U", 8, "256 GB SSD",
            170, 180, 320, "Subasta corporativa", EstadoLaptop.Disponible, ("Cambio de batería", 35));
        var hp840 = L("HP", "EliteBook 840 G5", "HP840-2290", "Intel Core i7-8650U", 16, "512 GB SSD",
            160, 240, 420, "Lote empresa", EstadoLaptop.Disponible, ("Cambio de pantalla", 70));
        var t480 = L("Lenovo", "ThinkPad T480", "LNT480-5521", "Intel Core i5-8250U", 16, "256 GB SSD",
            140, 210, 380, "Lote empresa", EstadoLaptop.Disponible, ("Teclado nuevo", 25));
        var x1 = L("Lenovo", "ThinkPad X1 Carbon G6", "LNX1-0098", "Intel Core i7-8550U", 16, "512 GB SSD",
            110, 350, 600, "Particular", EstadoLaptop.Disponible);
        var vivobook = L("Asus", "VivoBook 15", "AS15-4410", "AMD Ryzen 5 3500U", 8, "512 GB SSD",
            90, 150, 290, "Particular", EstadoLaptop.Disponible, ("Cambio de HDD a SSD + reinstalación", 40));
        var aspire = L("Acer", "Aspire 5", "AC5-8812", "Intel Core i5-10210U", 8, "256 GB SSD",
            70, 170, 310, "Marketplace", EstadoLaptop.Disponible, ("Reparación de bisagra", 20));
        var mac = L("Apple", "MacBook Air 2017", "C02VX1ABJ1WK", "Intel Core i5", 8, "128 GB SSD",
            60, 260, 450, "Particular", EstadoLaptop.Disponible, ("Batería nueva", 60));
        var probook = L("HP", "ProBook 450 G6", "HP450-1177", "Intel Core i5-8265U", 8, "256 GB SSD",
            45, 160, 300, "Subasta corporativa", EstadoLaptop.Disponible);
        var xps = L("Dell", "XPS 13 9370", "DLXPS-3344", "Intel Core i7-8550U", 16, "512 GB SSD",
            30, 380, 650, "Particular", EstadoLaptop.Disponible, ("Limpieza y pasta térmica", 10));
        var ideapad = L("Lenovo", "IdeaPad 330", "LNIP330-6620", "Intel Core i3-8130U", 8, "1 TB HDD",
            100, 90, 190, "Marketplace", EstadoLaptop.Disponible, ("Ampliación de RAM a 8 GB", 25));
        var toshiba = L("Toshiba", "Satellite C55", "TS-C55-9081", "Intel Core i3-5005U", 4, "500 GB HDD",
            75, 60, 150, "Marketplace", EstadoLaptop.Disponible);
        var pavilion = L("HP", "Pavilion 15", "HPPV15-4432", "AMD Ryzen 7 5700U", 16, "512 GB SSD",
            8, 280, 480, "Particular", EstadoLaptop.EnReparacion, ("Conector de carga", 45));
        var inspiron = L("Dell", "Inspiron 15 3000", "DLINS-7810", "Intel Core i5-1035G1", 8, "256 GB SSD",
            3, 120, 260, "Marketplace", EstadoLaptop.EnReparacion);

        db.Laptops.AddRange(dell5490, hp840, t480, x1, vivobook, aspire, mac, probook, xps,
            ideapad, toshiba, pavilion, inspiron);

        var ventaX1 = V(x1, 80, "Ana Torres", "555-0142", 590, pago: "Transferencia");
        ventaX1.Reclamos.Add(new ReclamoGarantia
        {
            Fecha = hoy.AddDays(-30), Descripcion = "La batería no carga al 100%. Se recalibró y se actualizó BIOS.",
            CostoAtencion = 15, Resuelto = true
        });

        db.Ventas.AddRange(
            V(dell5490, 150, "Carlos Pérez", "555-0101", 330),
            V(hp840, 120, "María González", "555-0117", 430, pago: "Tarjeta"),
            V(t480, 95, "Jorge Ramírez", "555-0123", 370),
            ventaX1,
            V(vivobook, 60, "Luis Fernández", "555-0156", 280, garantia: 60),
            V(aspire, 40, "Patricia Díaz", "555-0168", 300, pago: "Tarjeta"),
            V(mac, 20, "Roberto Sánchez", "555-0175", 470, pago: "Transferencia"),
            V(probook, 0, "Laura Medina", "555-0189", 295));

        ServicioReparacion S(int diasIngreso, string cliente, string tel, string equipo, string problema,
                             string? diagnostico, decimal repuestos, decimal cobrado, EstadoServicio estado,
                             int? diasEntrega = null) => new()
        {
            FechaIngreso = hoy.AddDays(-diasIngreso), ClienteNombre = cliente, ClienteTelefono = tel,
            Equipo = equipo, Problema = problema, Diagnostico = diagnostico, CostoRepuestos = repuestos,
            PrecioCobrado = cobrado, Estado = estado,
            FechaEntrega = diasEntrega is { } d ? hoy.AddDays(-d) : null
        };

        db.Servicios.AddRange(
            S(130, "Miguel Ángel Ruiz", "555-0201", "Lenovo IdeaPad 320", "No enciende",
              "Puerto de carga dañado, reemplazado", 15, 45, EstadoServicio.Entregado, 127),
            S(100, "Sofía Castro", "555-0202", "HP 240 G7", "Pantalla rota",
              "Reemplazo de pantalla 14\"", 55, 95, EstadoServicio.Entregado, 97),
            S(75, "Logística Sur S.A.", "555-0203", "Dell Vostro 3400 (3 equipos)", "Mantenimiento preventivo",
              "Limpieza interna y pasta térmica a los 3 equipos", 10, 75, EstadoServicio.Entregado, 74),
            S(50, "Daniel Morales", "555-0204", "MacBook Pro 2015", "Teclado no responde",
              "Cambio de teclado completo", 70, 140, EstadoServicio.Entregado, 45),
            S(25, "Carmen Vega", "555-0205", "Asus X515", "Muy lenta",
              "Cambio a SSD de 480 GB + instalación de Windows", 35, 80, EstadoServicio.Entregado, 23),
            S(12, "Pedro Gómez", "555-0206", "Acer Nitro 5", "Se calienta y se apaga",
              "Limpieza de ventiladores y pasta térmica", 8, 40, EstadoServicio.Entregado, 0),
            S(4, "Elena Navarro", "555-0207", "Lenovo V15", "Virus / ventanas emergentes",
              "Respaldo de datos en curso", 0, 30, EstadoServicio.EnProceso),
            S(2, "Lucía Herrera", "555-0208", "Dell Inspiron 14", "No carga",
              "Cargador defectuoso, se vende cargador nuevo", 20, 45, EstadoServicio.Listo),
            S(1, "Andrés Ortiz", "555-0209", "HP Envy x360", "Bisagra rota", null, 0, 0, EstadoServicio.Recibido));

        db.SaveChanges();
    }
}
