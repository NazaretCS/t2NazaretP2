using Reservas.Modelos;

namespace Reservas.Repositorio;
public interface IReservaRepositorio
{
  public bool CodigoOcupado(string codigo);
  public bool MesaEventoOcupado(int idMesa, int evento);

    public List<Reserva> GetReservas();
  public void Create(Reserva reserva);

  public void Remove(int idReserva);
  public void Update(Reserva reserva);
  public Reserva getById(int idReserva);
  public List<Mesa> GetMesas();
  public Reserva? getByCodigo(string codigo);





  }