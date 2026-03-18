using System;
using System.Data;
using System.Web.UI;
using System.Linq;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class Dashboard : Page
    {
        private string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    LoadDashboardStatistics();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading dashboard: " + ex.Message, true);
            }
        }

        private void LoadDashboardStatistics()
        {
            try
            {
                // LoadPaymentStatistics(); // Removed due to persistent cast errors
                LoadMovieStatistics();
                LoadTicketStatistics();
                LoadPaymentMethodStatistics(); // Restored for the pie chart
                LoadTopMoviesStatistics();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading statistics: " + ex.Message, true);
            }
        }

        private decimal ToDecimalSafe(object obj)
        {
            if (obj == null || obj == DBNull.Value) return 0m;
            try
            {
                // 1. Direct decimal
                if (obj is decimal d) return d;

                // 2. Numeric primitives and IConvertible
                if (obj is IConvertible conv)
                {
                    try { return conv.ToDecimal(System.Globalization.CultureInfo.InvariantCulture); } catch { }
                }

                // 3. Oracle-specific types (via dynamic for flexibility)
                var type = obj.GetType();
                if (type.Name.StartsWith("Oracle") || type.FullName.Contains("Oracle"))
                {
                    dynamic dObj = obj;
                    try
                    {
                        if (dObj.IsNull) return 0m;
                        // Use Convert.ToDecimal on the Value property to handle double/float/decimal
                        return Convert.ToDecimal(dObj.Value, System.Globalization.CultureInfo.InvariantCulture);
                    }
                    catch { }
                }

                // 4. Fallback: Parse string representation
                string strVal = obj.ToString();
                if (!string.IsNullOrWhiteSpace(strVal))
                {
                    decimal result;
                    if (decimal.TryParse(strVal, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out result))
                        return result;
                }
            }
            catch { }
            return 0m;
        }

        private DataTable ToSafeDataTable(DataTable dt, params string[] numericColumns)
        {
            if (dt == null) return null;
            DataTable safeDt = dt.Clone();
            foreach (string colName in numericColumns)
            {
                if (safeDt.Columns.Contains(colName))
                {
                    safeDt.Columns[colName].DataType = typeof(decimal);
                }
            }

            foreach (DataRow row in dt.Rows)
            {
                DataRow newRow = safeDt.NewRow();
                foreach (DataColumn col in dt.Columns)
                {
                    if (numericColumns.Contains(col.ColumnName))
                    {
                        newRow[col.ColumnName] = ToDecimalSafe(row[col.ColumnName]);
                    }
                    else
                    {
                        newRow[col.ColumnName] = row[col.ColumnName];
                    }
                }
                safeDt.Rows.Add(newRow);
            }
            return safeDt;
        }

        private void LoadPaymentStatistics()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        // Total Payments and Amount
                        cmd.CommandText = @"SELECT COUNT(*) AS TotalPayments, NVL(SUM(PaymentAmount), 0) AS TotalAmount
                                            FROM Payment";
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblTotalPayments.Text = ToDecimalSafe(reader["TotalPayments"]).ToString("N0");
                                lblTotalPaymentAmount.Text = FormatCurrency(ToDecimalSafe(reader["TotalAmount"]));
                            }
                        }

                        // Successful Payments
                        cmd.CommandText = @"SELECT COUNT(*) AS SuccessfulPayments, NVL(SUM(PaymentAmount), 0) AS SuccessfulAmount
                                            FROM Payment
                                            WHERE LOWER(PaymentStatus) IN ('successful', 'completed')";
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblSuccessfulPayments.Text = ToDecimalSafe(reader["SuccessfulPayments"]).ToString("N0");
                                lblSuccessfulPaymentAmount.Text = FormatCurrency(ToDecimalSafe(reader["SuccessfulAmount"]));
                            }
                        }

                        // Average Payment
                        cmd.CommandText = @"SELECT NVL(AVG(PaymentAmount), 0) AS AveragePayment
                                            FROM Payment
                                            WHERE PaymentAmount > 0";
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblAveragePayment.Text = FormatCurrency(ToDecimalSafe(reader["AveragePayment"]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading payment statistics: " + ex.Message, true);
            }
        }

        private void LoadMovieStatistics()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    // Total Movies
                    cmd.CommandText = @"SELECT COUNT(*) AS TotalMovies FROM Movie";
                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        lblTotalMovies.Text = dt.Rows[0]["TotalMovies"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading movie statistics: " + ex.Message, true);
            }
        }

        private void LoadTicketStatistics()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    // Total Tickets
                    cmd.CommandText = @"SELECT COUNT(*) AS TotalTickets FROM Ticket";
                    var dtTotal = new DataTable();
                    using (var adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dtTotal);
                    }

                    if (dtTotal.Rows.Count > 0)
                    {
                        lblTotalTickets.Text = dtTotal.Rows[0]["TotalTickets"].ToString();
                    }

                    // Sold Tickets (assuming TicketStatus = 'Sold' or 'Valid')
                    cmd.CommandText = @"SELECT COUNT(*) AS SoldTickets FROM Ticket
                                        WHERE LOWER(TicketStatus) IN ('sold', 'valid', 'active')";
                    var dtSold = new DataTable();
                    using (var adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dtSold);
                    }

                    if (dtSold.Rows.Count > 0)
                    {
                        lblSoldTickets.Text = dtSold.Rows[0]["SoldTickets"].ToString();
                    }

                    // Cancelled Tickets
                    cmd.CommandText = @"SELECT COUNT(*) AS CancelledTickets FROM Ticket
                                        WHERE LOWER(TicketStatus) = 'cancelled'";
                    var dtCancelled = new DataTable();
                    using (var adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dtCancelled);
                    }

                    if (dtCancelled.Rows.Count > 0)
                    {
                        lblCancelledTickets.Text = dtCancelled.Rows[0]["CancelledTickets"].ToString();
                    }

                    // Active Shows
                    cmd.CommandText = @"SELECT COUNT(*) AS ActiveShows FROM ShowTable
                                        WHERE ShowDate >= TRUNC(SYSDATE)";
                    var dtShows = new DataTable();
                    using (var adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dtShows);
                    }

                    if (dtShows.Rows.Count > 0)
                    {
                        lblActiveShows.Text = dtShows.Rows[0]["ActiveShows"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading ticket statistics: " + ex.Message, true);
            }
        }

        private void LoadPaymentMethodStatistics()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT PaymentMethod,
                                        COUNT(*) AS TotalCount,
                                        NVL(SUM(PaymentAmount), 0) AS TotalAmount
                                        FROM Payment
                                        GROUP BY PaymentMethod
                                        ORDER BY TotalAmount DESC";

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvPaymentMethods.DataSource = ToSafeDataTable(dt, "TotalAmount", "TotalCount");
                    gvPaymentMethods.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading payment method statistics: " + ex.Message, true);
            }
        }

        private void LoadTopMoviesStatistics()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT m.MovieTitle,
                                        COUNT(t.TicketID) AS TicketsSold,
                                        NVL(SUM(p.PaymentAmount), 0) AS Revenue
                                        FROM Movie m
                                        LEFT JOIN ShowTable s ON m.MovieID = s.MovieID
                                        LEFT JOIN Booking b ON s.ShowID = b.ShowID
                                        LEFT JOIN Ticket t ON b.BookingID = t.BookingID
                                        LEFT JOIN Payment p ON b.PaymentID = p.PaymentID
                                        GROUP BY m.MovieTitle
                                        ORDER BY COUNT(t.TicketID) DESC";

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvTopMovies.DataSource = ToSafeDataTable(dt, "Revenue", "TicketsSold");
                    gvTopMovies.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading top movies statistics: " + ex.Message, true);
            }
        }

        private string FormatCurrency(decimal amount)
        {
            return amount.ToString("C2");
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Maroon : System.Drawing.Color.Green;
        }
    }
}
