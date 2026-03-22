using System;

class Program
{
    static void Main()
    {
        var pedido = new PedidoBuilder()
            .SetCliente("Ing. Ever")
            .AgregarProducto("Laptop", 1600)
            .AgregarProducto("Mouse", 32)
            .SetDireccion("Chalatenango")
            .SetMetodoPago("Tarjeta")
            .SetDescuento(80)
            .SetImpuestos(12)
            .Build();

        pedido.MostrarResumen();

        Console.ReadLine();
    }
}