
using Reservas.Modelos;
using System.ComponentModel.DataAnnotations;
using Reservas.Modelos;

namespace Reservas.ViewModels;

public class ReservaPorCodigoViewModel
{

  public string Respuesta;

  public bool TieneMensajeDeError => !string.IsNullOrEmpty(Respuesta);
  [Required(ErrorMessage = "Este campo es requerido.")]
  public string Codigo { get; set; }



}