namespace PedidoEventos;

public class Pedido
{
    public string Plato { get; }
    public string Bebida { get; private set; }
    public int Cantidad { get; }
    public string? Postre { get; private set; }

    public Pedido(string plato, string bebida, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(plato))
        {
            throw new ArgumentException("El plato es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(bebida))
        {
            throw new ArgumentException("La bebida es obligatoria.");
        }

        if (cantidad is < 1 or > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe estar entre 1 y 20.");
        }

        Plato = plato.Trim();
        Bebida = bebida;
        Cantidad = cantidad;
    }

    public bool CambiarBebida(string nuevaBebida)
    {
        if (string.IsNullOrWhiteSpace(nuevaBebida) || nuevaBebida == Bebida)
        {
            return false;
        }

        Bebida = nuevaBebida;
        return true;
    }
}
