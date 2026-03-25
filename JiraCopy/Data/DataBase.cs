using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Data
{
    public class DataBase
    {
        public static NpgsqlConnection Connect()
        {
            try
            {
                string connection = "Host=46.191.235.28;Port=5432;Username=postgres;Database=postgres;Password=Asdf=1234Asdf=1234";
                var conn = new NpgsqlConnection(connection);
                {
                    conn.Open();
                    Console.WriteLine("Подключение удалось");
                    return conn;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
