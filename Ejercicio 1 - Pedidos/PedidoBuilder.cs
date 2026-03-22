// Builder encargado de construir el objeto Pedido paso a paso
public class PedidoBuilder
{
    private Pedido _pedido = new Pedido();

    public PedidoBuilder SetCliente(string cliente)
    {
        _pedido.Cliente = cliente;
        return this;
    }

    public PedidoBuilder AgregarProducto(string nombre, double precio)
    {
        _pedido.Productos.Add(new Producto
        {
            Nombre = nombre,
            Precio = precio
        });

        return this;
    }

    public PedidoBuilder SetDireccion(string direccion)
    {
        _pedido.DireccionEnvio = direccion;
        return this;
    }

    public PedidoBuilder SetMetodoPago(string metodo)
    {
        _pedido.MetodoPago = metodo;
        return this;
    }

    public PedidoBuilder SetDescuento(double descuento)
    {
        _pedido.Descuento = descuento;
        return this;
    }

    public PedidoBuilder SetImpuestos(double impuestos)
    {
        _pedido.Impuestos = impuestos;
        return this;
    }

    // Devuelve el objeto final construido
    public Pedido Build()
    {
        return _pedido;
    }
}