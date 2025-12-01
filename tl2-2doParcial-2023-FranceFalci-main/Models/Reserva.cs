using Reservas.ViewModels;

namespace Reservas.Modelos;

public class Reserva
{
  public int IdReserva { get; set; }
  public int IdMesa { get; set; }
  public string NombreMesa { get; set; }

  public int NumComensales { get; set; }
  public string Codigo { get; set; }
  public Evento evento { get; set; }
  public String Nombre { get; set; }

  public Reserva (){}
  public Reserva(CrearReservaViewModel reservaCreadaViewModel){
    IdReserva = reservaCreadaViewModel.IdReserva;
    IdMesa = reservaCreadaViewModel.IdMesa;
    Nombre = reservaCreadaViewModel.Nombre;
    NumComensales = reservaCreadaViewModel.NumComensales;
    Codigo = reservaCreadaViewModel.Codigo;
    evento = reservaCreadaViewModel.evento;
    // NombreMesa = reservaCreadaViewModel.NombreMesa;

  }

  public Reserva(EditarReservaViewModel reservaEditadaViewModel)
  {
    IdReserva = reservaEditadaViewModel.IdReserva;
    // NombreMesa = reservaEditadaViewModel.NombreMesa;
    IdMesa = reservaEditadaViewModel.IdMesa;
    Nombre = reservaEditadaViewModel.Nombre;
    NumComensales = reservaEditadaViewModel.NumComensales;
    Codigo = reservaEditadaViewModel.Codigo;
    evento = reservaEditadaViewModel.evento;
  }


}

public enum Evento
{
  navidad = 0,
  anioNuevo = 1
}