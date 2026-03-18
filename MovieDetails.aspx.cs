using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace WebApplication1
{
    public partial class MovieDetails : Page
    {
        private const string ViewStateKey = "Current_MovieId";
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
                        cmd.CommandText = @"SELECT MovieID, MovieTitle, MovieDuration, MovieLanguage, Rating, ReleaseDate
                                            FROM Movie
                                            WHERE LOWER(MovieTitle) LIKE '%' || LOWER(:Search) || '%'
                                            ORDER BY MovieTitle";
                        cmd.Parameters.Add("Search", OracleDbType.Varchar2).Value = search.Trim();
                    }
                    else
                    {
                        cmd.CommandText = @"SELECT MovieID, MovieTitle, MovieDuration, MovieLanguage, Rating, ReleaseDate
                                            FROM Movie
                                            ORDER BY MovieTitle";
                    }

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    gvMovies.DataSource = dt;
                    gvMovies.DataBind();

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
            detailHeader.InnerText = "Add New Movie";
        }

        protected void gvMovies_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandArgument == null) return;
                var idObj = e.CommandArgument;
                if (!int.TryParse(idObj.ToString(), out var movieId))
                {
                    ShowMessage("Invalid Movie ID.", true);
                    return;
                }

                switch (e.CommandName)
                {
                    case "View":
                        LoadDetails(movieId, forEdit: false);
                        break;
                    case "EditItem":
                        LoadDetails(movieId, forEdit: true);
                        break;
                    case "DeleteItem":
                        DeleteMovie(movieId);
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Grid command error: " + ex.Message, true);
            }
        }

        private void LoadDetails(int movieId, bool forEdit)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT MovieID, MovieTitle, MovieDuration, MovieGenre, MovieLanguage, ReleaseDate, Rating
                                        FROM Movie
                                        WHERE MovieID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = movieId;

                    var adapter = new OracleDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        ShowMessage("Movie not found.", true);
                        return;
                    }

                    var row = dt.Rows[0];
                    txtTitle.Text = Convert.ToString(row["MovieTitle"]);
                    txtDuration.Text = row["MovieDuration"] != DBNull.Value ? Convert.ToString(row["MovieDuration"]) : string.Empty;
                    txtGenre.Text = Convert.ToString(row["MovieGenre"]);
                    txtLanguage.Text = Convert.ToString(row["MovieLanguage"]);
                    txtReleaseDate.Text = row["ReleaseDate"] != DBNull.Value ? Convert.ToDateTime(row["ReleaseDate"]).ToString("yyyy-MM-dd") : string.Empty;
                    txtRating.Text = row["Rating"] != DBNull.Value ? Convert.ToString(row["Rating"]) : string.Empty;

                    ViewState[ViewStateKey] = movieId;
                    pnlDetails.Visible = true;
                    btnSave.Visible = !forEdit;
                    btnUpdate.Visible = forEdit;
                    detailHeader.InnerText = forEdit ? "Edit Movie" : "View Movie";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading movie: " + ex.Message, true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO Movie (MovieTitle, MovieDuration, MovieGenre, MovieLanguage, ReleaseDate, Rating)
                                        VALUES (:Title, :Duration, :Genre, :Language, :ReleaseDate, :Rating)";

                    cmd.Parameters.Add("Title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                    cmd.Parameters.Add("Duration", OracleDbType.Decimal).Value = ConvertToNullableDecimal(txtDuration.Text);
                    cmd.Parameters.Add("Genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                    cmd.Parameters.Add("Language", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                    cmd.Parameters.Add("ReleaseDate", OracleDbType.Date).Value = ConvertToNullableDate(txtReleaseDate.Text);
                    cmd.Parameters.Add("Rating", OracleDbType.Decimal).Value = ConvertToNullableDecimal(txtRating.Text);

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Movie added successfully.", false);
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
                ShowMessage("Error saving movie: " + ex.Message, true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState[ViewStateKey] == null)
                {
                    ShowMessage("No movie selected for update.", true);
                    return;
                }

                var movieId = Convert.ToInt32(ViewState[ViewStateKey]);

                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE Movie
                                        SET MovieTitle = :Title,
                                            MovieDuration = :Duration,
                                            MovieGenre = :Genre,
                                            MovieLanguage = :Language,
                                            ReleaseDate = :ReleaseDate,
                                            Rating = :Rating
                                        WHERE MovieID = :Id";

                    cmd.Parameters.Add("Title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                    cmd.Parameters.Add("Duration", OracleDbType.Decimal).Value = ConvertToNullableDecimal(txtDuration.Text);
                    cmd.Parameters.Add("Genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                    cmd.Parameters.Add("Language", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                    cmd.Parameters.Add("ReleaseDate", OracleDbType.Date).Value = ConvertToNullableDate(txtReleaseDate.Text);
                    cmd.Parameters.Add("Rating", OracleDbType.Decimal).Value = ConvertToNullableDecimal(txtRating.Text);
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = movieId;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Movie updated successfully.", false);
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
                ShowMessage("Error updating movie: " + ex.Message, true);
            }
        }

        private void DeleteMovie(int movieId)
        {
            try
            {
                using (var conn = new OracleConnection(ConnectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"DELETE FROM Movie WHERE MovieID = :Id";
                    cmd.Parameters.Add("Id", OracleDbType.Decimal).Value = movieId;

                    conn.Open();
                    var rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Movie deleted.", false);
                        BindGrid();
                    }
                    else
                    {
                        ShowMessage("Delete failed. Movie may have related records.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting movie: " + ex.Message, true);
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
            txtTitle.Text = string.Empty;
            txtDuration.Text = string.Empty;
            txtGenre.Text = string.Empty;
            txtLanguage.Text = string.Empty;
            txtReleaseDate.Text = string.Empty;
            txtRating.Text = string.Empty;
        }

        private decimal? ConvertToNullableDecimal(string input)
        {
            if (decimal.TryParse(input, out var d)) return d;
            return null;
        }

        private DateTime? ConvertToNullableDate(string input)
        {
            if (DateTime.TryParse(input, out var dt)) return dt;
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
