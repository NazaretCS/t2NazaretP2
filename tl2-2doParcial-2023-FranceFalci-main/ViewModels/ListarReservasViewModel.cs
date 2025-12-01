using Reservas.ViewModels;
using Reservas.Modelos;

namespace Reservas.ViewModels;

public class ListarReservasViewModel
{
  //public List<ElementoIndexProductoViewModel> ProductoViewModels{get;set;}

  public List<ReservaViewModel> GetReservasViewModel(List<Reserva> reservas)
  {
    var reservasViewModel = new List<ReservaViewModel>();
    foreach (var reserva in reservas)
    {
      reservasViewModel.Add(new ReservaViewModel
      {
        IdMesa = reserva.IdMesa,
        IdReserva = reserva.IdReserva,
        NumComensales = reserva.NumComensales,
        Codigo = reserva.Codigo,
        evento = reserva.evento,
        Nombre = reserva.Nombre,
        NombreMesa = reserva.NombreMesa
     
      });
    }

    return reservasViewModel;
  }
}

// public int IdMesa { get; set; }

// public int NumComensales { get; set; }
// public string Codigo { get; set; }
// public Evento evento { get; set; }