using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class PaymentDetails : Page
    {
        private const string ViewStateKey = "Current_PaymentId";
        private string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading page: " + ex.Message, true);
            }
        }

        private void BindGrid(string search = null)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    string baseQuery = @"
                        SELECT 
                            p.PaymentID, 
                            p.PaymentAmount, 
                            p.PaymentMethod, 
                            p.PaymentStatus, 
                            p.PaymentTime,
                            NVL(u.UserName, 'N/A') AS UserName,
                            NVL(b.ConfirmationNumber, 'N/A') AS ConfirmationNumber,
                            NVL(t.TheatreName, 'N/A') AS TheatreName,
                            NVL(h.HallName, 'N/A') AS HallName
                        FROM Payment p
                        LEFT JOIN Booking b ON p.PaymentID = b.PaymentID
                        LEFT JOIN Users u ON b.UserID = u.UserID
                        LEFT JOIN ShowTable s ON b.ShowID = s.ShowID
                        LEFT JOIN Hall h ON s.HallID = h.HallID
                        LEFT JOIN Theatre t ON h.TheatreID = t.TheatreID
                    ";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        cmd.CommandText = baseQuery + @"
                            WHERE LOWER(p.PaymentMethod) LIKE '%' || LOWER(:Search) || '%'
                               OR LOWER(b.ConfirmationNumber) LIKE '%' || LOWER(:Search) || '%'
                            ORDER BY p.PaymentTime DESC";
                        cmd.Parameters.Add("Search", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = baseQuery + " ORDER BY p.PaymentTime DESC";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvPayments.DataSource = dt;
                    gvPayments.DataBind();

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("No records found.", false);
                    }
                    else
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error binding grid: " + ex.Message, true);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid(txtSearch.Text);
        }



        private decimal? ConvertToNullableDecimal(string input)
        {
            if (decimal.TryParse(input, out var d)) return d;
            return null;
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Maroon : System.Drawing.Color.Green;
        }
    }
}
