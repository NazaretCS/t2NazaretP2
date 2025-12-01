using System.Data.SQLite;
using Microsoft.VisualBasic;
using Reservas.Modelos;


namespace Reservas.Repositorio;
public class ReservaRepositorio : IReservaRepositorio
{

  // hacer inyeccion bd
  private string cadenaConexion = "Data Source=DB/reservas.db;Cache=Shared";

  // SELECT COUNT(id)  as contador FROM reservas WHERE codigo='Nav1'; 

   public bool CodigoOcupado (string codigo){
    SQLiteConnection connection = new SQLiteConnection(cadenaConexion);
    SQLiteCommand command = connection.CreateCommand();
    command.CommandText = "SELECT COUNT(id)  as contador FROM reservas WHERE codigo=@codigo;";
    command.Parameters.Add(new SQLiteParameter("@codigo", codigo));
    connection.Open();

    using (SQLiteDataReader reader = command.ExecuteReader())
    {
      while (reader.Read())
      {
        int contador = Convert.ToInt32(reader["contador"]);
        if(contador == 1 ) return true;
      }
    }
    connection.Close();
    return false;

   }
 

  public bool MesaEventoOcupado(int idMesa, int evento)
  {
    SQLiteConnection connection = new SQLiteConnection(cadenaConexion);
    SQLiteCommand command = connection.CreateCommand();
    command.CommandText = " SELECT COUNT(id)  as contador FROM reservas WHERE id_mesa=@idMesa and evento = @evento;";
    command.Parameters.Add(new SQLiteParameter("@idMesa", idMesa));
    command.Parameters.Add(new SQLiteParameter("@evento", evento));
    connection.Open();

    using (SQLiteDataReader reader = command.ExecuteReader())
    {
      while (reader.Read())
      {
        int contador = Convert.ToInt32(reader["contador"]);
        if (contador == 1) return true;
      }
    }
    connection.Close();
    return false;

  }

  public Reserva? getByCodigo(string codigo)
  {
    SQLiteConnection connection = new SQLiteConnection(cadenaConexion);
    Reserva reserva = null;
    SQLiteCommand command = connection.CreateCommand();
    command.CommandText = "SELECT  reservas.id as idReserva ,codigo,mesas.nombre as mesa,reservas.nombre as cliente,n_comensales as comensales, evento FROM reservas JOIN mesas ON mesas.id=reservas.id_mesa WHERE codigo LIKE @codigo; ";
    command.Parameters.Add(new SQLiteParameter("@codigo", codigo));
    connection.Open();

    using (SQLiteDataReader reader = command.ExecuteReader())
    {
      while (reader.Read())
      {
        reserva = new Reserva();
        reserva.IdReserva = Convert.ToInt32(reader["idReserva"]);
        reserva.NombreMesa = reader["mesa"].ToString();
        reserva.NumComensales = Convert.ToInt32(reader["comensales"]);
        reserva.Codigo = reader["codigo"].ToString();
        reserva.evento = (Evento)Convert.ToInt32(reader["evento"]);
        reserva.Nombre = reader["cliente"].ToString();

      }
    }
    connection.Close();
  if(reserva == null){
    throw new Exception("codigo no existente");
  }

    return (reserva);
  }

  public Reserva getById(int idReserva){
    SQLiteConnection connection = new SQLiteConnection(cadenaConexion);
    var reserva = new Reserva();
    SQLiteCommand command = connection.CreateCommand();
    command.CommandText = "SELECT  reservas.id as idReserva ,codigo,mesas.nombre as mesa,reservas.nombre as cliente,n_comensales as comensales, evento FROM reservas JOIN mesas ON mesas.id=reservas.id_mesa WHERE idReserva=@idReserva; ";
    command.Parameters.Add(new SQLiteParameter("@idReserva", idReserva));
    connection.Open();

    using (SQLiteDataReader reader = command.ExecuteReader())
    {
      while (reader.Read())
      {
        reserva.IdReserva = Convert.ToInt32(reader["idReserva"]);
        reserva.NombreMesa = reader["mesa"].ToString();
        reserva.NumComensales = Convert.ToInt32(reader["comensales"]);
        reserva.Codigo = reader["codigo"].ToString();
        reserva.evento = (Evento)Convert.ToInt32(reader["evento"]);
        reserva.Nombre = reader["cliente"].ToString();

      }
    }
    connection.Close();

    return (reserva);
  }
  public List<Reserva> GetReservas()
  {
    var queryString = @" SELECT reservas.id as idReserva, id_mesa, codigo, mesas.nombre as mesa,reservas.nombre as cliente,n_comensales as comensales, evento FROM reservas JOIN mesas ON mesas.id=reservas.id_mesa;";
    List<Reserva> reservas = new List<Reserva>();
    using (SQLiteConnection connection = new SQLiteConnection(cadenaConexion))
    {
      SQLiteCommand command = new SQLiteCommand(queryString, connection);
      connection.Open();

      using (SQLiteDataReader reader = command.ExecuteReader())
      {
        while (reader.Read())
        {
          var reserva = new Reserva();
          reserva.IdReserva = Convert.ToInt32(reader["idReserva"]);
          reserva.IdMesa = Convert.ToInt32(reader["id_mesa"]);
          reserva.NombreMesa = reader["mesa"].ToString();
          reserva.NumComensales = Convert.ToInt32(reader["comensales"]);
          reserva.Codigo = reader["codigo"].ToString();
          reserva.evento = (Evento)Convert.ToInt32(reader["evento"]);
          reserva.Nombre = reader["cliente"].ToString();


          reservas.Add(reserva);

        }
      }
      connection.Close();
    }
    return reservas;

  }

  public void Create(Reserva reserva)
  {
    var query = $"INSERT INTO  reservas (id_mesa, n_comensales,codigo,nombre,evento) VALUES(@idMesa, @Ncomensales, @codigo, @nombre, @evento); ";
    using (SQLiteConnection connection = new SQLiteConnection(cadenaConexion))
    {

      connection.Open();
      var command = new SQLiteCommand(query, connection);

      command.Parameters.Add(new SQLiteParameter("@idMesa", reserva.IdMesa));
      command.Parameters.Add(new SQLiteParameter("@Ncomensales", reserva.NumComensales));
      command.Parameters.Add(new SQLiteParameter("@codigo", reserva.Codigo));
      command.Parameters.Add(new SQLiteParameter("@nombre", reserva.Nombre));
      command.Parameters.Add(new SQLiteParameter("@evento", reserva.evento));


      command.ExecuteNonQuery();

      connection.Close();
    }
  }


  public void Update(Reserva reserva)
  {

    using (SQLiteConnection connection = new SQLiteConnection(cadenaConexion))
    {

      connection.Open();
      SQLiteCommand command = connection.CreateCommand();
      command.CommandText = $"UPDATE reservas SET id_mesa=@idMesa,n_comensales=@numComensales,codigo=@codigo,nombre=@nombre,evento=@evento WHERE id=@Idreserva;";
      command.Parameters.Add(new SQLiteParameter("@idMesa", reserva.IdMesa));
      command.Parameters.Add(new SQLiteParameter("@numComensales", reserva.NumComensales));
      command.Parameters.Add(new SQLiteParameter("@codigo", reserva.Codigo));
      command.Parameters.Add(new SQLiteParameter("@nombre", reserva.Nombre));
      command.Parameters.Add(new SQLiteParameter("@evento", reserva.evento));
      command.Parameters.Add(new SQLiteParameter("@Idreserva", reserva.IdReserva));


      command.ExecuteNonQuery();
      connection.Close();
    }
  }
  public void Remove(int idReserva)
  {
    using (SQLiteConnection connection = new SQLiteConnection(cadenaConexion))
    {

      SQLiteCommand command = connection.CreateCommand();
      command.CommandText = $"DELETE FROM reservas WHERE id=@idReserva";
      command.Parameters.Add(new SQLiteParameter("@idReserva", idReserva));

      connection.Open();
      command.ExecuteNonQuery();
      connection.Close();
    }
  }

    public List<Mesa> GetMesas()
    {
      var queryString = @"SELECT * FROM mesas;";
      List<Mesa>  mesas = new List<Mesa>();
      using (SQLiteConnection connection = new SQLiteConnection(cadenaConexion))
      {
        SQLiteCommand command = new SQLiteCommand(queryString, connection);
        connection.Open();

        using (SQLiteDataReader reader = command.ExecuteReader())
        {
          while (reader.Read())
          {
            var mesa = new Mesa();
            mesa.IdMesa = Convert.ToInt32(reader["id"]);
            mesa.Nombre = reader["nombre"].ToString();
            mesas.Add(mesa);

          }
        }
        connection.Close();
      }
      return mesas;

    }
}