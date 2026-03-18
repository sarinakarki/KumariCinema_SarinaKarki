using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class BookingView : Page
    {
        private string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string idText = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(idText) && decimal.TryParse(idText, out decimal id))
                {
                    LoadBooking(id);
                }
                else
                {
                    litDetails.Text = "Invalid booking id.";
                }
            }
        }

        private void LoadBooking(decimal id)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT b.BookingID, b.ConfirmationNumber, b.ReservationDate, b.BookingTime, m.MovieTitle, s.ShowDate, s.ShowTime, t.TheatreName, h.HallName
FROM Booking b
JOIN ShowTable s ON b.ShowID = s.ShowID
JOIN Movie m ON s.MovieID = m.MovieID
JOIN Hall h ON s.HallID = h.HallID
JOIN Theatre t ON h.TheatreID = t.TheatreID
WHERE b.BookingID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        litDetails.Text = "Booking not found.";
                        return;
                    }

                    var r = dt.Rows[0];
                    litDetails.Text = $@"<div style='line-height:1.8'>
<strong>Confirmation:</strong> {r["ConfirmationNumber"]}<br />
<strong>Movie:</strong> {r["MovieTitle"]}<br />
<strong>Theatre:</strong> {r["TheatreName"]} - {r["HallName"]}<br />
<strong>Show:</strong> {Convert.ToDateTime(r["ShowDate"]).ToString("yyyy-MM-dd")} {r["ShowTime"]}<br />
<strong>Reservation:</strong> {Convert.ToDateTime(r["ReservationDate"]).ToString("yyyy-MM-dd")}<br />
</div>";
                }
            }
            catch (Exception ex)
            {
                litDetails.Text = "Error loading booking: " + ex.Message;
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("BookingDetails.aspx");
        }
    }
}