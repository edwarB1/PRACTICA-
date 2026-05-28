using SistemaFacturacionMVC.Models;

namespace SistemaFacturacionMVC.Data;

public static class DbInitializer
{
    public static void Seed(FacturacionDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Tblcategorias.Any())
        {
            context.Tblcategorias.AddRange(
                new Tblcategoria { Nombre = "Electrónica", Descripcion = "Dispositivos y tecnología" },
                new Tblcategoria { Nombre = "Hogar", Descripcion = "Artículos para el hogar" },
                new Tblcategoria { Nombre = "Papelería", Descripcion = "Útiles de oficina" }
            );
            context.SaveChanges();
        }

        if (!context.Tblempleados.Any())
        {
            context.Tblempleados.AddRange(
                new Tblempleado { Nombre = "Edwar", Apellido = "Mosquera", Documento = "100100100", Telefono = "3001112233", Direccion = "Bogotá", Correo = "edwar@empresa.com", Cargo = "Administrador" },
                new Tblempleado { Nombre = "Pedro", Apellido = "López", Documento = "200200200", Telefono = "3102223344", Direccion = "Medellín", Correo = "pedro@empresa.com", Cargo = "Vendedor" }
            );
            context.SaveChanges();
        }

        if (!context.Tblclientes.Any())
        {
            context.Tblclientes.AddRange(
                new Tblcliente { Nombre = "Juan Pérez", Documento = "123456789", Telefono = "3001234567", Direccion = "Calle 10 #5-20", Correo = "juan@gmail.com" },
                new Tblcliente { Nombre = "María Gómez", Documento = "987654321", Telefono = "3017654321", Direccion = "Av 30 #12-45", Correo = "maria@gmail.com" }
            );
            context.SaveChanges();
        }

        if (!context.Tblproductos.Any())
        {
            var catElect = context.Tblcategorias.First(c => c.Nombre == "Electrónica").IdCategoria;
            var catHogar = context.Tblcategorias.First(c => c.Nombre == "Hogar").IdCategoria;

            context.Tblproductos.AddRange(
                new Tblproducto { Nombre = "Mouse inalámbrico", Descripcion = "Mouse óptico USB", Precio = 55000, Stock = 30, IdCategoria = catElect },
                new Tblproducto { Nombre = "Teclado mecánico", Descripcion = "Teclado RGB", Precio = 220000, Stock = 15, IdCategoria = catElect },
                new Tblproducto { Nombre = "Sartén antiadherente", Descripcion = "Sartén 24 cm", Precio = 78000, Stock = 25, IdCategoria = catHogar }
            );
            context.SaveChanges();
        }
    }
}
