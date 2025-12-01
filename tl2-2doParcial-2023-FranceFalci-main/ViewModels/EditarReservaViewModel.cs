using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Reservas.Modelos;

namespace Reservas.ViewModels;
public class EditarReservaViewModel
{
  public List<Mesa> mesas;

  public int IdReserva { get; set; }
  public int IdMesa { get; set; }

  // public int IdReserva { get; set; }
  // [Required(ErrorMessage = "Este campo es requerido.")]
  // public string NombreMesa { get; set; }

  [Required(ErrorMessage = "Este campo es requerido.")]
  // [MinLength(1, ErrorMessage = "Como minimo 1")]
  // [Max(6, ErrorMessage = "Como máximo 6")]


  public int NumComensales { get; set; }
  // [Required(ErrorMessage = "Este campo es requerido.")]
  public string Codigo { get; set; }

  // [Required(ErrorMessage = "Este campo es requerido.")]
  public Evento evento { get; set; }

  [Required(ErrorMessage = "Este campo es requerido.")]
  [MaxLength(30, ErrorMessage = "Como máximo 30")]

  public String Nombre { get; set; }

  public EditarReservaViewModel (){}
  // public EditarReservaViewModel(List<Mesa> mesas)
  // {
  //   this.mesas = mesas;
  // }

  public EditarReservaViewModel(Reserva reserva, List<Mesa> mesas) 
  {
    this.mesas = mesas;
    IdReserva = reserva.IdReserva;
    IdMesa = reserva.IdMesa;
    // Nombre = reserva.Nombre;
    NumComensales = reserva.NumComensales;
    Codigo = reserva.Codigo;
    evento = reserva.evento;
    Nombre = reserva.Nombre;
  }




}