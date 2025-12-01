// using System.Data.SQLite;
// using Microsoft.VisualBasic;
// using Reservas.Modelos;


// namespace Reservas.Repositorio;
// public class MesaRepositorio :  IMesaRepositorio{

//   // hacer inyeccion bd
//   private string cadenaConexion = "Data Source=DB/reservas.db;Cache=Shared";

//   public List<Reserva> GetMesas()
//   {
//     var queryString = @"SELECT * FROM mesas;";
//     List<Reserva>  mesas = new List<Reserva>();
//     using (SQLiteConnection connection = new SQLiteConnection(cadenaConexion))
//     {
//       SQLiteCommand command = new SQLiteCommand(queryString, connection);
//       connection.Open();

//       using (SQLiteDataReader reader = command.ExecuteReader())
//       {
//         while (reader.Read())
//         {
//           var mesa = new Reserva();
//           mesa.IdMesa = Convert.ToInt32(reader["id_tablero"]);
//           mesa.Nombre = reader["nombre"].ToString();
//           mesas.Add(mesa);

//         }
//       }
//       connection.Close();
//     }
//     return mesas;

//   }

// }
