using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class ShowTableDetails : Page
    {
        private const string ViewStateKey = "Current_ShowId";
        private string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindMovies();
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

        private void BindMovies()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT MovieID, MovieTitle FROM Movie ORDER BY MovieTitle";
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
                        cmd.CommandText = @"SELECT s.ShowID, s.ShowDate, s.ShowTime, m.MovieTitle, h.HallName
                                            FROM ShowTable s
                                            JOIN Movie m ON s.MovieID = m.MovieID
                                            JOIN Hall h ON s.HallID = h.HallID
                                            WHERE LOWER(m.MovieTitle) LIKE '%' || LOWER(:Search) || '%'
                                            ORDER BY s.ShowDate, s.ShowTime";
                        cmd.Parameters.Add("Search", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = @"SELECT s.ShowID, s.ShowDate, s.ShowTime, m.MovieTitle, h.HallName
                                            FROM ShowTable s
                                            JOIN Movie m ON s.MovieID = m.MovieID
                                            JOIN Hall h ON s.HallID = h.HallID
                                            ORDER BY s.ShowDate, s.ShowTime";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvShows.DataSource = dt;
                    gvShows.DataBind();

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
            detailHeader.InnerText = "Add New Show";
        }

        protected void gvShows_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandArgument == null) return;
                var idObj = e.CommandArgument;
                if (!int.TryParse(idObj.ToString(), out var id))
                {
                    ShowMessage("Invalid Show ID.", true);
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
                        DeleteShow(id);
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
                    cmd.CommandText = @"SELECT ShowID, ShowDate, ShowTime, StartTime, EndTime, MovieID, HallID
                                        FROM ShowTable
                                        WHERE ShowID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("Show not found.", true);
                        return;
                    }

                    var row = dt.Rows[0];
                    txtDate.Text = row["ShowDate"] != DBNull.Value ? Convert.ToDateTime(row["ShowDate"]).ToString("yyyy-MM-dd") : string.Empty;
                    txtTime.Text = Convert.ToString(row["ShowTime"]);
                    txtStartTime.Text = Convert.ToString(row["StartTime"]);
                    txtEndTime.Text = Convert.ToString(row["EndTime"]);
                    ddlMovies.SelectedValue = row["MovieID"] != DBNull.Value ? Convert.ToString(row["MovieID"]) : "0";
                    ddlHalls.SelectedValue = row["HallID"] != DBNull.Value ? Convert.ToString(row["HallID"]) : "0";

                    ViewState[ViewStateKey] = id;
                    pnlDetails.Visible = true;
                    btnSave.Visible = !forEdit;
                    btnUpdate.Visible = forEdit;
                    detailHeader.InnerText = forEdit ? "Edit Show" : "View Show";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading show: " + ex.Message, true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO ShowTable (ShowDate, ShowTime, StartTime, EndTime, MovieID, HallID)
                                        VALUES (:ShowDate, :ShowTime, :StartTime, :EndTime, :MovieId, :HallId)";
                    cmd.Parameters.Add("ShowDate", OracleDbType.Date).Value = ConvertToNullableDate(txtDate.Text);
                    cmd.Parameters.Add("ShowTime", OracleDbType.Varchar2).Value = txtTime.Text.Trim();
                    cmd.Parameters.Add("StartTime", OracleDbType.Varchar2).Value = txtStartTime.Text.Trim();
                    cmd.Parameters.Add("EndTime", OracleDbType.Varchar2).Value = txtEndTime.Text.Trim();
                    cmd.Parameters.Add("MovieId", OracleDbType.Decimal).Value = ddlMovies.SelectedValue;
                    cmd.Parameters.Add("HallId", OracleDbType.Decimal).Value = ddlHalls.SelectedValue;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Show added successfully.", false);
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
                ShowMessage("Error saving show: " + ex.Message, true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState[ViewStateKey] == null)
                {
                    ShowMessage("No show selected for update.", true);
                    return;
                }

                var id = Convert.ToInt32(ViewState[ViewStateKey]);

                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE ShowTable
                                        SET ShowDate = :ShowDate,
                                            ShowTime = :ShowTime,
                                            StartTime = :StartTime,
                                            EndTime = :EndTime,
                                            MovieID = :MovieId,
                                            HallID = :HallId
                                        WHERE ShowID = :Id";
                    cmd.Parameters.Add("ShowDate", OracleDbType.Date).Value = ConvertToNullableDate(txtDate.Text);
                    cmd.Parameters.Add("ShowTime", OracleDbType.Varchar2).Value = txtTime.Text.Trim();
                    cmd.Parameters.Add("StartTime", OracleDbType.Varchar2).Value = txtStartTime.Text.Trim();
                    cmd.Parameters.Add("EndTime", OracleDbType.Varchar2).Value = txtEndTime.Text.Trim();
                    cmd.Parameters.Add("MovieId", OracleDbType.Decimal).Value = ddlMovies.SelectedValue;
                    cmd.Parameters.Add("HallId", OracleDbType.Decimal).Value = ddlHalls.SelectedValue;
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Show updated successfully.", false);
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
                ShowMessage("Error updating show: " + ex.Message, true);
            }
        }

        private void DeleteShow(int id)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"DELETE FROM ShowTable WHERE ShowID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Show deleted.", false);
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Delete failed. Show may have related records.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting show: " + ex.Message, true);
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
            txtDate.Text = string.Empty;
            txtTime.Text = string.Empty;
            txtStartTime.Text = string.Empty;
            txtEndTime.Text = string.Empty;
            ddlMovies.SelectedIndex = 0;
            ddlHalls.SelectedIndex = 0;
        }

        private DateTime? ConvertToNullableDate(string input)
        {
            if (DateTime.TryParse(input, out var dt)) return dt;
            return null;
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
