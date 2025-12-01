using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

using Reservas.Modelos;

namespace Reservas.ViewModels;

public class ReservaViewModel
{

public int IdReserva { get; set; }
  public int IdMesa { get; set; }
  public string NombreMesa { get; set; }
  public int NumComensales { get; set; }
  public string Codigo { get; set; }
  public string Nombre { get; set; }


  public Evento evento { get; set; }

  public ReservaViewModel(){}
  public ReservaViewModel(Reserva reserva) 
  {
    IdReserva = reserva.IdReserva;
    // NombreMesa = reservaEditadaViewModel.NombreMesa;
    IdMesa = reserva.IdMesa;
    Nombre = reserva.Nombre;
    NumComensales = reserva.NumComensales;
    Codigo = reserva.Codigo;
    evento = reserva.evento;
  }


}
