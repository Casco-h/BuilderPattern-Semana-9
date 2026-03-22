using System;
using System.Collections.Generic;

// Clase principal que se va a construir (Producto final)
public class Pedido
{
    public string Cliente { get; set; }
    public List<Producto> Productos { get; set; } = new List<Producto>();
    public string DireccionEnvio { get; set; }
    public string MetodoPago { get; set; }
    public double Descuento { get; set; }
    public double Impuestos { get; set; }

    // Método para mostrar información del pedido
    public void MostrarResumen()
    {
        Console.WriteLine($"Cliente: {Cliente}");
        Console.WriteLine("Productos:");

        foreach (var producto in Productos)
        {
            Console.WriteLine($"- {producto.Nombre}: ${producto.Precio}");
        }

        Console.WriteLine($"Dirección: {DireccionEnvio}");
        Console.WriteLine($"Método de Pago: {MetodoPago}");
        Console.WriteLine($"Descuento: {Descuento}");
        Console.WriteLine($"Impuestos: {Impuestos}");
    }
}