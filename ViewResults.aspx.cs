using System;
using System.Configuration;
using System.Data.SqlClient;

namespace QuizApp
{
    public partial class ViewResults : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["PVFCConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Teacher")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadResults();
            }
        }

        void LoadResults()
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string query = @"
            SELECT 
                U.Username,
                COUNT(A.QuestionID) AS TotalQuestions,
                SUM(A.Marks) AS CorrectAnswers,
                (SUM(A.Marks) * 100.0 / COUNT(A.QuestionID)) AS Percentage
            FROM Answers_T A
            JOIN Users_T U ON A.StudentID = U.UserID
            GROUP BY U.Username";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            gvResults.DataSource = dr;
            gvResults.DataBind();

            conn.Close();
        }
    }
}