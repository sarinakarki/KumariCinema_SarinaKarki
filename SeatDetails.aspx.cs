using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class SeatDetails : Page
    {
        private const string ViewStateKey = "Current_SeatId";
        private string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindHalls();
                    BindGrid();
                    pnlDetails.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading page: " + ex.Message, true);
            }
        }

        private void BindHalls()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT HallID, HallName FROM Hall ORDER BY HallName";
                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    ddlHalls.DataSource = dt;
                    ddlHalls.DataTextField = "HallName";
                    ddlHalls.DataValueField = "HallID";
                    ddlHalls.DataBind();
                    ddlHalls.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Hall --", "0"));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading halls: " + ex.Message, true);
            }
        }

        private void BindGrid(string search = null)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        cmd.CommandText = @"SELECT s.SeatID, s.SeatRow, s.SeatNumber, s.IsAvailable, h.HallName
                                            FROM Seat s
                                            JOIN Hall h ON s.HallID = h.HallID
                                            WHERE LOWER(s.SeatRow) LIKE '%' || LOWER(:search_term) || '%'
                                            ORDER BY s.SeatRow, s.SeatNumber";
                        cmd.Parameters.Add("search_term", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = @"SELECT s.SeatID, s.SeatRow, s.SeatNumber, s.IsAvailable, h.HallName
                                            FROM Seat s
                                            JOIN Hall h ON s.HallID = h.HallID
                                            ORDER BY s.SeatRow, s.SeatNumber";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvSeats.DataSource = dt;
                    gvSeats.DataBind();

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

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearDetails();
            ViewState[ViewStateKey] = null;
            btnSave.Visible = true;
            btnUpdate.Visible = false;
            pnlDetails.Visible = true;
            detailHeader.InnerText = "Add New Seat";
        }

        protected void gvSeats_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandArgument == null) return;
                var idObj = e.CommandArgument;
                if (!int.TryParse(idObj.ToString(), out var id))
                {
                    ShowMessage("Invalid Seat ID.", true);
                    return;
                }

                switch (e.CommandName)
                {
                    case "View":
                        LoadDetails(id, false);
                        break;
                    case "EditItem":
                        LoadDetails(id, true);
                        break;
                    case "DeleteItem":
                        DeleteSeat(id);
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Grid command error: " + ex.Message, true);
            }
        }

        private void LoadDetails(int id, bool forEdit)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT SeatID, SeatRow, SeatNumber, IsAvailable, HallID
                                        FROM Seat
                                        WHERE SeatID = :p_id";
                    cmd.Parameters.Add("p_id", OracleDbType.Decimal).Value = id;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("Seat not found.", true);
                        return;
                    }

                    var row = dt.Rows[0];
                    txtRow.Text = Convert.ToString(row["SeatRow"]);
                    txtNumber.Text = row["SeatNumber"] != DBNull.Value ? Convert.ToString(row["SeatNumber"]) : string.Empty;
                    chkAvailable.Checked = row["IsAvailable"] != DBNull.Value && Convert.ToInt32(row["IsAvailable"]) == 1;
                    ddlHalls.SelectedValue = row["HallID"] != DBNull.Value ? Convert.ToString(row["HallID"]) : "0";

                    ViewState[ViewStateKey] = id;
                    pnlDetails.Visible = true;
                    btnSave.Visible = !forEdit;
                    btnUpdate.Visible = forEdit;
                    detailHeader.InnerText = forEdit ? "Edit Seat" : "View Seat";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading seat: " + ex.Message, true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO Seat (SeatRow, SeatNumber, IsAvailable, HallID)
                                        VALUES (:p_row, :p_number, :p_available, :p_hallid)";
                    cmd.Parameters.Add("p_row", OracleDbType.Varchar2).Value = txtRow.Text.Trim();
                    cmd.Parameters.Add("p_number", OracleDbType.Decimal).Value = ConvertToNullableDecimal(txtNumber.Text);
                    cmd.Parameters.Add("p_available", OracleDbType.Decimal).Value = chkAvailable.Checked ? 1 : 0;
                    cmd.Parameters.Add("p_hallid", OracleDbType.Decimal).Value = ddlHalls.SelectedValue;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Seat added successfully.", false);
                        ClearDetails();
                        pnlDetails.Visible = false;
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Insert failed.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving seat: " + ex.Message, true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState[ViewStateKey] == null)
                {
                    ShowMessage("No seat selected for update.", true);
                    return;
                }

                var id = Convert.ToInt32(ViewState[ViewStateKey]);

                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE Seat
                                        SET SeatRow = :p_row,
                                            SeatNumber = :p_number,
                                            IsAvailable = :p_available,
                                            HallID = :p_hallid
                                        WHERE SeatID = :p_id";
                    cmd.Parameters.Add("p_row", OracleDbType.Varchar2).Value = txtRow.Text.Trim();
                    cmd.Parameters.Add("p_number", OracleDbType.Decimal).Value = ConvertToNullableDecimal(txtNumber.Text);
                    cmd.Parameters.Add("p_available", OracleDbType.Decimal).Value = chkAvailable.Checked ? 1 : 0;
                    cmd.Parameters.Add("p_hallid", OracleDbType.Decimal).Value = ddlHalls.SelectedValue;
                    cmd.Parameters.Add("p_id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Seat updated successfully.", false);
                        ViewState[ViewStateKey] = null;
                        pnlDetails.Visible = false;
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Update failed.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating seat: " + ex.Message, true);
            }
        }

        private void DeleteSeat(int id)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"DELETE FROM Seat WHERE SeatID = :p_id";
                    cmd.Parameters.Add("p_id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Seat deleted.", false);
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Delete failed. Seat may have related records.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting seat: " + ex.Message, true);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearDetails();
            ViewState[ViewStateKey] = null;
            pnlDetails.Visible = false;
        }

        private void ClearDetails()
        {
            txtRow.Text = string.Empty;
            txtNumber.Text = string.Empty;
            chkAvailable.Checked = false;
            ddlHalls.SelectedIndex = 0;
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
