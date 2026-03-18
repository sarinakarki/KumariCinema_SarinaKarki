using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class CustomerDetails : Page
    {
        private const string ViewStateKey = "Current_UserId";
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
                        cmd.CommandText = @"SELECT UserID, UserName, Email, ContactNumber
                                            FROM Users
                                            WHERE LOWER(UserName) LIKE '%' || LOWER(:Search) || '%'
                                            OR LOWER(Email) LIKE '%' || LOWER(:Search) || '%'
                                            ORDER BY UserName";
                        cmd.Parameters.Add("Search", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = @"SELECT UserID, UserName, Email, ContactNumber
                                            FROM Users
                                            ORDER BY UserName";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvUsers.DataSource = dt;
                    gvUsers.DataBind();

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
            detailHeader.InnerText = "Add New User";
        }

        protected void gvUsers_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandArgument == null) return;
                var idObj = e.CommandArgument;
                if (!int.TryParse(idObj.ToString(), out var id))
                {
                    ShowMessage("Invalid User ID.", true);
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
                        DeleteUser(id);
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
                    cmd.CommandText = @"SELECT UserID, UserName, ContactNumber, Email, Address
                                        FROM Users
                                        WHERE UserID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("User not found.", true);
                        return;
                    }

                    var row = dt.Rows[0];
                    txtName.Text = Convert.ToString(row["UserName"]);
                    txtContact.Text = Convert.ToString(row["ContactNumber"]);
                    txtEmail.Text = Convert.ToString(row["Email"]);
                    txtAddress.Text = Convert.ToString(row["Address"]);

                    ViewState[ViewStateKey] = id;
                    pnlDetails.Visible = true;
                    btnSave.Visible = !forEdit;
                    btnUpdate.Visible = forEdit;
                    detailHeader.InnerText = forEdit ? "Edit User" : "View User";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading user: " + ex.Message, true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO Users (UserName, ContactNumber, Email, Address, Password)
                                        VALUES (:Name, :Contact, :Email, :Address, :Password)";
                    cmd.Parameters.Add("Name", OracleDbType.Varchar2).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("Contact", OracleDbType.Varchar2).Value = txtContact.Text.Trim();
                    cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("Address", OracleDbType.Varchar2).Value = txtAddress.Text.Trim();
                    cmd.Parameters.Add("Password", OracleDbType.Varchar2).Value = txtPassword.Text; // Consider hashing in real app

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("User added successfully.", false);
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
                ShowMessage("Error saving user: " + ex.Message, true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState[ViewStateKey] == null)
                {
                    ShowMessage("No user selected for update.", true);
                    return;
                }

                var id = Convert.ToInt32(ViewState[ViewStateKey]);

                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE Users
                                        SET UserName = :Name,
                                            ContactNumber = :Contact,
                                            Email = :Email,
                                            Address = :Address,
                                            Password = :Password
                                        WHERE UserID = :Id";
                    cmd.Parameters.Add("Name", OracleDbType.Varchar2).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("Contact", OracleDbType.Varchar2).Value = txtContact.Text.Trim();
                    cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("Address", OracleDbType.Varchar2).Value = txtAddress.Text.Trim();
                    cmd.Parameters.Add("Password", OracleDbType.Varchar2).Value = txtPassword.Text; // Consider hashing
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("User updated successfully.", false);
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
                ShowMessage("Error updating user: " + ex.Message, true);
            }
        }

        private void DeleteUser(int id)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"DELETE FROM Users WHERE UserID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = id;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("User deleted.", false);
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Delete failed. User may have related records.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting user: " + ex.Message, true);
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
            txtContact.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Maroon : System.Drawing.Color.Green;
        }
    }
}
