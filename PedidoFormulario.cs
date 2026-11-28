using System.ComponentModel.DataAnnotations;

namespace PedidoEventos;

public class PedidoFormulario
{
    [Required(ErrorMessage = "Escribe el plato.")]
    public string Plato { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona una bebida.")]
    public string Bebida { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe la cantidad.")]
    [Range(1, 20, ErrorMessage = "La cantidad debe estar entre 1 y 20.")]
    public int? Cantidad { get; set; }
}
