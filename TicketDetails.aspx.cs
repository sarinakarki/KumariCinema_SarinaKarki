using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class TicketDetails : Page
    {
        private const string ViewStateKey = "Current_TicketId";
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
                            t.TicketID, 
                            t.TicketNumber, 
                            t.TicketStatus, 
                            t.TicketType, 
                            m.MovieTitle,
                            TO_CHAR(s.ShowDate, 'YYYY-MM-DD') || ' ' || s.ShowTime AS ShowTimeDisplay,
                            th.TheatreName,
                            h.HallName,
                            st.SeatRow || '-' || st.SeatNumber AS SeatDisplay,
                            p.Amount AS PriceAmount
                        FROM Ticket t
                        JOIN Booking b ON t.BookingID = b.BookingID
                        JOIN ShowTable s ON b.ShowID = s.ShowID
                        JOIN Movie m ON s.MovieID = m.MovieID
                        JOIN Hall h ON s.HallID = h.HallID
                        JOIN Theatre th ON h.TheatreID = th.TheatreID
                        JOIN Seat st ON t.SeatID = st.SeatID
                        JOIN Price p ON t.PriceID = p.PriceID
                    ";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        cmd.CommandText = baseQuery + @"
                            WHERE LOWER(t.TicketNumber) LIKE '%' || LOWER(:Search) || '%'
                               OR LOWER(m.MovieTitle) LIKE '%' || LOWER(:Search) || '%'
                            ORDER BY t.TicketID DESC";
                        cmd.Parameters.Add("Search", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = baseQuery + " ORDER BY t.TicketID DESC";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvTickets.DataSource = dt;
                    gvTickets.DataBind();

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



        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Maroon : System.Drawing.Color.Green;
        }
    }
}
