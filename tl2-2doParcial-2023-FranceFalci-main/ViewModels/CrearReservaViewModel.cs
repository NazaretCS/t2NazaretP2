using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Reservas.Modelos;

namespace Reservas.ViewModels;
public class CrearReservaViewModel
{
  public List<Mesa> mesas;
  public int IdReserva { get; set; }
  public int IdMesa { get; set; }

  // public int IdReserva { get; set; }
  // [Required(ErrorMessage = "Este campo es requerido.")]
  // public string NombreMesa { get; set; }

  [Required(ErrorMessage = "Este campo es requerido.")]
  [Range(1, 6)]

  public int NumComensales { get; set; }
  [Required(ErrorMessage = "Este campo es requerido.")]
  public string Codigo { get; set; }

  [Required(ErrorMessage = "Este campo es requerido.")]
  public Evento evento { get; set; }

  [Required(ErrorMessage = "Este campo es requerido.")]
  [MaxLength(30, ErrorMessage = "Como máximo 30")]

  public String Nombre { get; set; }

  public string MensajeDeError;

  public bool TieneMensajeDeError => !string.IsNullOrEmpty(MensajeDeError);

  public CrearReservaViewModel(List<Mesa> mesas) {
    this.mesas = mesas;
  }
  public CrearReservaViewModel()
  {
  }

}