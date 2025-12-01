using Microsoft.AspNetCore.Mvc;
using Reservas.Modelos;
using Reservas.ViewModels;
using Reservas.Repositorio;

namespace MVC.Controllers;

public class ReservaController : Controller
{
  private readonly ILogger<LoginController> _logger;
  private readonly IReservaRepositorio reservaRepositorio;

  public ReservaController(ILogger<LoginController> logger, IReservaRepositorio reservaRepositorio)
  {
    _logger = logger;
    this.reservaRepositorio = reservaRepositorio;
  }

  public IActionResult Index()
  {

    if (!isAdmin()) return RedirectToRoute(new { controller = "Home", action = "Error" });

    var reservas = reservaRepositorio.GetReservas();
    return View(new ListarReservasViewModel().GetReservasViewModel(reservas));

  }


  // public IActionResult CrearUsuario()
  // {
  //   if (isAdmin()) return View(new CrearUsuarioViewModel());
  //   return RedirectToRoute(new { controller = "Home", action = "Error" });

  // }
  [HttpGet]
  public IActionResult CrearReserva()
  {
    if (!isAdmin()) return RedirectToRoute(new { controller = "Home", action = "Error" });
    var mesas = reservaRepositorio.GetMesas();
    return View(new CrearReservaViewModel(mesas));
    //   return RedirectToRoute(new { controller = "Home", action = "Error" });


  }

  [HttpGet]
  public IActionResult VerReserva(Reserva reserva)
  {
    if (!isAdmin()){
      return View(new ReservaViewModel(reserva));
    }

    return RedirectToRoute(new { controller = "Home", action = "Error" });

  }

  [HttpGet]
  public IActionResult GetReservaByCodigo()
  {
    if (!isAdmin()) return View(new ReservaPorCodigoViewModel());

    return RedirectToRoute(new { controller = "Home", action = "Error" });
  }

 
  [HttpPost]
  public IActionResult GetReservaByCodigo(string codigo)
    {
    if (isAdmin()) RedirectToRoute(new { controller = "Home", action = "Error" });
    if (!ModelState.IsValid) RedirectToRoute(new { controller = "Home", action = "Error" });
    try{

    var reserva = reservaRepositorio.getByCodigo(codigo);
    if(reserva != null){
      // return RedirectToAction("VerReserva", new { reserva = reserva });
      return RedirectToAction("VerReserva", new { Nombre = reserva.Nombre , Codigo = reserva.Codigo, IdReseva = reserva.IdReserva, IdMesa = reserva.IdMesa,NumComensales= reserva.NumComensales, evento = reserva.evento  });


    }
    }catch(Exception ex){
      _logger.LogError($"{ex.ToString()}");
      return RedirectToRoute(new { controller = "Home", action = "Error" });


    }
//  no mesa no codigo no evento

    return View();

  }

  [HttpPost]
  public IActionResult CrearReserva(CrearReservaViewModel reservaCreadaViewModel)
  {

    if (!isAdmin()) return RedirectToRoute(new { controller = "Home", action = "Error" });

    if (!ModelState.IsValid) return RedirectToAction("CrearReserva");

    try
    {

      var reserva = new Reserva(reservaCreadaViewModel);
      if(reservaRepositorio.CodigoOcupado(reserva.Codigo)) {
        // var mensaje = new CrearReservaViewModel()
        // {
        //   MensajeDeError = "codigo ya existente"
        // };
        // return View("CrearReserva", mensaje);
        return RedirectToRoute(new { controller = "Home", action = "Error" });
      }
      if (reservaRepositorio.MesaEventoOcupado(reserva.IdMesa, (int)reserva.evento)) {
        // var mensaje = new CrearReservaViewModel()
        // {
        //   MensajeDeError = "mesa en ese evento ocupado"
        // };
        return RedirectToRoute(new { controller = "Home", action = "Error" });
      }
      reservaRepositorio.Create(reserva);

    }
    catch (Exception ex)
    {
      _logger.LogError(ex.ToString());

    }
    return RedirectToAction("Index");




  }

  [HttpGet]
  public IActionResult EditarReserva(int idReserva)
  {
    if (!isAdmin()) return RedirectToRoute(new { controller = "Home", action = "Error" });
    if (!ModelState.IsValid) RedirectToRoute(new { controller = "Home", action = "Error" });

    try
    {
      var mesas = reservaRepositorio.GetMesas();
      var reservaBuscada = reservaRepositorio.getById(idReserva);
      return View(new EditarReservaViewModel(reservaBuscada,mesas));

    }
    catch (Exception ex)
    {
      _logger.LogError(ex.ToString());
      return RedirectToRoute(new { controller = "Home", action = "Error" });

    }



  }

  [HttpPost]
  public IActionResult EditarReserva(EditarReservaViewModel reservaEditadaVM)
  {


    if (!isAdmin()) return RedirectToRoute(new { controller = "Home", action = "Error" });

    if (!ModelState.IsValid) RedirectToRoute(new { controller = "Home", action = "Error" });

    try
    {

      var reserva = new Reserva(reservaEditadaVM);
      reservaRepositorio.Update(reserva);

    }
    catch (Exception ex)
    {
      _logger.LogError(ex.ToString());
    }

    return RedirectToAction("Index");

  }
  public IActionResult EliminarReserva(int idReserva)
  {
    if (!isAdmin()) return RedirectToRoute(new { controller = "Home", action = "Error" });

    try
    {

      reservaRepositorio.Remove(idReserva);
      return RedirectToAction("Index");

    }
    catch (Exception ex)
    {
      _logger.LogError(ex.ToString());
      return RedirectToRoute(new { controller = "Home", action = "Error" });
    }


  }

  private bool isAdmin()
  {
    if (HttpContext.Session != null && HttpContext.Session.GetInt32("NivelAcceso") == 0)
      return true;

    return false;
  }

}