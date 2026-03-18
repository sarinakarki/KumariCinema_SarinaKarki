using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class TheatreDetails : Page
    {
        private const string ViewStateKey = "Current_TheatreId";
        private string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindGrid();
                    pnlDetails.Visible = false;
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
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        cmd.CommandText = @"SELECT TheatreID, TheatreName, TheatreCity, TheatreContactNumber
                                            FROM Theatre
                                            WHERE LOWER(TheatreName) LIKE '%' || LOWER(:Search) || '%'
                                            ORDER BY TheatreName";
                        cmd.Parameters.Add("Search", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = @"SELECT TheatreID, TheatreName, TheatreCity, TheatreContactNumber
                                            FROM Theatre
                                            ORDER BY TheatreName";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvTheatres.DataSource = dt;
                    gvTheatres.DataBind();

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
            detailHeader.InnerText = "Add New Theatre";
        }

        protected void gvTheatres_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandArgument == null) return;
                var idObj = e.CommandArgument;
                if (!int.TryParse(idObj.ToString(), out var id))
                {
                    ShowMessage("Invalid Theatre ID.", true);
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
                        DeleteTheatre(id);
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
                    cmd.CommandText = @"SELECT TheatreID, TheatreName, TheatreCity, TheatreAddress, TheatreContactNumber
                                        FROM Theatre
                                        WHERE TheatreID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("Theatre not found.", true);
                        return;
                    }

                    var row = dt.Rows[0];
                    txtName.Text = Convert.ToString(row["TheatreName"]);
                    txtCity.Text = Convert.ToString(row["TheatreCity"]);
                    txtAddress.Text = Convert.ToString(row["TheatreAddress"]);
                    txtContact.Text = Convert.ToString(row["TheatreContactNumber"]);

                    ViewState[ViewStateKey] = id;
                    pnlDetails.Visible = true;
                    btnSave.Visible = !forEdit;
                    btnUpdate.Visible = forEdit;
                    detailHeader.InnerText = forEdit ? "Edit Theatre" : "View Theatre";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading theatre: " + ex.Message, true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO Theatre (TheatreName, TheatreCity, TheatreAddress, TheatreContactNumber)
                                        VALUES (:Name, :City, :Address, :Contact)";
                    cmd.Parameters.Add("Name", OracleDbType.Varchar2).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("City", OracleDbType.Varchar2).Value = txtCity.Text.Trim();
                    cmd.Parameters.Add("Address", OracleDbType.Varchar2).Value = txtAddress.Text.Trim();
                    cmd.Parameters.Add("Contact", OracleDbType.Varchar2).Value = txtContact.Text.Trim();

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Theatre added successfully.", false);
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
                ShowMessage("Error saving theatre: " + ex.Message, true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState[ViewStateKey] == null)
                {
                    ShowMessage("No theatre selected for update.", true);
                    return;
                }

                var id = Convert.ToInt32(ViewState[ViewStateKey]);

                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE Theatre
                                        SET TheatreName = :Name,
                                            TheatreCity = :City,
                                            TheatreAddress = :Address,
                                            TheatreContactNumber = :Contact
                                        WHERE TheatreID = :Id";
                    cmd.Parameters.Add("Name", OracleDbType.Varchar2).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("City", OracleDbType.Varchar2).Value = txtCity.Text.Trim();
                    cmd.Parameters.Add("Address", OracleDbType.Varchar2).Value = txtAddress.Text.Trim();
                    cmd.Parameters.Add("Contact", OracleDbType.Varchar2).Value = txtContact.Text.Trim();
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Theatre updated successfully.", false);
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
                ShowMessage("Error updating theatre: " + ex.Message, true);
            }
        }

        private void DeleteTheatre(int id)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"DELETE FROM Theatre WHERE TheatreID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Theatre deleted.", false);
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Delete failed. Theatre may have related records.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting theatre: " + ex.Message, true);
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
            txtCity.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtContact.Text = string.Empty;
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Maroon : System.Drawing.Color.Green;
        }
    }
}
