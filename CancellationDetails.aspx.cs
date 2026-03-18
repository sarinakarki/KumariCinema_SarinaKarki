using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class CancellationDetails : Page
    {
        private string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["OracleConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    // initialize
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading page: " + ex.Message, true);
            }
        }

        private void BindGrid(string reason = null, DateTime? from = null, DateTime? to = null, string status = null)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    var sql = "SELECT CancellationID, CancellationTime, CancellationReason, CancellationStatus FROM Cancellation WHERE 1=1";
                    if (!string.IsNullOrWhiteSpace(reason))
                    {
                        sql += " AND LOWER(CancellationReason) LIKE '%' || LOWER(:Reason) || '%'";
                        cmd.Parameters.Add("Reason", OracleDbType.Varchar2).Value = reason.Trim();
                    }
                    if (from.HasValue)
                    {
                        sql += " AND CancellationTime >= :FromDate";
                        cmd.Parameters.Add("FromDate", OracleDbType.Date).Value = from.Value;
                    }
                    if (to.HasValue)
                    {
                        sql += " AND CancellationTime <= :ToDate";
                        cmd.Parameters.Add("ToDate", OracleDbType.Date).Value = to.Value;
                    }
                    if (!string.IsNullOrWhiteSpace(status))
                    {
                        sql += " AND CancellationStatus = :Status";
                        cmd.Parameters.Add("Status", OracleDbType.Varchar2).Value = status;
                    }

                    sql += " ORDER BY CancellationTime DESC";
                    cmd.CommandText = sql;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvCancellations.DataSource = dt;
                    gvCancellations.DataBind();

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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            DateTime? from = null, to = null;
            if (DateTime.TryParse(txtFromDate.Text, out DateTime f)) from = f;
            if (DateTime.TryParse(txtToDate.Text, out DateTime t)) to = t;

            BindGrid(txtReasonFilter.Text, from, to, ddlStatusFilter.SelectedValue);
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtReasonFilter.Text = string.Empty;
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            ddlStatusFilter.SelectedIndex = 0;
            BindGrid();
        }

        protected void gvCancellations_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvCancellations.PageIndex = e.NewPageIndex;
            btnFilter_Click(null, null);
        }

        protected void gvCancellations_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            // read-only grid currently - no row commands expected
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Maroon : System.Drawing.Color.Green;
        }
    }
}
