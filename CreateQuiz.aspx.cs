using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuizApp
{
    public partial class CreateQuiz : Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["QuizDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("Login.aspx");

            if (!IsPostBack)
            {
                LoadSubjects();
            }
        }

        private void LoadSubjects()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT Subject FROM Questions_T ORDER BY Subject";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlSubject.DataSource = dt;
                ddlSubject.DataTextField = "Subject";
                ddlSubject.DataValueField = "Subject";
                ddlSubject.DataBind();
                ddlSubject.Items.Insert(0, new ListItem("-- Select Subject --", ""));
            }
        }

        protected void ddlSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSubject.SelectedValue != "")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT COUNT(*) FROM Questions_T WHERE Subject = @sub";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@sub", ddlSubject.SelectedValue);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    lblAvailable.Text = $" ({count} questions available)";
                    txtNumQuestions.Attributes["max"] = count.ToString();
                }
            }
            else
            {
                lblAvailable.Text = "";
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                ddlSubject.SelectedValue == "" ||
                string.IsNullOrWhiteSpace(txtNumQuestions.Text) ||
                string.IsNullOrWhiteSpace(txtDuration.Text))
            {
                lblMessage.Text = "All fields are required.";
                return;
            }

            int totalQuestions = int.Parse(txtNumQuestions.Text);
            int duration = int.Parse(txtDuration.Text);
            int teacherId = (int)Session["UserID"];

            // Check if enough questions available
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string countQuery = "SELECT COUNT(*) FROM Questions_T WHERE Subject = @sub";
                SqlCommand countCmd = new SqlCommand(countQuery, conn);
                countCmd.Parameters.AddWithValue("@sub", ddlSubject.SelectedValue);
                conn.Open();
                int available = (int)countCmd.ExecuteScalar();
                if (available < totalQuestions)
                {
                    lblMessage.Text = $"Only {available} questions available for this subject. Reduce number.";
                    return;
                }
            }

            // Create Quiz and assign questions
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1. Insert into Quiz_T
                    string quizSql = @"INSERT INTO Quiz_T 
                                      (QuizTitle, StartTime, DurationMinutes, TotalQuestions, 
                                       RandomizeQuestions, ShuffleOptions, CreatedBy)
                                      VALUES (@title, GETDATE(), @duration, @total, @random, @shuffle, @teacher);
                                      SELECT SCOPE_IDENTITY();";

                    SqlCommand quizCmd = new SqlCommand(quizSql, conn, tran);
                    quizCmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                    quizCmd.Parameters.AddWithValue("@duration", duration);
                    quizCmd.Parameters.AddWithValue("@total", totalQuestions);
                    quizCmd.Parameters.AddWithValue("@random", chkRandomize.Checked ? 1 : 0);
                    quizCmd.Parameters.AddWithValue("@shuffle", chkShuffleOptions.Checked ? 1 : 0);
                    quizCmd.Parameters.AddWithValue("@teacher", teacherId);
                    int quizId = Convert.ToInt32(quizCmd.ExecuteScalar());

                    // 2. Get random questions from subject
                    string selectQuestions = @"SELECT TOP (@num) QuestionID 
                                               FROM Questions_T 
                                               WHERE Subject = @sub 
                                               ORDER BY NEWID()";  // random order

                    SqlCommand selectCmd = new SqlCommand(selectQuestions, conn, tran);
                    selectCmd.Parameters.AddWithValue("@num", totalQuestions);
                    selectCmd.Parameters.AddWithValue("@sub", ddlSubject.SelectedValue);
                    SqlDataReader reader = selectCmd.ExecuteReader();
                    var questionIds = new System.Collections.Generic.List<int>();
                    while (reader.Read())
                    {
                        questionIds.Add(reader.GetInt32(0));
                    }
                    reader.Close();

                    // 3. Insert each into QuizQuestions_T
                    string insertQuestionSql = "INSERT INTO QuizQuestions_T (QuizID, QuestionID) VALUES (@quizId, @qid)";
                    foreach (int qid in questionIds)
                    {
                        SqlCommand insertCmd = new SqlCommand(insertQuestionSql, conn, tran);
                        insertCmd.Parameters.AddWithValue("@quizId", quizId);
                        insertCmd.Parameters.AddWithValue("@qid", qid);
                        insertCmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    lblMessage.Text = $"Quiz '{txtTitle.Text}' created successfully with {totalQuestions} questions.";
                    lblMessage.CssClass = "success";
                    ClearForm();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }

        private void ClearForm()
        {
            txtTitle.Text = "";
            ddlSubject.SelectedIndex = 0;
            txtNumQuestions.Text = "";
            txtDuration.Text = "";
            chkRandomize.Checked = false;
            chkShuffleOptions.Checked = false;
            lblAvailable.Text = "";
        }
    }
}