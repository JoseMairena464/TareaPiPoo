using System;
using System.Collections.Generic;

namespace ECommerce
{
    public interface IPago
    {
        bool ProcesarPago(Orden orden);
    }

    public class PagoConTarjeta : IPago
    {
        public string NumeroTarjeta { get; set; }
        public string FechaVencimiento { get; set; }
        public string Cvv { get; set; }

        public bool ProcesarPago(Orden orden)
        {
            Console.WriteLine("Procesando pago con tarjeta...");
            return true;
        }
    }

    public class PagoConTransferencia : IPago
    {
        public string CuentaBancaria { get; set; }

        public bool ProcesarPago(Orden orden)
        {
            Console.WriteLine("Procesando pago por transferencia...");
            return true;
        }
    }

    public class PagoConPuntos : IPago
    {
        public int PuntosDisponibles { get; set; }

        public bool ProcesarPago(Orden orden)
        {
            int totalComoEntero = (int)Math.Ceiling(orden.Total);
            if (PuntosDisponibles >= totalComoEntero)
            {
                Console.WriteLine("Procesando pago con puntos...");
                PuntosDisponibles -= totalComoEntero;
                return true;
            }
            else
            {
                Console.WriteLine("No hay suficientes puntos.");
                return false;
            }
        }
    }

    public abstract class Producto
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public string Categoria { get; set; }
        public decimal? Descuento { get; set; }

        public abstract decimal CalcularPrecioFinal();
    }

    public class ProductoFisico : Producto
    {
        public decimal Peso { get; set; }

        public override decimal CalcularPrecioFinal()
        {
            decimal precioFinal = Precio * 1.16m;
            if (Descuento.HasValue)
            {
                precioFinal -= precioFinal * Descuento.Value;
            }
            return precioFinal;
        }
    }

    public class ProductoDigital : Producto
    {
        public override decimal CalcularPrecioFinal()
        {
            decimal precioFinal = Precio;
            if (Descuento.HasValue)
            {
                precioFinal -= precioFinal * Descuento.Value;
            }
            return precioFinal;
        }
    }

    public class Carrito
    {
        public List<Producto> Productos { get; private set; }

        public Carrito()
        {
            Productos = new List<Producto>();
        }

        public void AgregarProducto(Producto producto)
        {
            Productos.Add(producto);
        }

        public void EliminarProducto(Producto producto)
        {
            Productos.Remove(producto);
        }

        public List<Producto> ListarProductos()
        {
            return Productos;
        }

        public decimal CalcularTotal()
        {
            decimal total = 0;
            foreach (var producto in Productos)
            {
                total += producto.CalcularPrecioFinal();
            }
            return total;
        }
    }

    public class Orden
    {
        public Cliente Cliente { get; set; }
        public Carrito Carrito { get; set; }
        public IPago Pago { get; set; }
        public decimal Total { get; set; }

        public Orden(Cliente cliente, Carrito carrito)
        {
            Cliente = cliente;
            Carrito = carrito;
            Total = carrito.CalcularTotal();
        }

        public void MostrarResumen()
        {
            Console.WriteLine("Resumen de orden:");
            Console.WriteLine($"Cliente: {Cliente.Nombre}");
            Console.WriteLine($"Total: {Total:C}");
            Console.WriteLine("Productos:");
            foreach (var producto in Carrito.Productos)
            {
                Console.WriteLine($"- {producto.Nombre} ({producto.Categoria})");
            }
        }

        public void ConfirmarCompra()
        {
            if (Pago == null)
            {
                Console.WriteLine("No se ha asignado un método de pago.");
                return;
            }

            if (Pago.ProcesarPago(this))
            {
                Console.WriteLine("Compra confirmada.");
            }
            else
            {
                Console.WriteLine("Error al procesar el pago.");
            }
        }

        public void CancelarCompra()
        {
            Console.WriteLine("Compra cancelada.");
        }
    }

    public class Cliente
    {
        public string Nombre { get; set; }
        public string Direccion { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Crear productos
            var libro = new ProductoFisico { Nombre = "Libro", Precio = 100, Categoria = "Educación", Descuento = 0.1m, Peso = 0.5m };
            var curso = new ProductoDigital { Nombre = "Curso de C#", Precio = 200, Categoria = "Educación" };

            // Crear carrito y agregar productos
            var carrito = new Carrito();
            carrito.AgregarProducto(libro);
            carrito.AgregarProducto(curso);

            // Crear cliente
            var cliente = new Cliente { Nombre = "Ana", Direccion = "Ciudad Gótica" };

            // Crear orden
            var orden = new Orden(cliente, carrito);

            // Asignar método de pago
            orden.Pago = new PagoConPuntos { PuntosDisponibles = 400 };

            // Mostrar resumen y confirmar compra
            orden.MostrarResumen();
            orden.ConfirmarCompra();

            Console.ReadLine();
        }
    }
}