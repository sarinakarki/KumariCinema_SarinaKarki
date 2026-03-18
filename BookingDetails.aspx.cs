using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class BookingDetails : Page
    {
        private const string ViewStateKey = "Current_BookingId";
        private string ConnectionString
        {
            get { return System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    // Check if an ID is passed in the query string for editing
                    string idText = Request.QueryString["id"];
                    if (!string.IsNullOrEmpty(idText))
                    {
                        if (int.TryParse(idText, out int id))
                        {
                            // For editing, you might load details here if implemented
                            LoadDetails(id);
                        }
                    }

                    BindUsers();
                    BindMovies();
                    BindGrid();
                    pnlDetails.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading page: " + ex.Message, true);
            }
        }

        private void BindMovies()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT DISTINCT m.MovieID, m.MovieTitle FROM Movie m JOIN ShowTable s ON m.MovieID = s.MovieID ORDER BY m.MovieTitle";
                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    ddlMovies.DataSource = dt;
                    ddlMovies.DataTextField = "MovieTitle";
                    ddlMovies.DataValueField = "MovieID";
                    ddlMovies.DataBind();
                    ddlMovies.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Movie --", "0"));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading movies: " + ex.Message, true);
            }
        }

        protected void ddlMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetCascade(1);
            if (ddlMovies.SelectedValue != "0")
            {
                try
                {
                    using (var conn = new OracleConnection(ConnectionString))
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT DISTINCT t.TheatreID, t.TheatreName 
                                            FROM ShowTable s 
                                            JOIN Hall h ON s.HallID = h.HallID 
                                            JOIN Theatre t ON h.TheatreID = t.TheatreID 
                                            WHERE s.MovieID = :MovieId ORDER BY t.TheatreName";
                        cmd.Parameters.Add("MovieId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlMovies.SelectedValue);
                        
                        var adapter = new OracleDataAdapter(cmd);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        ddlTheatres.DataSource = dt;
                        ddlTheatres.DataTextField = "TheatreName";
                        ddlTheatres.DataValueField = "TheatreID";
                        ddlTheatres.DataBind();
                        ddlTheatres.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Theatre --", "0"));
                        ddlTheatres.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error loading theatres: " + ex.Message, true);
                }
            }
        }

        private void BindUsers()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT UserID, UserName FROM Users ORDER BY UserName";
                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    ddlUsers.DataSource = dt;
                    ddlUsers.DataTextField = "UserName";
                    ddlUsers.DataValueField = "UserID";
                    ddlUsers.DataBind();
                    ddlUsers.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select User --", "0"));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading users: " + ex.Message, true);
            }
        }

        private void BindGrid(string search = null)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    // Ensure column exists first
                    try {
                        using(var cCheck = conn.CreateCommand()) {
                            cCheck.CommandText = "SELECT BookingStatus FROM Booking WHERE ROWNUM = 1";
                            cCheck.ExecuteScalar();
                        }
                    } catch {
                        AddStatusColumn();
                    }

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        cmd.CommandText = @"SELECT b.BookingID, b.ConfirmationNumber, b.ReservationDate, m.MovieTitle, s.ShowDate, 
                                            NVL(b.BookingStatus, 'Confirmed') as BookingStatus
                                            FROM Booking b
                                            JOIN ShowTable s ON b.ShowID = s.ShowID
                                            JOIN Movie m ON s.MovieID = m.MovieID
                                            WHERE LOWER(b.ConfirmationNumber) LIKE '%' || LOWER(:Search) || '%'
                                            ORDER BY b.ReservationDate DESC";
                        cmd.Parameters.Add("Search", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = @"SELECT b.BookingID, b.ConfirmationNumber, b.ReservationDate, m.MovieTitle, s.ShowDate, 
                                            NVL(b.BookingStatus, 'Confirmed') as BookingStatus
                                            FROM Booking b
                                            JOIN ShowTable s ON b.ShowID = s.ShowID
                                            JOIN Movie m ON s.MovieID = m.MovieID
                                            ORDER BY b.ReservationDate DESC";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvBookings.DataSource = dt;
                    gvBookings.DataBind();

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

        protected string GetStatusStyle(object status)
        {
            string s = (status != null && status != DBNull.Value) ? status.ToString() : "Confirmed";
            if (s == "Cancelled")
                return "padding: 4px 8px; border-radius: 4px; font-weight: 600; font-size: 0.85rem; background-color: #fed7d7; color: #9b2c2c;";
            return "padding: 4px 8px; border-radius: 4px; font-weight: 600; font-size: 0.85rem; background-color: #c6f6d5; color: #22543d;";
        }

        protected bool IsBookingActive(object status)
        {
            if (status == null || status == DBNull.Value) return true;
            return status.ToString() != "Cancelled";
        }

        protected string GetStatusText(object status)
        {
            return (status != null && status != DBNull.Value) ? status.ToString() : "Confirmed";
        }

        protected void ddlTheatres_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetCascade(2);
            if (ddlTheatres.SelectedValue != "0")
            {
                try
                {
                    using (var conn = new OracleConnection(ConnectionString))
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT DISTINCT h.HallID, h.HallName 
                                            FROM ShowTable s 
                                            JOIN Hall h ON s.HallID = h.HallID 
                                            WHERE s.MovieID = :MovieId AND h.TheatreID = :TheatreId ORDER BY h.HallName";
                        cmd.Parameters.Add("MovieId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlMovies.SelectedValue);
                        cmd.Parameters.Add("TheatreId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlTheatres.SelectedValue);

                        var adapter = new OracleDataAdapter(cmd);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        ddlHalls.DataSource = dt;
                        ddlHalls.DataTextField = "HallName";
                        ddlHalls.DataValueField = "HallID";
                        ddlHalls.DataBind();
                        ddlHalls.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Hall --", "0"));
                        ddlHalls.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error loading halls: " + ex.Message, true);
                }
            }
        }

        protected void ddlHalls_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetCascade(3);
            if (ddlHalls.SelectedValue != "0")
            {
                try
                {
                    using (var conn = new OracleConnection(ConnectionString))
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT ShowID, TO_CHAR(ShowDate, 'YYYY-MM-DD') || ' ' || ShowTime AS Display 
                                            FROM ShowTable 
                                            WHERE MovieID = :MovieId AND HallID = :HallId 
                                            ORDER BY ShowDate, ShowTime";
                        cmd.Parameters.Add("MovieId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlMovies.SelectedValue);
                        cmd.Parameters.Add("HallId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlHalls.SelectedValue);

                        var adapter = new OracleDataAdapter(cmd);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        ddlShows.DataSource = dt;
                        ddlShows.DataTextField = "Display";
                        ddlShows.DataValueField = "ShowID";
                        ddlShows.DataBind();
                        ddlShows.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Show --", "0"));
                        ddlShows.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error loading shows: " + ex.Message, true);
                }
            }
        }

        protected void ddlShows_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetCascade(4);
            if (ddlShows.SelectedValue != "0")
            {
                LoadAvailableSeats();
                CalculatePricePreview();
            }
        }

        private void LoadAvailableSeats()
        {
            cblSeats.Items.Clear();
            if (ddlShows.SelectedValue == "0") return;

            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    // Find seats in the hall that are NOT reserved for this show
                    cmd.CommandText = @"
                        SELECT s.SeatID, s.SeatRow || '-' || s.SeatNumber AS Display 
                        FROM Seat s 
                        JOIN Hall h ON s.HallID = h.HallID
                        JOIN ShowTable sh ON sh.HallID = h.HallID
                        WHERE sh.ShowID = :ShowId 
                          AND s.SeatID NOT IN (
                              SELECT t.SeatID FROM Ticket t 
                              JOIN Booking b ON t.BookingID = b.BookingID 
                              WHERE b.ShowID = :ShowId AND NVL(b.BookingStatus, 'Confirmed') != 'Cancelled'
                          )
                        ORDER BY s.SeatRow, s.SeatNumber";
                    
                    cmd.Parameters.Add("ShowId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlShows.SelectedValue);

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        cblSeats.DataSource = dt;
                        cblSeats.DataTextField = "Display";
                        cblSeats.DataValueField = "SeatID";
                        cblSeats.DataBind();
                        lblSeatInstruction.Text = "Select your seats.";
                    }
                    else
                    {
                        lblSeatInstruction.Text = "Sorry, this show is completely sold out.";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading seats: " + ex.Message, true);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid(txtSearch.Text);
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                ClearDetails();
                ViewState[ViewStateKey] = null;
                
                // Show the panel
                pnlDetails.Visible = true;
                btnSave.Visible = true;
                btnSave.Enabled = false;
                detailHeader.InnerText = "New Advanced Booking";
                lblMessage.Visible = false; // Clear any old error messages

                // Attempt to auto-select defaults for faster testing/UX
                bool selectionSuccess = false;

                // 1. Select User
                if (ddlUsers.Items.Count > 1)
                {
                    ddlUsers.SelectedIndex = 1;
                }

                // 2. Select Movie -> Theatre -> Hall -> Show
                if (ddlMovies.Items.Count > 1)
                {
                    ddlMovies.SelectedIndex = 1;
                    ddlMovies_SelectedIndexChanged(null, EventArgs.Empty);

                    if (ddlTheatres.Items.Count > 1)
                    {
                        ddlTheatres.SelectedIndex = 1;
                        ddlTheatres_SelectedIndexChanged(null, EventArgs.Empty);
                    }

                    if (ddlHalls.Items.Count > 1)
                    {
                        ddlHalls.SelectedIndex = 1;
                        ddlHalls_SelectedIndexChanged(null, EventArgs.Empty);
                    }

                    if (ddlShows.Items.Count > 1)
                    {
                        ddlShows.SelectedIndex = 1;
                        ddlShows_SelectedIndexChanged(null, EventArgs.Empty);
                    }

                    // 3. Select first available seat if exists
                    if (cblSeats.Items.Count > 0)
                    {
                        cblSeats.ClearSelection();
                        cblSeats.Items[0].Selected = true;
                        txtTicketCount.Text = "1";
                        ValidateSeatSelection();
                        CalculatePricePreview();
                        selectionSuccess = true;
                    }
                }

                if (!selectionSuccess)
                {
                    ShowMessage("Please manually select Movie, Theatre, Hall, Show and Seats.", false);
                }

                // Focus the first field
                string script = $"setTimeout(function(){{ var el = document.getElementById('{ddlMovies.ClientID}'); if(el) {{ el.focus(); el.scrollIntoView({{behavior:'smooth', block:'center'}}); }} }}, 200);";
                ScriptManager.RegisterStartupScript(this, GetType(), "focusNewBooking", script, true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error initializing new booking: " + ex.Message, true);
            }
        }

        private void LoadDetails(decimal bookingId)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT b.ConfirmationNumber, b.ReservationDate, b.ShowID, b.UserID, b.PaymentID
                                        FROM Booking b WHERE b.BookingID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = bookingId;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("Booking not found.", true);
                        return;
                    }

                    var row = dt.Rows[0];
                    string conf = row["ConfirmationNumber"] != DBNull.Value ? row["ConfirmationNumber"].ToString() : string.Empty;
                    DateTime resDate = row["ReservationDate"] != DBNull.Value ? Convert.ToDateTime(row["ReservationDate"]) : DateTime.MinValue;
                    object showObj = row["ShowID"];
                    object userObj = row["UserID"];

                    // set confirmation text safely via FindControl to avoid designer-field mismatches while debugging
                    var lblConf = this.FindControl("lblConfirmation") as System.Web.UI.WebControls.Label;
                    if (lblConf != null)
                        lblConf.Text = conf;

                    txtReservationDate.Text = resDate != DateTime.MinValue ? resDate.ToString("yyyy-MM-dd") : string.Empty;

                    // Select show -> derive movie, theatre, hall
                    if (showObj != null && showObj != DBNull.Value)
                    {
                        decimal showId = Convert.ToDecimal(showObj);

                        using (var sCmd = conn.CreateCommand())
                        {
                            sCmd.CommandText = @"SELECT s.ShowID, s.MovieID, s.HallID, h.TheatreID
                                                 FROM ShowTable s JOIN Hall h ON s.HallID = h.HallID
                                                 WHERE s.ShowID = :ShowId";
                            sCmd.Parameters.Add("ShowId", OracleDbType.Decimal).Value = showId;

                            var sAdapter = new OracleDataAdapter(sCmd);
                            var sdt = new DataTable();
                            sAdapter.Fill(sdt);

                            if (sdt.Rows.Count > 0)
                            {
                                var sRow = sdt.Rows[0];
                                string movieId = sRow["MovieID"] != DBNull.Value ? sRow["MovieID"].ToString() : "0";
                                string theatreId = sRow["TheatreID"] != DBNull.Value ? sRow["TheatreID"].ToString() : "0";
                                string hallId = sRow["HallID"] != DBNull.Value ? sRow["HallID"].ToString() : "0";

                                // Ensure lists are populated
                                if (ddlMovies.Items.FindByValue(movieId) != null)
                                {
                                    ddlMovies.SelectedValue = movieId;
                                    // populate theatres
                                    ddlMovies_SelectedIndexChanged(null, EventArgs.Empty);
                                }

                                if (ddlTheatres.Items.FindByValue(theatreId) != null)
                                {
                                    ddlTheatres.SelectedValue = theatreId;
                                    ddlTheatres_SelectedIndexChanged(null, EventArgs.Empty);
                                }

                                if (ddlHalls.Items.FindByValue(hallId) != null)
                                {
                                    ddlHalls.SelectedValue = hallId;
                                    ddlHalls_SelectedIndexChanged(null, EventArgs.Empty);
                                }

                                if (ddlShows.Items.FindByValue(showId.ToString()) != null)
                                {
                                    ddlShows.SelectedValue = showId.ToString();
                                    // Selecting show will load seats and calculate price
                                    ddlShows_SelectedIndexChanged(null, EventArgs.Empty);
                                }
                            }
                        }
                    }

                    // select user
                    if (userObj != null && userObj != DBNull.Value)
                    {
                        string userId = userObj.ToString();
                        if (ddlUsers.Items.FindByValue(userId) != null)
                            ddlUsers.SelectedValue = userId;
                    }

                    // mark seats for this booking
                    try
                    {
                        using (var tCmd = conn.CreateCommand())
                        {
                            tCmd.CommandText = "SELECT SeatID FROM Ticket WHERE BookingID = :Bid";
                            tCmd.Parameters.Add("Bid", OracleDbType.Decimal).Value = bookingId;

                            var tAdapter = new OracleDataAdapter(tCmd);
                            var tdt = new DataTable();
                            tAdapter.Fill(tdt);

                            var selectedSeatIds = new System.Collections.Generic.HashSet<string>();
                            foreach (DataRow tr in tdt.Rows)
                            {
                                if (tr["SeatID"] != DBNull.Value)
                                    selectedSeatIds.Add(tr["SeatID"].ToString());
                            }

                            foreach (System.Web.UI.WebControls.ListItem item in cblSeats.Items)
                            {
                                item.Selected = selectedSeatIds.Contains(item.Value);
                            }

                            // set ticket count accordingly
                            txtTicketCount.Text = selectedSeatIds.Count.ToString();
                            ValidateSeatSelection();
                        }
                    }
                    catch { /* non-fatal */ }

                    // Update UI
                    btnSave.Visible = false; // viewing, not saving
                    btnSave.Enabled = false;
                    pnlDetails.Visible = true;
                    detailHeader.InnerText = "Booking Details";

                    // Scroll into view
                    try
                    {
                        string script = "setTimeout(function(){var el=document.getElementById('" + pnlDetails.ClientID + "'); if(el){el.scrollIntoView({behavior:'smooth', block:'center'});} },100);";
                        ScriptManager.RegisterStartupScript(this, GetType(), "scrollToBooking", script, true);
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading booking details: " + ex.Message, true);
            }
        }

        protected void gvBookings_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                // Try to get booking id from CommandArgument first
                string idRaw = e.CommandArgument?.ToString();
                decimal id = 0;

                // Helper to resolve id from DataKeys if CommandArgument isn't a plain id
                Func<decimal> resolveFromNamingContainer = () =>
                {
                    try
                    {
                        var control = e.CommandSource as System.Web.UI.Control;
                        if (control != null)
                        {
                            var row = control.NamingContainer as System.Web.UI.WebControls.GridViewRow;
                            if (row != null && gvBookings.DataKeys != null && gvBookings.DataKeys.Count > row.RowIndex)
                            {
                                object key = gvBookings.DataKeys[row.RowIndex].Value;
                                if (key != null && key != DBNull.Value)
                                {
                                    return Convert.ToDecimal(key);
                                }
                            }
                        }
                    }
                    catch { }
                    return 0m;
                };

                if (!string.IsNullOrEmpty(idRaw) && decimal.TryParse(idRaw, out id))
                {
                    // parsed successfully
                }
                else
                {
                    // attempt to resolve from naming container / datakeys
                    id = resolveFromNamingContainer();
                }

                if (e.CommandName == "CancelBooking")
                {
                    if (id == 0)
                    {
                        ShowMessage("Error: Could not find Booking ID in the button click.", true);
                        return;
                    }
                    CancelBooking(id);
                }
                else if (e.CommandName == "View")
                {
                    if (id == 0)
                    {
                        ShowMessage("Error: Could not find Booking ID in the button click.", true);
                        return;
                    }
                    LoadDetails(id);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Grid command error: " + ex.Message, true);
            }
        }

        protected void txtTicketCount_TextChanged(object sender, EventArgs e)
        {
            CalculatePricePreview();
            ValidateSeatSelection();
        }

        protected void cblSeats_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateSeatSelection();
            CalculatePricePreview();
        }

        protected void chkFestive_CheckedChanged(object sender, EventArgs e)
        {
            CalculatePricePreview();
        }

        private void ValidateSeatSelection()
        {
            int requiredSeats = GetTicketCount();
            int selectedSeats = GetSelectedSeatIds().Length;

            if (selectedSeats > requiredSeats)
            {
                lblSeatError.Visible = true;
                lblSeatError.Text = $"You have selected too many seats. Please select exactly {requiredSeats} seat(s).";
                btnSave.Enabled = false;
            }
            else if (selectedSeats < requiredSeats)
            {
                lblSeatError.Visible = false;
                btnSave.Enabled = false;
            }
            else if (selectedSeats == requiredSeats && requiredSeats > 0)
            {
                lblSeatError.Visible = false;
                btnSave.Enabled = true; // All good
            }
        }

        private int GetTicketCount()
        {
            if (int.TryParse(txtTicketCount.Text, out int count))
            {
                return Math.Max(1, Math.Min(10, count));
            }
            return 1;
        }

        private string[] GetSelectedSeatIds()
        {
            var selected = new System.Collections.Generic.List<string>();
            foreach (System.Web.UI.WebControls.ListItem item in cblSeats.Items)
            {
                if (item.Selected) selected.Add(item.Value);
            }
            return selected.ToArray();
        }

        private void CalculatePricePreview()
        {
            if (ddlShows.SelectedValue == "0" || ddlMovies.SelectedValue == "0") 
            {
                lblPriceBreakdown.InnerText = "Select a show to calculate price.";
                lblTotalAmount.Text = "$0.00";
                hdnCalculatedAmount.Value = "0";
                return;
            }

            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    // Check if movie logic applies (Release Date within last 7 days)
                    cmd.CommandText = "SELECT ReleaseDate FROM Movie WHERE MovieID = :MovieId";
                    cmd.Parameters.Add("MovieId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlMovies.SelectedValue);
                    
                    conn.Open();
                    object releaseDateObj = cmd.ExecuteScalar();
                    bool isReleaseWeek = false;
                    
                    if (releaseDateObj != null && releaseDateObj != DBNull.Value)
                    {
                        DateTime releaseDate = Convert.ToDateTime(releaseDateObj);
                        if (DateTime.Now >= releaseDate && DateTime.Now <= releaseDate.AddDays(7))
                        {
                            isReleaseWeek = true;
                        }
                    }

                    int isFestive = chkFestive.Checked ? 1 : 0;
                    int releaseVal = isReleaseWeek ? 1 : 0;

                    // Fetch appropriate price from Price table exactly
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"SELECT Amount FROM Price 
                                        WHERE IsFestiveSeason = :Festive AND IsReleaseWeek = :Release";
                    cmd.Parameters.Add("Festive", OracleDbType.Decimal).Value = isFestive;
                    cmd.Parameters.Add("Release", OracleDbType.Decimal).Value = releaseVal;
                    
                    object priceObj = cmd.ExecuteScalar();
                    conn.Close();

                    decimal unitPrice = priceObj != null && priceObj != DBNull.Value ? Convert.ToDecimal(priceObj) : 10.0m; // Default $10 if matrix match fails

                    int tickets = GetTicketCount();
                    decimal total = unitPrice * tickets;

                    lblPriceBreakdown.InnerText = $"{tickets} ticket(s) x ${unitPrice:F2} " + 
                        (isReleaseWeek ? "(Release Week Pricing) " : "") + 
                        (isFestive == 1 ? "(Festive Pricing) " : "");

                    lblTotalAmount.Text = $"${total:F2}";
                    hdnCalculatedAmount.Value = total.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
            }
            catch (Exception ex)
            {
                lblPriceBreakdown.InnerText = "Error calculating price: " + ex.Message;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Test comment
            try
            {
                if (ddlUsers.SelectedIndex <= 0 && ddlUsers.Items.Count > 1)
                {
                    // pick first real user
                    for (int i = 1; i < ddlUsers.Items.Count; i++)
                    {
                        if (ddlUsers.Items[i].Value != "0")
                        {
                            ddlUsers.SelectedIndex = i;
                            break;
                        }
                    }
                }

                if ((ddlShows == null || ddlShows.SelectedIndex <= 0) && ddlMovies.Items.Count > 0)
                {
                    // try to find any available show from DB and select cascades accordingly
                    using (var conn = new OracleConnection(ConnectionString))
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT s.ShowID, s.MovieID, s.HallID, h.TheatreID
                                             FROM ShowTable s
                                             JOIN Hall h ON s.HallID = h.HallID
                                             WHERE ROWNUM = 1";
                        conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var showId = reader["ShowID"].ToString();
                                var movieId = reader["MovieID"].ToString();
                                var hallId = reader["HallID"].ToString();
                                var theatreId = reader["TheatreID"].ToString();

                                // set movie and run cascades
                                if (ddlMovies.Items.FindByValue(movieId) != null)
                                {
                                    ddlMovies.SelectedValue = movieId;
                                    ddlMovies_SelectedIndexChanged(null, EventArgs.Empty);
                                }

                                if (ddlTheatres.Items.FindByValue(theatreId) != null)
                                {
                                    ddlTheatres.SelectedValue = theatreId;
                                    ddlTheatres_SelectedIndexChanged(null, EventArgs.Empty);
                                }

                                if (ddlHalls.Items.FindByValue(hallId) != null)
                                {
                                    ddlHalls.SelectedValue = hallId;
                                    ddlHalls_SelectedIndexChanged(null, EventArgs.Empty);
                                }

                                // ensure shows populated then select
                                if (ddlShows.Items.FindByValue(showId) != null)
                                {
                                    ddlShows.SelectedValue = showId;
                                    ddlShows_SelectedIndexChanged(null, EventArgs.Empty);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // ignore auto-selection errors but report
                ShowMessage("Warning while auto-selecting defaults: " + ex.Message, true);
            }

            if (ddlUsers.SelectedValue == "0" || ddlShows.SelectedValue == "0")
            {
                ShowMessage("Please complete all selections before saving.", true);
                return;
            }

            var selectedSeats = GetSelectedSeatIds();
            int required = GetTicketCount();

            // If selected seats do not match required, try auto-select server-side if enough seats available
            if (selectedSeats.Length != required)
            {
                if (cblSeats.Items.Count >= required)
                {
                    // clear and select first N seats
                    cblSeats.ClearSelection();
                    for (int i = 0; i < required; i++)
                    {
                        cblSeats.Items[i].Selected = true;
                    }

                    selectedSeats = GetSelectedSeatIds();
                }
            }

            if (selectedSeats.Length != required)
            {
                ShowMessage($"Please select exactly {required} seats.", true);
                return;
            }

            decimal totalAmount = Convert.ToDecimal(hdnCalculatedAmount.Value, System.Globalization.CultureInfo.InvariantCulture);
            string paymentMethod = ddlPaymentMethod.SelectedValue;
            string confNumber = "CONF" + DateTime.Now.Ticks.ToString().Substring(10, 6);

            OracleTransaction transaction = null;

            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    // 1. Insert Payment
                    decimal paymentId;
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"INSERT INTO Payment (PaymentAmount, PaymentStatus, PaymentMethod, PaymentTime) 
                                            VALUES (:Amount, 'Completed', :Method, SYSTIMESTAMP) 
                                            RETURNING PaymentID INTO :OutId";
                        cmd.Parameters.Add("Amount", OracleDbType.Decimal).Value = totalAmount;
                        cmd.Parameters.Add("Method", OracleDbType.Varchar2).Value = paymentMethod;
                        
                        var outParam = new OracleParameter("OutId", OracleDbType.Decimal);
                        outParam.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(outParam);
                        
                        cmd.ExecuteNonQuery();
                        // Handle potential OracleDecimal parsing
                        if (outParam.Value is Oracle.ManagedDataAccess.Types.OracleDecimal oracleDecimal)
                            paymentId = oracleDecimal.Value;
                        else
                            paymentId = Convert.ToDecimal(outParam.Value);
                    }

                    // 2. Insert Booking
                    decimal bookingId;
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"INSERT INTO Booking (BookingTime, ReservationDate, ConfirmationNumber, ShowID, PaymentID, UserID, BookingStatus) 
                                            VALUES (SYSTIMESTAMP, SYSDATE, :Conf, :ShowId, :PayId, :UserId, 'Confirmed') 
                                            RETURNING BookingID INTO :OutId";
                        cmd.Parameters.Add("Conf", OracleDbType.Varchar2).Value = confNumber;
                        cmd.Parameters.Add("ShowId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlShows.SelectedValue);
                        cmd.Parameters.Add("PayId", OracleDbType.Decimal).Value = paymentId;
                        cmd.Parameters.Add("UserId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlUsers.SelectedValue);
                        
                        var outParam = new OracleParameter("OutId", OracleDbType.Decimal);
                        outParam.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(outParam);
                        
                        cmd.ExecuteNonQuery();
                        if (outParam.Value is Oracle.ManagedDataAccess.Types.OracleDecimal oracleDecimal)
                            bookingId = oracleDecimal.Value;
                        else
                            bookingId = Convert.ToDecimal(outParam.Value);
                    }

                    // Determine Price ID for tickets
                    decimal priceId = DeterminePriceId(conn, transaction);

                    // 3. Insert Tickets
                    foreach (var seatId in selectedSeats)
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = transaction;
                            cmd.CommandText = @"INSERT INTO Ticket (TicketNumber, TicketStatus, TicketType, BookingID, SeatID, PriceID) 
                                                VALUES (:TicketNum, 'Booked', 'Standard', :BookingId, :SeatId, :PriceId)";
                            cmd.Parameters.Add("TicketNum", OracleDbType.Varchar2).Value = "TKT" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
                            cmd.Parameters.Add("BookingId", OracleDbType.Decimal).Value = bookingId;
                            cmd.Parameters.Add("SeatId", OracleDbType.Decimal).Value = Convert.ToDecimal(seatId);
                            cmd.Parameters.Add("PriceId", OracleDbType.Decimal).Value = priceId;
                            
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    
                    ShowMessage($"Booking Successful! Confirmation Number: {confNumber}", false);
                    ClearDetails();
                    pnlDetails.Visible = false;
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try { transaction.Rollback(); } catch { }
                }
                ShowMessage("Error saving booking transaction: " + ex.Message, true);
            }
        }

        private decimal DeterminePriceId(OracleConnection conn, OracleTransaction trans)
        {
            // Same logic as preview to get PriceID
            bool isReleaseWeek = false;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = trans;
                cmd.CommandText = "SELECT ReleaseDate FROM Movie WHERE MovieID = :MovieId";
                cmd.Parameters.Add("MovieId", OracleDbType.Decimal).Value = Convert.ToDecimal(ddlMovies.SelectedValue);
                object releaseDateObj = cmd.ExecuteScalar();
                if (releaseDateObj != null && releaseDateObj != DBNull.Value)
                {
                    DateTime releaseDate = Convert.ToDateTime(releaseDateObj);
                    if (DateTime.Now >= releaseDate && DateTime.Now <= releaseDate.AddDays(7))
                        isReleaseWeek = true;
                }
            }

            int isFestive = chkFestive.Checked ? 1 : 0;
            int releaseVal = isReleaseWeek ? 1 : 0;

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = trans;
                cmd.CommandText = "SELECT PriceID FROM Price WHERE IsFestiveSeason = :Festive AND IsReleaseWeek = :Release";
                cmd.Parameters.Add("Festive", OracleDbType.Decimal).Value = isFestive;
                cmd.Parameters.Add("Release", OracleDbType.Decimal).Value = releaseVal;
                
                object priceIdObj = cmd.ExecuteScalar();
                if (priceIdObj != null && priceIdObj != DBNull.Value)
                {
                    return Convert.ToDecimal(priceIdObj);
                }
            }
            
            // Fallback price ID if matrix misses (e.g., ID 1)
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = trans;
                cmd.CommandText = "SELECT MIN(PriceID) FROM Price";
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private void CancelBooking(decimal id)
        {
            try
            {
                // Server-side require a cancellation reason (in case JS is bypassed)
                string reason = string.Empty;
                if (hdnCancelReason != null)
                    reason = (hdnCancelReason.Value ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(reason))
                {
                    ShowMessage("Cancellation reason is required.", true);
                    return;
                }

                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    // Update status to 'Cancelled'
                    cmd.CommandText = "UPDATE Booking SET BookingStatus = 'Cancelled' WHERE BookingID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        try
                        {
                            using (var ins = conn.CreateCommand())
                            {
                                ins.CommandText = "INSERT INTO Cancellation (BookingID, CancellationTime, CancellationReason, CancellationStatus) VALUES (:Bid, SYSTIMESTAMP, :Reason, 'Processed')";
                                ins.Parameters.Add("Bid", OracleDbType.Decimal).Value = id;
                                ins.Parameters.Add("Reason", OracleDbType.Varchar2).Value = reason;
                                ins.ExecuteNonQuery();
                            }
                        }
                        catch
                        {
                            // fallback: insert without BookingID
                            try
                            {
                                using (var ins = conn.CreateCommand())
                                {
                                    ins.CommandText = "INSERT INTO Cancellation (CancellationTime, CancellationReason, CancellationStatus) VALUES (SYSTIMESTAMP, :Reason, 'Processed')";
                                    ins.Parameters.Add("Reason", OracleDbType.Varchar2).Value = reason;
                                    ins.ExecuteNonQuery();
                                }
                            }
                            catch { /* ignore recording errors */ }
                        }

                        // clear hidden field so subsequent operations are clean
                        if (hdnCancelReason != null) hdnCancelReason.Value = string.Empty;

                        ShowMessage($"Booking {id} cancelled successfully.", false);
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Cancellation failed. Booking record was not found.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("invalid identifier") || ex.Message.Contains("ORA-00904"))
                {
                    AddStatusColumn();
                    CancelBooking(id); // Retry
                }
                else
                {
                    ShowMessage("Database Error during cancellation: " + ex.Message, true);
                }
            }
        }

        private void AddStatusColumn()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "ALTER TABLE Booking ADD BookingStatus VARCHAR2(20) DEFAULT 'Confirmed'";
                    cmd.ExecuteNonQuery();
                    
                    cmd.CommandText = "UPDATE Booking SET BookingStatus = 'Confirmed' WHERE BookingStatus IS NULL";
                    cmd.ExecuteNonQuery();
                }
            }
            catch { /* Ignore if column exists */ }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearDetails();
            ViewState[ViewStateKey] = null;
            pnlDetails.Visible = false;
        }

        private void ResetCascade(int level)
        {
            if (level <= 1)
            {
                ddlTheatres.Items.Clear();
                ddlTheatres.Enabled = false;
            }
            if (level <= 2)
            {
                ddlHalls.Items.Clear();
                ddlHalls.Enabled = false;
            }
            if (level <= 3)
            {
                ddlShows.Items.Clear();
                ddlShows.Enabled = false;
            }
            if (level <= 4)
            {
                cblSeats.Items.Clear();
                lblSeatInstruction.Text = "Please select a show first.";
                txtTicketCount.Text = "1";
                lblSeatError.Visible = false;
                btnSave.Enabled = false;
                CalculatePricePreview();
            }
        }

        private void ClearDetails()
        {
            ddlUsers.SelectedIndex = 0;
            ddlMovies.SelectedIndex = 0;
            txtTicketCount.Text = "1";
            chkFestive.Checked = false;
            ddlPaymentMethod.SelectedIndex = 0;
            ResetCascade(1);
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Maroon : System.Drawing.Color.Green;
        }
    }
}
