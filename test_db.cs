using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

class Prog {
    static string ConnStr = System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"]?.ConnectionString ?? "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=xe)));User Id=BOOKING;Password=password;";

    static void Main() {
        try {
            using (var conn = new OracleConnection(ConnStr)) {
                conn.Open();
                Console.WriteLine("DB Connection Successful!");
                
                // Test a query
                using(var cmd = conn.CreateCommand()) {
                    cmd.CommandText = "SELECT COUNT(*) FROM Movie";
                    var count = cmd.ExecuteScalar();
                    Console.WriteLine($"Movies found: {count}");
                }
            }
        } catch(Exception ex) {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
