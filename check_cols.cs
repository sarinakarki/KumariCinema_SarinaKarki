using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public class CheckCols
    {
        public static void Main()
        {
            string connStr = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));User Id=KumariCinema_Sarina;Password=23049990;";
            try
            {
                using (var conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT column_name FROM user_tab_columns WHERE table_name = 'BOOKING'";
                        using (var reader = cmd.ExecuteReader())
                        {
                            bool found = false;
                            while (reader.Read())
                            {
                                Console.WriteLine(reader[0]);
                                found = true;
                            }
                            if(!found) Console.WriteLine("Table BOOKING not found or has no columns.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
