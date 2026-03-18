using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class HallDetails : Page
    {
        private const string ViewStateKey = "Current_HallId";
        private string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindTheatres();
                    BindGrid();
                    pnlDetails.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading page: " + ex.Message, true);
            }
        }

        private void BindTheatres()
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT TheatreID, TheatreName FROM Theatre ORDER BY TheatreName";
                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    ddlTheatres.DataSource = dt;
                    ddlTheatres.DataTextField = "TheatreName";
                    ddlTheatres.DataValueField = "TheatreID";
                    ddlTheatres.DataBind();

                    ddlTheatres.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Theatre --", "0"));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading theatres: " + ex.Message, true);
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
                        cmd.CommandText = @"SELECT h.HallID, h.HallName, h.HallCapacity, h.HallType, h.ExperienceType, t.TheatreName
                                            FROM Hall h
                                            JOIN Theatre t ON h.TheatreID = t.TheatreID
                                            WHERE LOWER(h.HallName) LIKE '%' || LOWER(:search_term) || '%'
                                            ORDER BY h.HallName";
                        cmd.Parameters.Add("search_term", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = @"SELECT h.HallID, h.HallName, h.HallCapacity, h.HallType, h.ExperienceType, t.TheatreName
                                            FROM Hall h
                                            JOIN Theatre t ON h.TheatreID = t.TheatreID
                                            ORDER BY h.HallName";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvHalls.DataSource = dt;
                    gvHalls.DataBind();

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
            detailHeader.InnerText = "Add New Hall";
        }

        protected void gvHalls_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandArgument == null) return;
                var idObj = e.CommandArgument;
                if (!int.TryParse(idObj.ToString(), out var id))
                {
                    ShowMessage("Invalid Hall ID.", true);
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
                        DeleteHall(id);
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
                    cmd.CommandText = @"SELECT HallID, HallName, HallCapacity, HallType, ExperienceType, TheatreID
                                        FROM Hall
                                        WHERE HallID = :p_id";
                    cmd.Parameters.Add("p_id", OracleDbType.Decimal).Value = id;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("Hall not found.", true);
                        return;
                    }

                    var row = dt.Rows[0];
                    txtName.Text = Convert.ToString(row["HallName"]);
                    txtCapacity.Text = row["HallCapacity"] != DBNull.Value ? Convert.ToString(row["HallCapacity"]) : string.Empty;
                    txtType.Text = Convert.ToString(row["HallType"]);
                    txtExperience.Text = Convert.ToString(row["ExperienceType"]);
                    ddlTheatres.SelectedValue = row["TheatreID"] != DBNull.Value ? Convert.ToString(row["TheatreID"]) : "0";

                    ViewState[ViewStateKey] = id;
                    pnlDetails.Visible = true;
                    btnSave.Visible = !forEdit;
                    btnUpdate.Visible = forEdit;
                    detailHeader.InnerText = forEdit ? "Edit Hall" : "View Hall";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading hall: " + ex.Message, true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO Hall (HallName, HallCapacity, HallType, ExperienceType, TheatreID)
                                        VALUES (:p_name, :p_capacity, :p_type, :p_experience, :p_theatreid)";
                    cmd.Parameters.Add("p_name", OracleDbType.Varchar2).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("p_capacity", OracleDbType.Decimal).Value = ConvertToNullableDecimal(txtCapacity.Text);
                    cmd.Parameters.Add("p_type", OracleDbType.Varchar2).Value = txtType.Text.Trim();
                    cmd.Parameters.Add("p_experience", OracleDbType.Varchar2).Value = txtExperience.Text.Trim();
                    cmd.Parameters.Add("p_theatreid", OracleDbType.Decimal).Value = ddlTheatres.SelectedValue;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Hall added successfully.", false);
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
                ShowMessage("Error saving hall: " + ex.Message, true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState[ViewStateKey] == null)
                {
                    ShowMessage("No hall selected for update.", true);
                    return;
                }

                var id = Convert.ToInt32(ViewState[ViewStateKey]);

                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE Hall
                                        SET HallName = :p_name,
                                            HallCapacity = :p_capacity,
                                            HallType = :p_type,
                                            ExperienceType = :p_experience,
                                            TheatreID = :p_theatreid
                                        WHERE HallID = :p_id";
                    cmd.Parameters.Add("p_name", OracleDbType.Varchar2).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("p_capacity", OracleDbType.Decimal).Value = ConvertToNullableDecimal(txtCapacity.Text);
                    cmd.Parameters.Add("p_type", OracleDbType.Varchar2).Value = txtType.Text.Trim();
                    cmd.Parameters.Add("p_experience", OracleDbType.Varchar2).Value = txtExperience.Text.Trim();
                    cmd.Parameters.Add("p_theatreid", OracleDbType.Decimal).Value = ddlTheatres.SelectedValue;
                    cmd.Parameters.Add("p_id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Hall updated successfully.", false);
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
                ShowMessage("Error updating hall: " + ex.Message, true);
            }
        }

        private void DeleteHall(int id)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"DELETE FROM Hall WHERE HallID = :p_id";
                    cmd.Parameters.Add("p_id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Hall deleted.", false);
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Delete failed. Hall may have related records.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting hall: " + ex.Message, true);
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
            txtName.Text = string.Empty;
            txtCapacity.Text = string.Empty;
            txtType.Text = string.Empty;
            txtExperience.Text = string.Empty;
            ddlTheatres.SelectedIndex = 0;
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
